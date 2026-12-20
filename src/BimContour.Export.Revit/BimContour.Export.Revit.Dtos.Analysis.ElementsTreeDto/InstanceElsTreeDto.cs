using System;
using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class InstanceElsTreeDto : TestNodeDto
{
	public Guid ElementGuid { get; set; }

	public List<PositionElsTreeDto> Positions { get; set; }

	public List<PositionElsTreeDto> IntermediatePositions { get; set; }

	public EvalTestStatus Status { get; set; }

	public string TypeName { get; set; }
}
