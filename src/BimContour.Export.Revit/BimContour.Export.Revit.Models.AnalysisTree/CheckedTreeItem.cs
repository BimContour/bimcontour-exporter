namespace BimContour.Export.Revit.Models.AnalysisTree;

internal class CheckedTreeItem
{
	public string ElementName { get; set; }

	public bool IsChecked { get; set; }

	public string PositionName { get; set; }

	public string GroupName { get; set; }

	public string ResultName { get; set; }
}
