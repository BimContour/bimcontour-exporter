using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class TestNodeDto
{
	public string Name { get; set; }

	public int PositionsCount { get; set; }

	public int AllPositionsCount { get; set; }

	public int MappedPositionsCount { get; set; }

	public int UnmappedPositionsCount { get; set; }

	public Dictionary<string, PositionTestResult> PositionTestResults { get; set; } = new Dictionary<string, PositionTestResult>();

	public int AllElementsCount { get; set; }

	public List<TestDto> TestFormulas { get; set; }

	public List<TestDto> TestQueries { get; set; }
}
