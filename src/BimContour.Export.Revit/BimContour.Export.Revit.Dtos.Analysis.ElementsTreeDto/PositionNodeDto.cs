using System;
using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;

public class PositionNodeDto : TestNodeDto
{
	public string Code { get; set; }

	public Guid CatalogId { get; set; }

	public string CatalogName { get; set; }

	public bool IsActive { get; set; }

	public bool IsMapped { get; set; }

	public bool IsAllPassed { get; set; }

	public List<PositionNodeDto> Positions { get; set; }

	public List<PositionNodeDto> ElementGroups { get; set; }

	public List<InstanceNodeDto> Elements { get; set; }

	public virtual string ColorString { get; set; }
}
