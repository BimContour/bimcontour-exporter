using System;
using System.Collections.Generic;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

namespace BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;

public class ElementGroupTreeItem : TreeItem
{
	private bool isChecked;

	public string ResultName { get; set; }

	public string PositionName { get; set; }

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			isChecked = value;
			if (ChangeChecked != null)
			{
				ChangeChecked(this, EventArgs.Empty);
			}
			OnPropertyChanged("IsChecked");
		}
	}

	public bool IsCheckedPossible { get; set; }

	public List<string> FailedTestNames { get; set; }

	public event EventHandler<EventArgs> ChangeChecked;

	public ElementGroupTreeItem(ElementGroupDto group, ComplexPositionsCatsTreeDto pos, string resultName, bool isCheckedPossible)
		: base(group.Name)
	{
		Tag = "group";
		PositionName = pos.Name;
		ResultName = resultName;
		IsCheckedPossible = isCheckedPossible;
		if (!string.IsNullOrEmpty(pos.Description))
		{
			ToolTip.Add("Описание позиции: " + pos.Description);
		}
		List<string> list = (FailedTestNames = GetFailedTestNames(group.PositionTestResults));
		if (list.Count != 0)
		{
			ToolTip.Add("Не пройденные тесты:");
			ToolTip.AddRange(list);
		}
	}
}
