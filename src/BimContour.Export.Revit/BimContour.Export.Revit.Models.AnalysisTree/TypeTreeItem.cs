namespace BimContour.Export.Revit.Models.AnalysisTree;

public class TypeTreeItem : TreeItem
{
	public TypeTreeItem(string name)
		: base(name)
	{
		ToolTip.Add(name);
		Tag = "type";
	}
}
