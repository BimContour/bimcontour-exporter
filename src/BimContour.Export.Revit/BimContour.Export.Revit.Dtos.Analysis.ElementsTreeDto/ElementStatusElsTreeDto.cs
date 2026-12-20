using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class ElementStatusElsTreeDto : TestNodeDto
{
	public List<CategoryElsTreeDto> CategoryGroups { get; set; }

	public EvalTestStatus Status { get; set; }
}
