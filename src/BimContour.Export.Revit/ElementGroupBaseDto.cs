using System.Collections.Generic;
using BimContour.Export.Revit.Dtos;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;

public class ElementGroupBaseDto : TestNodeDto
{
	public List<TestElementDto> Elements { get; set; }

	public List<TestResultDto> Tests { get; set; }
}
