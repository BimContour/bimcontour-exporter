using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal class OverridenTwig
{
	public Guid TwigId { get; set; }

	public Dictionary<string, object> OverridenProperties { get; set; }

	public OverridenTwig(Guid twigId)
	{
		TwigId = twigId;
	}
}
