using System.Collections.Generic;
using BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto.NewModels;
using BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;
using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

namespace BimContour.Export.Revit.Dtos.Analysis;

public class ResultTreesDto
{
	public List<ComplexSchemesResultsTree> ComplexSchemesResultsTree { get; set; }

	public List<ElementStatusElsTreeDto> ElementsResultsTree { get; set; }

	public List<RootCatsTreeDto> CatalogsResultsTree { get; set; }

	public List<ComplexRootCatsTreeDto> ComplexResultsTree { get; set; }

	public List<CollisionMatrixResultDto> CollisionMatrixResults { get; set; }
}
