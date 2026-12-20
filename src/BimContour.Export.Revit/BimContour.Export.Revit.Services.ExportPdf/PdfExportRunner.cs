using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.Utils.ExportPdf;
using NLog;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using BimContourCore.Domain.Shared.PdfFiles;

namespace BimContour.Export.Revit.Services.ExportPdf;

public static class PdfExportRunner
{
	internal sealed class BimContourCorePlatformPdfImportResponse
	{
		[JsonProperty("id")]
		public Guid Id { get; set; }

		[JsonProperty("versionId")]
		public Guid VersionId { get; set; }
	}

	private readonly struct LinkedSheetPrintRequest(ViewSheet sheet, SheetPaperFormat paper)
	{
		public string SheetNumber { get; } = sheet.SheetNumber;

		public string SheetName { get; } = sheet.Name;

		public string DocumentTitle { get; } = sheet.Document.Title;

		public SheetPaperFormat Paper { get; } = paper;
	}

	private static readonly TimeSpan HttpTimeout = TimeSpan.FromMinutes(10.0);

	private static readonly JsonSerializerSettings ZipJsonSettings = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver(),
		NullValueHandling = NullValueHandling.Ignore
	};

	private const int NativePdfExportMinYear = 2022;

	private const double PdfPtPerFoot = 864.0;

	public static void UploadPdfFilesZip(string platformBaseUrl, List<PdfDetail> pdfDetails, string sourceRevitModelName)
	{
		List<PdfDetail> list = pdfDetails.Where((PdfDetail d) => !string.IsNullOrEmpty(d.PdfPath) && File.Exists(d.PdfPath)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		string arg = platformBaseUrl.TrimEnd('/');
		Guid companyId = AuthManager.Instance.GetCompanyId();
		string url = $"{arg}/api/app/companies/{companyId}/pdf/zip";
		string text = null;
		try
		{
			text = CreatePdfZipFile(list, sourceRevitModelName);
			List<BimContourCorePlatformPdfImportResponse> result = UploadPdfZipAsync(url, text).GetAwaiter().GetResult();
			Logger currentClassLogger = LogManager.LogFactory.GetCurrentClassLogger();
			currentClassLogger.Info("[PDF_IMPORT] Загружен архив PDF ({0} файлов)", result.Count);
			foreach (BimContourCorePlatformPdfImportResponse item in result)
			{
				currentClassLogger.Info("[PDF_IMPORT] fileId={0}; versionId={1}", item.Id, item.VersionId);
			}
		}
		catch (Exception exception)
		{
			LogManager.LogFactory.GetCurrentClassLogger().Warn(exception, "[PDF_IMPORT] Не удалось загрузить PDF архив");
		}
		finally
		{
			if (text != null && File.Exists(text))
			{
				File.Delete(text);
			}
			Path.GetDirectoryName(list[0].PdfPath);
		}
	}

	private static string CreatePdfZipFile(List<PdfDetail> pdfDetails, string sourceRevitModelName)
	{
		string text = Path.Combine(Path.GetTempPath(), "BimContourCore", "RevitSheets", $"{Guid.NewGuid():N}.zip");
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		PdfDetail pdfDetail = pdfDetails.FirstOrDefault((PdfDetail d) => d.MetaModelId.HasValue);
		foreach (PdfDetail pdfDetail2 in pdfDetails)
		{
			LogViewerPayloadDebug(pdfDetail2.Viewports);
		}
		ZipContent value = new ZipContent
		{
			Source = sourceRevitModelName,
			MetaModelId = pdfDetail?.MetaModelId,
			MetaModelVersionId = pdfDetail?.MetaModelVersionId,
			PdfFiles = pdfDetails.Select((PdfDetail d) => new MetaPdf
			{
				Name = Path.GetFileName(d.PdfPath),
				RevitModelName = d.RevitModelName,
				ViewPorts = MapViewportsToDomain(d.Viewports)
			}).ToList()
		};
		using FileStream stream = new FileStream(text, FileMode.Create);
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
		using (StreamWriter streamWriter = new StreamWriter(zipArchive.CreateEntry("ZipContent").Open(), Encoding.UTF8))
		{
			streamWriter.Write(JsonConvert.SerializeObject(value, ZipJsonSettings));
		}
		foreach (PdfDetail pdfDetail3 in pdfDetails)
		{
			using Stream destination = zipArchive.CreateEntry(Path.GetFileName(pdfDetail3.PdfPath)).Open();
			using FileStream fileStream = File.OpenRead(pdfDetail3.PdfPath);
			fileStream.CopyTo(destination);
		}
		return text;
	}

	private static List<BimContourCore.Domain.Shared.PdfFiles.PdfViewport> MapViewportsToDomain(List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport> viewports)
	{
		if (viewports == null || viewports.Count == 0)
		{
			return null;
		}
		return viewports.Select((BimContour.Export.Revit.Models.ExportPdf.PdfViewport vp) => new BimContourCore.Domain.Shared.PdfFiles.PdfViewport
		{
			Name = vp.Name,
			Scale = vp.Scale,
			Type = (BimContourCore.Domain.Shared.PdfFiles.ViewportType)vp.Type,
			RotateMatrix = MapRotateMatrixToDomain(vp.RotateMatrix),
			PointsForMatching = vp.PointsForMatching?.Select((BimContour.Export.Revit.Models.ExportPdf.PointForMatching p) => new BimContourCore.Domain.Shared.PdfFiles.PointForMatching
			{
				Point3d = new Vector3
				{
					X = p.Point3d.X,
					Y = p.Point3d.Y,
					Z = p.Point3d.Z
				},
				Point2d = ((p.PdfPoint == null) ? null : new Vector2
				{
					X = p.PdfPoint.XPt,
					Y = p.PdfPoint.YPt
				})
			}).ToList()
		}).ToList();
	}

	private static void LogViewerPayloadDebug(List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport> viewports)
	{
		if (viewports == null || viewports.Count == 0)
		{
			return;
		}
		Logger currentClassLogger = LogManager.LogFactory.GetCurrentClassLogger();
		foreach (BimContour.Export.Revit.Models.ExportPdf.PdfViewport viewport in viewports)
		{
			if (viewport.PointsForMatching != null)
			{
				currentClassLogger.Info("[PDF_MATCH_DBG] Payload для viewer: вид «{0}», scale=1:{1}", viewport.Name, viewport.Scale);
				for (int i = 0; i < viewport.PointsForMatching.Count; i++)
				{
					BimContour.Export.Revit.Models.ExportPdf.PointForMatching pointForMatching = viewport.PointsForMatching[i];
					string text = i switch
					{
						0 => "BL", 
						1 => "BR", 
						2 => "TR", 
						3 => "TL", 
						_ => i.ToString(), 
					};
					currentClassLogger.Info("[PDF_MATCH_DBG] Payload[{0}] Point3d=({1:F6},{2:F6},{3:F6}) Point2d(viewer)=({4:F4},{5:F4})", text, pointForMatching.Point3d.X, pointForMatching.Point3d.Y, pointForMatching.Point3d.Z, pointForMatching.PdfPoint?.XPt ?? double.NaN, pointForMatching.PdfPoint?.YPt ?? double.NaN);
				}
			}
		}
	}

	private static RotateMatrix MapRotateMatrixToDomain(float[] matrix)
	{
		if (matrix == null || matrix.Length < 9)
		{
			return null;
		}
		return new RotateMatrix
		{
			RightDirection = new Vector3
			{
				X = matrix[0],
				Y = matrix[1],
				Z = matrix[2]
			},
			UpDirection = new Vector3
			{
				X = matrix[3],
				Y = matrix[4],
				Z = matrix[5]
			},
			ViewDirection = new Vector3
			{
				X = matrix[6],
				Y = matrix[7],
				Z = matrix[8]
			}
		};
	}

	private static async Task<List<BimContourCorePlatformPdfImportResponse>> UploadPdfZipAsync(string url, string zipPath)
	{
		using HttpClient client = new HttpClient
		{
			Timeout = HttpTimeout
		};
		AuthManager.Instance.SetAuthorization(client);
		using FileStream fs = File.OpenRead(zipPath);
		using StreamContent streamContent = new StreamContent(fs);
		streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
		using HttpResponseMessage response = await client.PostAsync(url, streamContent).ConfigureAwait(continueOnCapturedContext: false);
		string text = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (!response.IsSuccessStatusCode)
		{
			throw new InvalidOperationException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {text}");
		}
		List<BimContourCorePlatformPdfImportResponse> list = JsonConvert.DeserializeObject<List<BimContourCorePlatformPdfImportResponse>>(text);
		if (list == null || list.Count == 0)
		{
			throw new InvalidOperationException("Не удалось разобрать ответ: " + text);
		}
		return list;
	}

	private static bool SupportsNativePdfExport(Document currentDocument)
	{
		return SupportsNativePdfExport(GetRevitVersion(currentDocument.Application));
	}

	private static bool SupportsNativePdfExport(int revitVersion)
	{
		return revitVersion >= 2022;
	}

	private static int GetRevitVersion(Application app)
	{
		if (!int.TryParse(app.VersionNumber, out var result))
		{
			return 0;
		}
		return result;
	}

	public static void EnsurePrinterConfigured(Application app)
	{
		if (!SupportsNativePdfExport(GetRevitVersion(app)) && !BimContourCorePdfPrinterInstaller.TryEnsure("BimContourCore Printer", SheetPdfPrinterExporter.FixedPdfFileSavePath, out var errorMessage))
		{
			LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Не удалось подготовить принтер «{0}»: {1}", "BimContourCore Printer", errorMessage);
		}
	}

	public static List<PdfDetail> ExportSheets(Document doc, SendDataExportDialogResult opts)
	{
		if (opts?.SelectedSheets == null || opts.SelectedSheets.Count == 0)
		{
			return new List<PdfDetail>();
		}
		if (SupportsNativePdfExport(doc))
		{
			return ExportSheetsWithNativePdf(doc, opts);
		}
		return ExportSheetsWithPrinter(doc, opts, new SheetPdfPrinterExporter());
	}

	public static List<PdfDetail> ExportSheetsWithNativePdf(Document doc, SendDataExportDialogResult opts)
	{
		string exportPdfDirectory = PrepareExportDirectory(doc);
		List<PdfDetail> list = new List<PdfDetail>();
		foreach (var item in GroupSheetsByDocuments(opts.SelectedSheets))
		{
			ExportNativeSheetsForDocumentGroup(item, exportPdfDirectory, opts, list);
		}
		return list;
	}

	public static List<PdfDetail> ExportSheetsWithPrinter(Document doc, SendDataExportDialogResult opts, SheetPdfPrinterExporter printerExporter)
	{
		string exportPdfDirectory = PrepareExportDirectory(doc);
		List<(Document, List<ViewSheet>, bool)> list = GroupSheetsByDocuments(opts.SelectedSheets);
		IReadOnlyList<SheetPaperFormat> readOnlyList = CollectUniqueSheetPapers(opts.SelectedSheets);
		if (readOnlyList.Count > 0 && !SheetPaperFormatResolver.TryAddSheetPaperFormatToWindows("BimContourCore Printer", readOnlyList, out var failureReason))
		{
			LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Не удалось подготовить форматы бумаги Windows: {0}", failureReason);
			return new List<PdfDetail>();
		}
		List<PdfDetail> list2 = new List<PdfDetail>();
		foreach (var item in list)
		{
			ExportPrinterSheetsForDocumentGroup(doc, item, exportPdfDirectory, printerExporter, opts, list2);
		}
		return list2;
	}

	private static string PrepareExportDirectory(Document doc)
	{
		string text = ((!SettingsStorage.Instance.Export.SaveLocal || string.IsNullOrEmpty(SettingsStorage.Instance.Export.LocalPathToSaveExportModel)) ? Path.Combine(Path.GetTempPath(), "BimContourCore", "RevitSheets", Guid.NewGuid().ToString("N")) : Path.Combine(SettingsStorage.Instance.Export.LocalPathToSaveExportModel, "Sheets_" + SanitizeFileName(doc.Title)));
		DeletePdfFiles(text);
		Directory.CreateDirectory(text);
		return text;
	}

	private static void ExportNativeSheetsForDocumentGroup((Document Document, List<ViewSheet> Sheets, bool IsLinked) sheetsByDocument, string exportPdfDirectory, SendDataExportDialogResult opts, List<PdfDetail> pdfDetails)
	{
		if (sheetsByDocument.Sheets.Count == 0)
		{
			return;
		}
		foreach (ViewSheet item in sheetsByDocument.Sheets)
		{
			try
			{
				SheetPdfExportResult sheetPdfExportResult = ExportSheetWithNativePdf(item, exportPdfDirectory, sheetsByDocument.IsLinked);
				if (sheetPdfExportResult.Success)
				{
					pdfDetails.Add(CreatePdfDetail(item, sheetPdfExportResult, opts));
				}
			}
			catch (Exception exception)
			{
				LogManager.LogFactory.GetCurrentClassLogger().Warn(exception, "[PDF_PRINT] Экспорт листа {0} ({1}) не удался.", item.SheetNumber, item.Name);
			}
		}
	}

	private static void ExportPrinterSheetsForDocumentGroup(Document hostDoc, (Document Document, List<ViewSheet> Sheets, bool IsLinked) sheetsByDocument, string exportPdfDirectory, SheetPdfPrinterExporter printerExporter, SendDataExportDialogResult opts, List<PdfDetail> pdfDetails)
	{
		Document item = sheetsByDocument.Document;
		List<(ViewSheet, SheetPaperFormat)> sheetsToPrint = GetSheetsToPrint(sheetsByDocument.Sheets);
		if (sheetsToPrint.Count == 0)
		{
			return;
		}
		if (sheetsByDocument.IsLinked)
		{
			List<LinkedSheetPrintRequest> sheetsToPrint2 = SnapshotLinkedSheetsToPrint(sheetsToPrint);
			string title = item.Title;
			if (LinkedDocumentPrintScope.TryCreate(hostDoc, item, out var scope, out var errorMessage))
			{
				using (scope)
				{
					if (!scope.TryOpen(out var openedDocument, out var errorMessage2))
					{
						LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Не удалось открыть связанный файл «{0}»: {1}", title, errorMessage2);
					}
					else
					{
						List<(ViewSheet, SheetPaperFormat)> list = FindSheetsInOpenedDocument(openedDocument, sheetsToPrint2);
						if (list.Count != 0)
						{
							ExportPrinterSheetsForDocument(openedDocument, list, exportPdfDirectory, printerExporter, opts, pdfDetails, sheetsByDocument.IsLinked);
						}
					}
					return;
				}
			}
			LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Документ «{0}»: {1}", title, errorMessage);
		}
		else
		{
			ExportPrinterSheetsForDocument(item, sheetsToPrint, exportPdfDirectory, printerExporter, opts, pdfDetails, sheetsByDocument.IsLinked);
		}
	}

	private static void ExportPrinterSheetsForDocument(Document sheetDoc, List<(ViewSheet Sheet, SheetPaperFormat Paper)> sheetsToPrint, string exportPdfDirectory, SheetPdfPrinterExporter printerExporter, SendDataExportDialogResult opts, List<PdfDetail> pdfDetails, bool isLinkSheet)
	{
		using (new DocumentPrintSetupScope(sheetDoc))
		{
			IReadOnlyList<SheetPaperFormat> uniqueSheetPaperFormat = GetUniqueSheetPaperFormat(sheetsToPrint);
			if (!printerExporter.TryCreatePrintPresets(sheetDoc, uniqueSheetPaperFormat, out var failureReason))
			{
				LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Документ «{0}»: {1}", sheetDoc.Title, failureReason);
				return;
			}
			foreach (var (viewSheet, paper) in sheetsToPrint)
			{
				try
				{
					SheetPdfExportResult sheetPdfExportResult = ExportSheetWithPrinter(viewSheet, exportPdfDirectory, printerExporter, paper, isLinkSheet);
					if (sheetPdfExportResult.Success)
					{
						pdfDetails.Add(CreatePdfDetail(viewSheet, sheetPdfExportResult, opts));
					}
				}
				catch (Exception exception)
				{
					LogManager.LogFactory.GetCurrentClassLogger().Warn(exception, "[PDF_PRINT] Экспорт листа {0} ({1}) не удался.", viewSheet.SheetNumber, viewSheet.Name);
				}
			}
		}
	}

	private static PdfDetail CreatePdfDetail(ViewSheet sheet, SheetPdfExportResult exportResult, SendDataExportDialogResult opts)
	{
		return new PdfDetail
		{
			PdfPath = exportResult.Path,
			Model = sheet.Document.Title,
			RevitModelName = DocTitle.Get(sheet.Document),
			Viewports = CalculateMatch3dAndSheetsDetails(sheet.Document, sheet, exportResult),
			MetaModelId = opts.Attach2DToModelId,
			MetaModelVersionId = opts.Attach2DToModelVersionId
		};
	}

	private static List<LinkedSheetPrintRequest> SnapshotLinkedSheetsToPrint(List<(ViewSheet Sheet, SheetPaperFormat Paper)> sheetsToPrint)
	{
		return sheetsToPrint.Select(((ViewSheet Sheet, SheetPaperFormat Paper) x) => new LinkedSheetPrintRequest(x.Sheet, x.Paper)).ToList();
	}

	private static List<(ViewSheet Sheet, SheetPaperFormat Paper)> FindSheetsInOpenedDocument(Document openedDoc, IReadOnlyList<LinkedSheetPrintRequest> sheetsToPrint)
	{
		List<(ViewSheet, SheetPaperFormat)> list = new List<(ViewSheet, SheetPaperFormat)>();
		foreach (LinkedSheetPrintRequest item in sheetsToPrint)
		{
			ViewSheet viewSheet = FindViewSheetByNumber(openedDoc, item.SheetNumber);
			if (viewSheet == null)
			{
				LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Лист {0} не найден в открытом файле связи «{1}».", item.SheetNumber, openedDoc.Title);
			}
			else
			{
				list.Add((viewSheet, item.Paper));
			}
		}
		return list;
	}

	private static ViewSheet FindViewSheetByNumber(Document document, string sheetNumber)
	{
		return new FilteredElementCollector(document).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => string.Equals(s.SheetNumber, sheetNumber, StringComparison.OrdinalIgnoreCase));
	}

	private static IReadOnlyList<SheetPaperFormat> GetUniqueSheetPaperFormat(List<(ViewSheet Sheet, SheetPaperFormat Paper)> sheetsToPrint)
	{
		return (from g in sheetsToPrint.Select(((ViewSheet Sheet, SheetPaperFormat Paper) x) => x.Paper).GroupBy(BimContourCorePrintPresetNames.BuildPresetName)
			select g.First()).ToList();
	}

	private static List<(ViewSheet Sheet, SheetPaperFormat Paper)> GetSheetsToPrint(List<ViewSheet> sheets)
	{
		List<(ViewSheet, SheetPaperFormat)> list = new List<(ViewSheet, SheetPaperFormat)>();
		foreach (ViewSheet sheet in sheets)
		{
			if (!SheetPaperFormatResolver.TryResolve(sheet, out var sheetPaper))
			{
				LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Не удалось определить формат листа {0} ({1}). Лист пропущен.", sheet.SheetNumber, sheet.Name);
			}
			else
			{
				list.Add((sheet, sheetPaper));
			}
		}
		return list;
	}

	private static IReadOnlyList<SheetPaperFormat> CollectUniqueSheetPapers(List<ViewSheet> selectedSheets)
	{
		List<SheetPaperFormat> list = new List<SheetPaperFormat>();
		foreach (ViewSheet selectedSheet in selectedSheets)
		{
			if (SheetPaperFormatResolver.TryResolve(selectedSheet, out var sheetPaper))
			{
				list.Add(sheetPaper);
			}
		}
		return (from g in list.GroupBy((SheetPaperFormat p) => p.PrintFormatName, StringComparer.OrdinalIgnoreCase)
			select g.First()).ToList();
	}

	private static List<(Document Document, List<ViewSheet> Sheets, bool IsLinked)> GroupSheetsByDocuments(IEnumerable<ViewSheet> sheets)
	{
		List<(Document, List<ViewSheet>, bool)> list = new List<(Document, List<ViewSheet>, bool)>();
		Dictionary<Document, int> dictionary = new Dictionary<Document, int>();
		foreach (ViewSheet sheet in sheets)
		{
			Document document = sheet.Document;
			if (!dictionary.TryGetValue(document, out var value))
			{
				value = (dictionary[document] = list.Count);
				list.Add((document, new List<ViewSheet>(), document.IsLinked));
			}
			list[value].Item2.Add(sheet);
		}
		return list;
	}

	private static List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport> CalculateMatch3dAndSheetsDetails(Document doc, ViewSheet sheet, SheetPdfExportResult exportResult)
	{
		List<Viewport> list = new FilteredElementCollector(doc, sheet.Id).OfClass(typeof(Viewport)).Cast<Viewport>().ToList();
		List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport> list2 = new List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport>();
		foreach (Viewport item in list)
		{
			View view = (View)doc.GetElement(item.ViewId);
			if (view is ViewPlan)
			{
				list2.Add(BuildPdfViewport(doc, view, item, sheet, BimContour.Export.Revit.Models.ExportPdf.ViewportType.Plan));
			}
			else if (view is ViewSection)
			{
				list2.Add(BuildPdfViewport(doc, view, item, sheet, BimContour.Export.Revit.Models.ExportPdf.ViewportType.Section));
			}
		}
		CalculatePdfCoordinates(exportResult.Path, sheet, list2);
		return list2;
	}

	private static SheetPdfExportResult ExportSheetWithNativePdf(ViewSheet sheet, string exportPdfDirectory, bool isLinkSheet)
	{
		string text = ExportSheetToPdf(sheet, exportPdfDirectory, isLinkSheet);
		return new SheetPdfExportResult
		{
			Path = text,
			Success = !string.IsNullOrEmpty(text)
		};
	}

	private static SheetPdfExportResult ExportSheetWithPrinter(ViewSheet sheet, string exportPdfDirectory, SheetPdfPrinterExporter printerExporter, SheetPaperFormat paper, bool isLinkSheet)
	{
		string text = printerExporter.ExportSheetToPdfWithPrinter(sheet, exportPdfDirectory, paper, isLinkSheet);
		return new SheetPdfExportResult
		{
			Path = text,
			Success = !string.IsNullOrEmpty(text)
		};
	}

	public static void DeletePdfFiles(string exportRootDirectory)
	{
		if (!Directory.Exists(exportRootDirectory))
		{
			return;
		}
		try
		{
			Directory.Delete(exportRootDirectory, recursive: true);
		}
		catch (IOException exception)
		{
			LogManager.LogFactory.GetCurrentClassLogger().Warn(exception, "[PDF_PRINT] Не удалось очистить каталог экспорта {0} — файл занят другим процессом.", exportRootDirectory);
		}
	}

	private static BimContour.Export.Revit.Models.ExportPdf.PdfViewport BuildPdfViewport(Document doc, View view, Viewport viewport, ViewSheet sheet, BimContour.Export.Revit.Models.ExportPdf.ViewportType viewportType)
	{
		XYZ[] viewportCornersOnSheet = ViewportMatchingGeometryUtils.GetViewportCornersOnSheet(viewport);
		XYZ[] viewOutlineCornersInModel = ViewportMatchingGeometryUtils.GetViewOutlineCornersInModel(view);
		List<BimContour.Export.Revit.Models.ExportPdf.PointForMatching> list = new List<BimContour.Export.Revit.Models.ExportPdf.PointForMatching>(4);
		for (int i = 0; i < 4; i++)
		{
			XYZ xYZ = viewOutlineCornersInModel[i];
			list.Add(new BimContour.Export.Revit.Models.ExportPdf.PointForMatching
			{
				RevitPoint = xYZ,
				Point3d = GeometryUtils.ConvertVertexToSharedCoordinates(xYZ, doc),
				PointOnSheet = viewportCornersOnSheet[i]
			});
		}
		BimContour.Export.Revit.Models.ExportPdf.PdfViewport pdfViewport = new BimContour.Export.Revit.Models.ExportPdf.PdfViewport
		{
			Name = view.Name,
			Scale = view.Scale,
			Type = viewportType,
			RotateMatrix = ViewportMatchingGeometryUtils.CreateViewRotation3x3(view, doc),
			PointsForMatching = list
		};
		PdfMatchingDebugLogger.LogViewportGeometry(view, viewport, sheet, pdfViewport);
		return pdfViewport;
	}

	private static void VisualizeMatchingPoints(Document doc, View view, ViewSheet sheet, XYZ[] modelCorners, XYZ[] sheetCorners)
	{
		if (modelCorners == null || sheetCorners == null || modelCorners.Length == 0 || sheetCorners.Length == 0)
		{
			return;
		}
		double num = 1.0 / 12.0 / Math.Sqrt(2.0);
		using Transaction transaction = new Transaction(doc, "BimContourCore PDF matching points");
		transaction.Start();
		try
		{
			for (int i = 0; i < modelCorners.Length; i++)
			{
				VisualUtils.Point(doc, modelCorners[i], view, inTransaction: false, $"BimContourCore PDF match {i}", 300.0);
			}
			foreach (XYZ xYZ in sheetCorners)
			{
				Line geometryCurve = Line.CreateBound(new XYZ(xYZ.X - num, xYZ.Y - num, 0.0), new XYZ(xYZ.X + num, xYZ.Y + num, 0.0));
				Line geometryCurve2 = Line.CreateBound(new XYZ(xYZ.X - num, xYZ.Y + num, 0.0), new XYZ(xYZ.X + num, xYZ.Y - num, 0.0));
				doc.Create.NewDetailCurve(sheet, geometryCurve);
				doc.Create.NewDetailCurve(sheet, geometryCurve2);
			}
			transaction.Commit();
		}
		catch (Exception exception)
		{
			if (transaction.GetStatus() == TransactionStatus.Started)
			{
				transaction.RollBack();
			}
			LogManager.LogFactory.GetCurrentClassLogger().Warn(exception, "[PDF_IMPORT] Не удалось визуализировать точки сопоставления для вида {0}", view.Name);
		}
	}

	private static void CalculatePdfCoordinates(string pdfPath, ViewSheet sheet, List<BimContour.Export.Revit.Models.ExportPdf.PdfViewport> pdfViewports)
	{
		ReadPageSizePt(pdfPath, out var widthPt, out var heightPt);
		BoundingBoxUV outline = sheet.Outline;
		double num = (outline.Max.U - outline.Min.U) * 864.0;
		double num2 = (outline.Max.V - outline.Min.V) * 864.0;
		LogManager.LogFactory.GetCurrentClassLogger().Info("[PDF_MATCH] Лист «{0}»: страница={1:F1}x{2:F1} pt; лист×864={3:F1}x{4:F1} pt; Δ={5:F1}x{6:F1} pt (1:1 ⇒ Δ≈0).", sheet.SheetNumber, widthPt, heightPt, num, num2, widthPt - num, heightPt - num2);
		foreach (BimContour.Export.Revit.Models.ExportPdf.PdfViewport pdfViewport in pdfViewports)
		{
			if (pdfViewport.PointsForMatching == null)
			{
				continue;
			}
			foreach (BimContour.Export.Revit.Models.ExportPdf.PointForMatching item in pdfViewport.PointsForMatching)
			{
				if (item.PointOnSheet != null)
				{
					SheetFeetToPdfPt(sheet, item.PointOnSheet.X, item.PointOnSheet.Y, widthPt, heightPt, out var pdfX, out var pdfY);
					item.PdfPoint = new PdfPointDto
					{
						XPt = pdfX,
						YPt = pdfY
					};
				}
			}
			PdfMatchingDebugLogger.LogFullMatching(pdfPath, sheet, pdfViewport);
		}
	}

	public static void ReadPageSizePt(string pdfPath, out double widthPt, out double heightPt)
	{
		using PdfDocument pdfDocument = PdfReader.Open(pdfPath, PdfDocumentOpenMode.Import);
		PdfPage pdfPage = pdfDocument.Pages[0];
		widthPt = pdfPage.Width.Point;
		heightPt = pdfPage.Height.Point;
	}

	private static void SheetFeetToPdfPt(ViewSheet sheet, double sheetX, double sheetY, double pageWidthPt, double pageHeightPt, out double pdfX, out double pdfY)
	{
		pdfX = (pdfY = 0.0);
		BoundingBoxUV outline = sheet.Outline;
		double u = outline.Min.U;
		double u2 = outline.Max.U;
		double v = outline.Min.V;
		double v2 = outline.Max.V;
		double num = u2 - u;
		double num2 = v2 - v;
		if (!(num <= 0.0) && !(num2 <= 0.0) && !(pageWidthPt <= 0.0) && !(pageHeightPt <= 0.0))
		{
			double num3 = (sheetX - u) / num;
			double num4 = (sheetY - v) / num2;
			pdfX = num3 * pageWidthPt;
			pdfY = num4 * pageHeightPt;
		}
	}

	private static string ExportSheetToPdf(ViewSheet sheet, string exportPdfDirectory, bool isLinkSheet)
	{
		string basePdfFileName = GetBasePdfFileName(sheet, isLinkSheet);
		Path.Combine(exportPdfDirectory, basePdfFileName);
		PDFExportOptions options = CreatePdfOptionsFromCurrentPrintSettings(sheet.Document, Path.GetFileNameWithoutExtension(basePdfFileName));
		List<ElementId> viewIds = new List<ElementId> { sheet.Id };
		if (!sheet.Document.Export(exportPdfDirectory, viewIds, options))
		{
			LogManager.LogFactory.GetCurrentClassLogger().Error("[PDF_PRINT] Document.Export вернул false для листа {0} ({1}), путь={2}", sheet.SheetNumber, sheet.Name, exportPdfDirectory);
			return null;
		}
		return Path.Combine(exportPdfDirectory, basePdfFileName);
	}

	public static string GetBasePdfFileName(ViewSheet sheet, bool isLinkSheet)
	{
		if (isLinkSheet)
		{
			return SanitizeFileName(sheet.SheetNumber + "-" + sheet.Name + "_" + sheet.Document.Title + ".pdf");
		}
		return SanitizeFileName(sheet.SheetNumber + "-" + sheet.Name + ".pdf");
	}

	private static PDFExportOptions CreatePdfOptionsFromCurrentPrintSettings(Document doc, string pdfFileName)
	{
		PDFExportOptions pDFExportOptions = new PDFExportOptions
		{
			Combine = true,
			FileName = pdfFileName
		};
		PrintParameters printParameters = doc.PrintManager.PrintSetup.CurrentPrintSetting.PrintParameters;
		if (printParameters == null)
		{
			return pDFExportOptions;
		}
		pDFExportOptions.ColorDepth = printParameters.ColorDepth;
		pDFExportOptions.RasterQuality = printParameters.RasterQuality;
		pDFExportOptions.MaskCoincidentLines = printParameters.MaskCoincidentLines;
		pDFExportOptions.ReplaceHalftoneWithThinLines = printParameters.ReplaceHalftoneWithThinLines;
		pDFExportOptions.ViewLinksInBlue = printParameters.ViewLinksinBlue;
		pDFExportOptions.HideReferencePlane = printParameters.HideReforWorkPlanes;
		pDFExportOptions.HideUnreferencedViewTags = printParameters.HideUnreferencedViewTags;
		pDFExportOptions.HideScopeBoxes = printParameters.HideScopeBoxes;
		pDFExportOptions.HideCropBoundaries = printParameters.HideCropBoundaries;
		return pDFExportOptions;
	}

	private static string SanitizeFileName(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unnamed";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			value = value.Replace(oldChar, '_');
		}
		return value.Trim();
	}
}
