using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;

public class RootCatsTreeDto : TestNodeDto
{
	public List<PositionCatsTreeDto> Positions { get; set; }

	public int NotAllCompleteCount { get; set; }

	public int AllCompleteCount { get; set; }
}
