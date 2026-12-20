using System.Collections.Generic;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Utils.ExportPdf;

namespace BimContour.Export.Revit.Services.ExportPdf;

internal static class BatchPdfExportOptionsFactory
{
	public static SendDataExportDialogResult Create(Document doc, ExportManager exMan, bool includeLinkedSheets, IReadOnlyList<SheetFilterRule> sheetFilterRules = null)
	{
		SendDataExportDialogResult sendDataExportDialogResult = new SendDataExportDialogResult
		{
			Export2D = true,
			Export3D = true,
			LinkSheetsWith3dModel = true
		};
		sendDataExportDialogResult.Attach2DToModelVersionId = exMan.ModelVersionGuid;
		sendDataExportDialogResult.Attach2DToModelId = exMan.ModelGuid;
		foreach (ViewSheet item in SheetFilterMatcher.Filter(SheetCollector.CollectAllSheets(doc, includeLinkedSheets), sheetFilterRules))
		{
			sendDataExportDialogResult.SelectedSheets.Add(item);
		}
		return sendDataExportDialogResult;
	}
}
