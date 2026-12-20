using System;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class RelationGroupDto : ElementGroupBaseDto
{
	public override string Tag => "relation-group";

	public override bool IsEmpty => Tests == null;

	public string VarName { get; set; }

	public string Reduction { get; set; }

	public DependType DependType { get; set; }

	public ComplexNodeBase ParentGroup { get; set; }

	public override string Name
	{
		get
		{
			switch (DependType)
			{
			case DependType.Collision:
				return "RelationsColl";
			case DependType.ByOverlapping:
				return "OverlappingColl";
			case DependType.Duplicate:
				return "RelationsDupl";
			case DependType.Variable:
				if (Reduction != null)
				{
					return "RelationsVar " + VarName + " (" + Reduction + ")";
				}
				return "RelationsVar";
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}
}
