namespace BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class TestResultDto : TestNodeDto
{
	public override string Tag => "test-result";

	public bool IsSucceeded { get; set; }

	public string Error { get; set; }
}
