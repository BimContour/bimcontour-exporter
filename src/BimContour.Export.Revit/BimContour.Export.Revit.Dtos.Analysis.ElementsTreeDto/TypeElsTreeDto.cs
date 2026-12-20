using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class TypeElsTreeDto : TestNodeDto
{
	public List<InstanceElsTreeDto> Elements { get; set; }

	public string CategoryName { get; set; }
}
