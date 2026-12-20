using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class CategoryElsTreeDto : TestNodeDto
{
	public List<TypeElsTreeDto> TypeGroups { get; set; }
}
