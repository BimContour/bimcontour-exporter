namespace BimContour.Export.Revit.Models.AnalysisTree;

public class CategoryTreeItem : TreeItem
{
	public int PositionsCount { get; }

	public CategoryTreeItem(string name, int positionsCount)
		: base(name)
	{
		ToolTip.Add(name);
		Tag = "category";
		PositionsCount = positionsCount;
	}
}
