using System.Collections.Generic;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

namespace BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;

public class ComplexPositionTreeItem : TreeItem
{
	public List<string> FailedTestNames { get; set; } = new List<string>();

	public ComplexPositionTreeItem(ComplexPositionsCatsTreeDto pos)
		: base(pos.Code + " " + pos.Name)
	{
		FailedTestNames = GetFailedTestNames(pos.PositionTestResults);
		if (!string.IsNullOrEmpty(pos.Description))
		{
			ToolTip.Add("Описание позиции: " + pos.Description);
		}
		if (FailedTestNames.Count != 0)
		{
			ToolTip.Add("Не пройденные тесты:");
			ToolTip.AddRange(FailedTestNames);
		}
		Tag = "position";
	}

	public ComplexPositionTreeItem(ComplexRootCatsTreeDto pos)
		: base(pos.Name)
	{
		Tag = "position";
	}
}
