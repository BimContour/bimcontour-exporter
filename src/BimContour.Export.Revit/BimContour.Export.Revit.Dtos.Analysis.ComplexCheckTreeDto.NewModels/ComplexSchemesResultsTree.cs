using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto.NewModels;

public class ComplexSchemesResultsTree
{
	public string SchemName { get; set; }

	public List<PositionTest> PositionComplexTests { get; set; }

	public List<ComplexRootCatsTreeDto> ComplexResultsTree { get; set; }
}
