using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ComplexRootCatsTreeDto : TestNodeDto
{
	public List<ComplexPositionsCatsTreeDto> Positions { get; set; }
}
