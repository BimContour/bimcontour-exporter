namespace BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;

public class TestQueryDto
{
	public string Name => CatalogName + ": " + PositionName + " - " + TestName;

	public string CatalogName { get; set; }

	public string TestName { get; set; }

	public string Query { get; set; }

	public string PositionName { get; set; }

	public string Description { get; set; }
}
