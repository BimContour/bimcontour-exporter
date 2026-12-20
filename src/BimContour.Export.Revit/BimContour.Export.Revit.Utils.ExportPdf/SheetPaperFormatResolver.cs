using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal class SheetPaperFormatResolver
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	public static bool TryFindPrinterPaperSize(PrintManager pm, string printFormatName, out PaperSize paperSize)
	{
		paperSize = null;
		foreach (PaperSize paperSize2 in pm.PaperSizes)
		{
			if (PaperSizeNamesMatch(paperSize2.Name, printFormatName))
			{
				paperSize = paperSize2;
				return true;
			}
		}
		return false;
	}

	public static bool TryAddSheetPaperFormatToWindows(string printerName, IReadOnlyList<SheetPaperFormat> uniquePapers, out string failureReason)
	{
		failureReason = null;
		foreach (SheetPaperFormat uniquePaper in uniquePapers)
		{
			if (!WindowsPaperFormManager.TryAddCustomPaperSize(printerName, uniquePaper.PrintFormatName, uniquePaper.WidthMm, uniquePaper.HeightMm, out var errorMessage))
			{
				failureReason = "Не удалось создать формат «" + uniquePaper.PrintFormatName + "» для принтера «" + printerName + "». " + errorMessage;
				return false;
			}
		}
		return true;
	}

	public static bool TrySetPaperSize(PrintParameters pp, PrintManager pm, string printFormatName, out string failureReason)
	{
		failureReason = null;
		if (!TryFindPrinterPaperSize(pm, printFormatName, out var paperSize))
		{
			failureReason = "Формат «" + printFormatName + "» не найден в PaperSizes. Доступно: " + GetAvailablePaperSizeNames(pm);
			return false;
		}
		try
		{
			pp.PaperSize = paperSize;
			Logger.Info("[PDF_PRINT] Назначен формат «{0}».", pp.PaperSize?.Name ?? printFormatName);
			return true;
		}
		catch (ArgumentException ex)
		{
			failureReason = "Revit отклонил формат «" + printFormatName + "»: " + ex.Message + ". Доступно: " + GetAvailablePaperSizeNames(pm);
			return false;
		}
	}

	public static string GetAvailablePaperSizeNames(PrintManager pm)
	{
		return string.Join(", ", from PaperSize ps in pm.PaperSizes
			select ps.Name);
	}

	public static bool TryResolve(ViewSheet sheet, out SheetPaperFormat sheetPaper)
	{
		if (TryResolveFromSheetOutline(sheet, out sheetPaper))
		{
			LogResolvedDimensions(sheet, sheetPaper, "контур листа (Outline)");
			return true;
		}
		sheetPaper = null;
		return false;
	}

	public static bool PaperSizeNamesMatch(string actualName, string expectedFormatName)
	{
		return string.Equals(actualName?.Trim(), expectedFormatName, StringComparison.OrdinalIgnoreCase);
	}

	private static void LogResolvedDimensions(ViewSheet sheet, SheetPaperFormat sheetPaper, string source)
	{
		Logger.Info("[PDF_PRINT] Лист {0} ({1}): формат «{2}» ({3:0.#} x {4:0.#} мм), источник: {5}.", sheet.SheetNumber, sheet.Name, sheetPaper.PrintFormatName, sheetPaper.WidthMm, sheetPaper.HeightMm, source);
	}

	private static bool TryResolveFromSheetOutline(ViewSheet sheet, out SheetPaperFormat sheetPaper)
	{
		sheetPaper = null;
		BoundingBoxUV outline = sheet.Outline;
		if (outline == null)
		{
			return false;
		}
		double num = (outline.Max.U - outline.Min.U) * 304.8;
		double num2 = (outline.Max.V - outline.Min.V) * 304.8;
		bool landscape = num >= num2;
		double num3 = Math.Min(num, num2);
		double num4 = Math.Max(num, num2);
		int num5 = (int)Math.Round(num3, MidpointRounding.AwayFromZero);
		int num6 = (int)Math.Round(num4, MidpointRounding.AwayFromZero);
		string printFormatName = $"{num5} x {num6}";
		sheetPaper = new SheetPaperFormat(printFormatName, landscape, num3, num4);
		return true;
	}
}
