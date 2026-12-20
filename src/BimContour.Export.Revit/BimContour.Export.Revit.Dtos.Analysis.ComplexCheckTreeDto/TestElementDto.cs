using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class TestElementDto : TestNodeDto, IElementsNodeDto
{
	public override string Tag => "test-element";

	public string Category { get; set; }

	public string Type { get; set; }

	public override bool IsEmpty => false;

	public bool ElementIsFound { get; set; }

	public ElementId ElementId { get; set; }

	public new string Id { get; set; }

	public Guid Guid { get; set; }

	public Dictionary<string, object> LocalVars { get; set; }

	public List<RelationGroupDto> Relations { get; set; }

	public Element Element { get; set; }

	public override ObservableCollection<NodeModel> Childs => new ObservableCollection<NodeModel>(Relations ?? new List<RelationGroupDto>());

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

	public string GenElementGuidsString()
	{
		return $"['{Guid}']";
	}

	List<Guid> IElementsNodeDto.GenElementGuids()
	{
		return new List<Guid> { Guid };
	}
}
