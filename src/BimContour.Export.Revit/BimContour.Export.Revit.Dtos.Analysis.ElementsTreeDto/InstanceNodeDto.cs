using System;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class InstanceNodeDto : TestNodeDto
{
	public Guid ElementGuid { get; set; }

	public bool IsMapped { get; set; }

	public bool IsActive { get; set; }
}
