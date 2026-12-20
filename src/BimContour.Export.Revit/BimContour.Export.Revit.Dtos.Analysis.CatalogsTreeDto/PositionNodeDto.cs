using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models;

namespace BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;

public class PositionNodeDto : TestNodeDto
{
	private bool _isSelected;

	public string PositionName => CatalogName + ": " + Code + " " + Name;

	public Element Element { get; private set; }

	public bool ElementIsFound { get; private set; }

	public ElementId ElementId { get; private set; }

	public List<AnalysisOfElementToolTip> ToolTip { get; set; } = new List<AnalysisOfElementToolTip>();

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Code { get; set; }

	public Guid CatalogId { get; set; }

	public string CatalogName { get; set; }

	public bool IsActive { get; set; }

	public bool IsMapped { get; set; }

	public bool IsAllPassed { get; set; }

	public List<PositionNodeDto> Positions { get; set; }

	public List<PositionNodeDto> ElementGroups { get; set; }

	public List<PositionNodeDto> Elements { get; set; }

	public void SetData()
	{
		SetElementId();
		SetToolTip();
	}

	private void SetElementId()
	{
		if (Name != null && int.TryParse(Name.Split('-').First(), out var result))
		{
			ElementId = new ElementId(result);
		}
	}

	private void SetToolTip()
	{
		if (PositionTestResults.Count == 0)
		{
			ToolTip.Add(new AnalysisOfElementToolTip("нет контрольных точек", null));
		}
		PositionTestResults.Values.ToList().ForEach((PositionTestResult x) =>
		{
			ToolTip.Add(new AnalysisOfElementToolTip(x.Name, x.SucceededCount == 1));
		});
	}

	public void TrySetElement(Document doc)
	{
		if ((object)ElementId != null && doc != null)
		{
			Element element = doc.GetElement(ElementId);
			if (element != null)
			{
				Element = element;
				ElementIsFound = true;
			}
		}
	}
}
