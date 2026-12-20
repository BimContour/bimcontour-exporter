using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.CheckInfo;

namespace BimContour.Export.Revit.Models.AnalysisTree;

public class InstanceTreeItem : TreeItem
{
	private bool isChecked;

	public ElementId ElementId { get; private set; }

	public bool ElementIsFound { get; private set; }

	public Element Element { get; private set; }

	public List<string> TestQueryNames { get; private set; } = new List<string>();

	public List<ElementCheckFailure> CheckFailures { get; private set; } = new List<ElementCheckFailure>();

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

	public event EventHandler<EventArgs> ChangeChecked;

	public InstanceTreeItem(string name, Document doc, List<PositionElsTreeDto> positions)
		: base(name)
	{
		ParseElementId(name, doc);
		if (positions != null && positions.Any())
		{
			SetToolTip(positions);
		}
		Tag = "instance";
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

	private void SetToolTip(List<PositionElsTreeDto> positions)
	{
		if (!ElementIsFound)
		{
			string item = LocalizationManager.Instance.Localize("ElementNotFound") as string;
			ToolTip.Add(item);
		}
		foreach (PositionElsTreeDto position in positions)
		{
			foreach (PositionTestResult faild in position.PositionTestResults.Values.Where((PositionTestResult x) => x.FailedCount == 1).ToList())
			{
				object obj = position.TestQueries?.Where((TestDto x) => x.TestName == faild.Name).FirstOrDefault() ?? null;
				TestDto testDto = position.TestFormulas?.Where((TestDto x) => x.TestName == faild.Name).FirstOrDefault() ?? null;
				string text = string.Empty;
				object obj2 = LocalizationManager.Instance.Localize("NoDescription");
				if (obj == null)
				{
					obj = testDto;
				}
				TestDto testDto2 = (TestDto)obj;
				if (testDto2 != null)
				{
					string description = testDto2.Description ?? (obj2 as string) ?? string.Empty;
					text = testDto2.PositionName + ". " + faild.Name;
					CheckFailures.Add(new ElementCheckFailure
					{
						PositionCode = (position.Code ?? string.Empty),
						PositionName = (testDto2.PositionName ?? position.Name ?? string.Empty),
						ControlPoint = (faild.Name ?? string.Empty),
						Description = description
					});
				}
				if (!text.Equals(string.Empty))
				{
					ToolTip.Add(text);
					TestQueryNames.Add(text);
				}
			}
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
