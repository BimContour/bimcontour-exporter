using System;
using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;

public class PositionCatsTreeDto : PositionNodeDto
{
	public int NotAllCompleteCount { get; set; }

	public int AllCompleteCount { get; set; }

	public bool IsMappingRequiredFailed { get; set; }

	public Dictionary<Guid, bool> TestMap { get; set; }
}
