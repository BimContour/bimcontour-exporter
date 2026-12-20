using System.Collections.Generic;
using BimContour.Export.Revit.ViewModels;

namespace BimContour.Export.Revit.Dtos.Analysis.CatalogsTreeDto;

public class TestNodeDto : ViewModelBase
{
	public string Name { get; set; }

	public int PositionsCount { get; set; }

	public int AllPositionsCount { get; set; }

	public int MappedPositionsCount { get; set; }

	public int UnmappedPositionsCount { get; set; }

	public Dictionary<string, PositionTestResult> PositionTestResults { get; set; } = new Dictionary<string, PositionTestResult>();

	public int AllElementsCount { get; set; }

	public List<TestQueryDto> TestQueries { get; set; }
}
