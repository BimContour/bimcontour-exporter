using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

namespace BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;

public class TestElementTreeItem : TreeItem
{
	private bool isChecked;

	public string GroupName { get; set; }

	public string ResultName { get; set; }

	public string PositionName { get; set; }

	public ElementId ElementId { get; private set; }

	public bool ElementIsFound { get; private set; }

	public Element Element { get; private set; }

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

	public TestElementTreeItem(Document doc, string name, ComplexPositionsCatsTreeDto pos, List<string> toolTips, List<string> failedTestNames, string resName = "", string groupName = "", bool isCheckedPossible = false)
		: base(name)
	{
		ParseElementId(name, doc);
		Tag = "test-element";
		ResultName = resName;
		GroupName = groupName;
		IsCheckedPossible = isCheckedPossible;
		PositionName = pos.Name;
		ToolTip = toolTips;
		FailedTestNames = failedTestNames;
	}

	private void ParseElementId(string name, Document doc)
	{
		if (string.IsNullOrEmpty(name) || !int.TryParse(Name.Split('-').First(), out var result))
		{
			return;
		}
		try
		{
			ElementId = new ElementId(result);
			SetElement(doc);
		}
		catch
		{
			ElementId = ElementId.InvalidElementId;
		}
	}

	private void SetElement(Document doc)
	{
		RefreshPresence(doc);
	}

	public bool RefreshPresence(Document doc)
	{
		if (doc == null || (object)ElementId == null || ElementId == ElementId.InvalidElementId)
		{
			ClearElement();
			return false;
		}
		try
		{
			if (Element != null && !Element.IsValidObject)
			{
				ClearElement();
			}
			Element element = doc.GetElement(ElementId);
			if (element == null || !element.IsValidObject)
			{
				ClearElement();
				return false;
			}
			Element = element;
			ElementIsFound = true;
			return true;
		}
		catch
		{
			ClearElement();
			return false;
		}
	}

	private void ClearElement()
	{
		Element = null;
		ElementIsFound = false;
	}
}
