using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal readonly struct LinkedSheetDocument
{
	public Document Document { get; }

	public string DisplayTitle { get; }

	public LinkedSheetDocument(Document document, string displayTitle)
	{
		Document = document;
		DisplayTitle = displayTitle;
	}
}
