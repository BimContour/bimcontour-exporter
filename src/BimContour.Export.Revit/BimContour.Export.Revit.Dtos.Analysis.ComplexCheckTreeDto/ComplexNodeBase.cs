using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ComplexNodeBase
{
	public Dictionary<string, PositionTestResult> PositionTestResults { get; set; } = new Dictionary<string, PositionTestResult>();
}
