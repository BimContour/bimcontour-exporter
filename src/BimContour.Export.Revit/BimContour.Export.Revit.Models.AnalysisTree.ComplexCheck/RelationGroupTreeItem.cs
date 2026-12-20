using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;

internal class RelationGroupTreeItem : TreeItem
{
	public List<string> FailedTestNames { get; set; }

	public RelationGroupTreeItem(string name, List<string> tooltip, List<string> failedTestNames)
		: base(name)
	{
		ToolTip = tooltip;
		Tag = "relation-group";
		FailedTestNames = failedTestNames;
	}
}
