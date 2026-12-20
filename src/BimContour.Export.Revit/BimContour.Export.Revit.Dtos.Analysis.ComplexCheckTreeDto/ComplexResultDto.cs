using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ComplexResultDto : TestNodeDto
{
	public List<ElementGroupDto> Groups { get; set; }

	public List<string> TestNames { get; set; }
}
