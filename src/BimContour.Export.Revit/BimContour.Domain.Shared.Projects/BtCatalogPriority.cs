using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal class BtCatalogPriority
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public bool IsUse { get; set; } = false;

	[Obsolete]
	public List<Guid> FilterTwigIds { get; set; }

	public CatalogPriorityType Type { get; set; }

	public bool IsSelfPrice { get; set; }

	public string ColorString { get; set; }
}
