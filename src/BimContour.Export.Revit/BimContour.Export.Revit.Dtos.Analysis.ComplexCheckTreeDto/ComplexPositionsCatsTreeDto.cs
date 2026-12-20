using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ComplexPositionsCatsTreeDto : TestNodeDto
{
	public List<ComplexResultDto> Results { get; set; }

	public List<ComplexPositionsCatsTreeDto> Positions { get; set; }

	public string Code { get; set; }

	public string Description { get; set; }
}
