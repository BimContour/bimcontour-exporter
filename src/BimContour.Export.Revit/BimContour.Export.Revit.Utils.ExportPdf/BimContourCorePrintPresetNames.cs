using BimContour.Export.Revit.Models.ExportPdf;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class BimContourCorePrintPresetNames
{
	public static string BuildPresetName(SheetPaperFormat paper)
	{
		return "BimContourCore_" + paper.PrintFormatName;
	}
}
