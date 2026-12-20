using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ElementGroupDto : ElementGroupBaseDto
{
	public bool IsActive
	{
		get
		{
			if (ElementGroups == null)
			{
				return Relations == null;
			}
			return false;
		}
	}

	public override bool IsEmpty => PositionTestResults.Count == 0;

	public string VarName { get; set; }

	public override string Tag
	{
		get
		{
			if (ElementGroups == null && Relations == null)
			{
				return "element-group-active";
			}
			return "element-group";
		}
	}

	public object GroupingValue { get; set; }

	public List<ElementGroupDto> ElementGroups { get; set; }

	public List<RelationGroupDto> Relations { get; set; }

	public override string Name
	{
		get
		{
			if (GroupingValue != null)
			{
				return $"{GroupingValue} ({VarName})";
			}
			return "AllElements";
		}
	}

	public override ObservableCollection<NodeModel> Childs
	{
		get
		{
			List<NodeModel> list = new List<NodeModel>();
			if (ElementGroups != null)
			{
				list.AddRange(ElementGroups);
			}
			if (Relations != null)
			{
				list.AddRange(Relations);
			}
			list.AddRange(Elements);
			return new ObservableCollection<NodeModel>(list);
		}
	}

	public List<TestElementDto> GetAllElements()
	{
		return Elements.ToList();
	}
}
