using System;
using System.Collections.Generic;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

namespace BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;

public class ComplexResultTreeItem : TreeItem
{
	private bool isChecked;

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

	public event EventHandler<EventArgs> ChangeChecked;

	public ComplexResultTreeItem(ComplexResultDto result, List<string> tooltips, string posName, bool isCheckedPossible)
		: base(result.Name)
	{
		Tag = "result";
		PositionName = posName;
		ToolTip = tooltips;
		IsCheckedPossible = isCheckedPossible;
	}
}
