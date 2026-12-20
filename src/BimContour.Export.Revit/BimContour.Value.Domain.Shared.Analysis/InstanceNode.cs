using System;

namespace BimContour.Value.Domain.Shared.Analysis;

internal class InstanceNode : CostNode, IHasElementId
{
	public Guid ElementGuid { get; set; }

	public string ElementId { get; set; }

	public int ElNum { get; set; }
}
