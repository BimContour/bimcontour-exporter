using System.Collections.Generic;
using BimContour.Domain.Shared.Projects;

namespace BimContour.Value.Domain.Shared.Projects;

internal class BtvCatalogPriority : BtCatalogPriority
{
	public List<FilterTwig> FilterTwigEntities { get; set; }

	public int Priority { get; set; } = 1;

	public bool DisableLinks { get; set; }
}
