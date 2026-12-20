using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services.ExportPdf;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

public class SheetPdfPrinterExporter
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private static readonly TimeSpan SpoolWaitTimeout = TimeSpan.FromSeconds(60.0);

	private static readonly TimeSpan SpoolPollInterval = TimeSpan.FromSeconds(5.0);

	public const string PrinterName = "BimContourCore Printer";

	public static string FixedPdfFileSavePath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "RevitSheets", "RevitSheet.pdf");

	public bool TryCreatePrintPresets(Document document, IReadOnlyList<SheetPaperFormat> uniquePapers, out string failureReason)
	{
		failureReason = null;
		PrintManager printManager = document.PrintManager;
		printManager.SelectNewPrintDriver("BimContourCore Printer");
		printManager.Apply();
		string failureReason2 = null;
		using Transaction transaction = new Transaction(document, "BimContourCore print presets");
		transaction.Start();
		foreach (SheetPaperFormat uniquePaper in uniquePapers)
		{
			string text = BimContourCorePrintPresetNames.BuildPresetName(uniquePaper);
			if (!TrySetSessionPrintSettingForSavePrintPreset(printManager, "BimContourCore Printer", uniquePaper, FixedPdfFileSavePath, out failureReason2))
			{
				transaction.RollBack();
				failureReason = failureReason2 ?? "Не удалось применить шаблон In-Session.";
				return false;
			}
			if (!printManager.PrintSetup.SaveAs(text))
			{
				transaction.RollBack();
				failureReason = "Не удалось создать профиль печати «" + text + "».";
				return false;
			}
			PrintSetting currentPrintSetting = DocumentPrintSetupScope.FindNamedPrintSetting(document, text);
			printManager.PrintSetup.CurrentPrintSetting = currentPrintSetting;
			printManager.Apply();
			Logger.Info("[PDF_PRINT] Профиль печати «{0}» готов для формата «{1}».", text, uniquePaper.PrintFormatName);
		}
		transaction.Commit();
		return true;
	}

	public string ExportSheetToPdfWithPrinter(ViewSheet sheet, string exportPdfDirectory, SheetPaperFormat paper, bool isLinkSheet)
	{
		string basePdfFileName = PdfExportRunner.GetBasePdfFileName(sheet, isLinkSheet);
		string text = Path.Combine(exportPdfDirectory, basePdfFileName);
		Directory.CreateDirectory(Path.GetDirectoryName(FixedPdfFileSavePath));
		if (File.Exists(FixedPdfFileSavePath))
		{
			File.Delete(FixedPdfFileSavePath);
		}
		PrintManager printManager = sheet.Document.PrintManager;
		try
		{
			if (!ApplyPrintPresetForSheet(sheet.Document, printManager, paper, FixedPdfFileSavePath, out var failureReason))
			{
				Logger.Error("[PDF_PRINT] Лист {0} ({1}): {2}.", sheet.SheetNumber, sheet.Name, failureReason);
				return null;
			}
			if (!printManager.SubmitPrint(sheet))
			{
				Logger.Error("[PDF_PRINT] Лист {0} ({1}): SubmitPrint вернул false.", sheet.SheetNumber, sheet.Name);
				return null;
			}
		}
		catch (Exception exception)
		{
			Logger.Error(exception, "[PDF_PRINT] Не удалось напечатать лист {0}.", sheet.SheetNumber);
			return null;
		}
		if (!WaitForCreatePdf(FixedPdfFileSavePath))
		{
			Logger.Error("[PDF_PRINT] PDF не появился за {0} с. Лист {1}.", (int)SpoolWaitTimeout.TotalSeconds, sheet.SheetNumber);
			return null;
		}
		try
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(FixedPdfFileSavePath, text);
			return text;
		}
		catch (Exception exception2)
		{
			Logger.Warn(exception2, "[PDF_PRINT] Не удалось перенести PDF листа {0}.", sheet.SheetNumber);
			return null;
		}
	}

	private bool ApplyPrintPresetForSheet(Document document, PrintManager pm, SheetPaperFormat paper, string fixedPdfSavePath, out string failureReason)
	{
		failureReason = null;
		using Transaction transaction = new Transaction(document, "BimContourCore print sheet");
		transaction.Start();
		if (!TrySetPrintPresetForSheet(document, pm, "BimContourCore Printer", paper, fixedPdfSavePath, out var failureReason2))
		{
			transaction.RollBack();
			failureReason = failureReason2 ?? "Не удалось применить профиль печати.";
			return false;
		}
		transaction.Commit();
		return true;
	}

	private static bool TrySetPrintPresetForSheet(Document document, PrintManager pm, string printerName, SheetPaperFormat paper, string fixedPdfSavePath, out string failureReason)
	{
		failureReason = null;
		string text = BimContourCorePrintPresetNames.BuildPresetName(paper);
		PrintSetting printSetting = DocumentPrintSetupScope.FindNamedPrintSetting(document, text);
		if (printSetting == null)
		{
			failureReason = "Профиль печати «" + text + "» не найден.";
			return false;
		}
		pm.SelectNewPrintDriver(printerName);
		pm.PrintSetup.CurrentPrintSetting = printSetting;
		pm.PrintRange = PrintRange.Current;
		pm.PrintToFile = true;
		pm.CombinedFile = true;
		pm.PrintToFileName = fixedPdfSavePath;
		pm.Apply();
		return true;
	}

	private static bool TrySetSessionPrintSettingForSavePrintPreset(PrintManager pm, string printerName, SheetPaperFormat paper, string fixedPdfSavePath, out string failureReason)
	{
		InSessionPrintSetting inSession = pm.PrintSetup.InSession;
		pm.PrintSetup.CurrentPrintSetting = inSession;
		pm.Apply();
		return ApplyPrintTemplate(inSession.PrintParameters, pm, printerName, paper, fixedPdfSavePath, out failureReason);
	}

	private static bool ApplyPrintTemplate(PrintParameters pp, PrintManager pm, string printerName, SheetPaperFormat paper, string fixedPdfSavePath, out string failureReason)
	{
		failureReason = null;
		if (!SheetPaperFormatResolver.TryFindPrinterPaperSize(pm, paper.PrintFormatName, out var paperSize))
		{
			failureReason = "У принтера «" + printerName + "» нет формата " + paper.PrintFormatName + ". Доступно: " + SheetPaperFormatResolver.GetAvailablePaperSizeNames(pm);
			return false;
		}
		pp.PaperSize = paperSize;
		pp.PageOrientation = (paper.Landscape ? PageOrientationType.Landscape : PageOrientationType.Portrait);
		pp.ZoomType = ZoomType.Zoom;
		pp.Zoom = 100;
		pp.PaperPlacement = PaperPlacementType.LowerLeft;
		pp.MarginType = MarginType.NoMargin;
		pm.PrintRange = PrintRange.Current;
		pm.PrintToFile = true;
		pm.CombinedFile = true;
		pm.PrintToFileName = fixedPdfSavePath;
		pm.Apply();
		return true;
	}

	private static bool WaitForCreatePdf(string spoolPath)
	{
		DateTime dateTime = DateTime.UtcNow + SpoolWaitTimeout;
		while (DateTime.UtcNow < dateTime)
		{
			if (File.Exists(spoolPath) && IsPdfReadyToMove(spoolPath))
			{
				return true;
			}
			Thread.Sleep(SpoolPollInterval);
		}
		return false;
	}

	private static bool IsPdfReadyToMove(string path)
	{
		try
		{
			using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				return new FileInfo(path).Length > 0;
			}
		}
		catch
		{
			return false;
		}
	}
}
