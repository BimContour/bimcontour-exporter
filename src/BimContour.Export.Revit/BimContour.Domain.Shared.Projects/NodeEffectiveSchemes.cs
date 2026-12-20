using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal sealed class NodeEffectiveSchemes
{
	public Dictionary<string, List<Guid>> Effective { get; set; } = new Dictionary<string, List<Guid>>();

	public HashSet<string> Own { get; set; } = new HashSet<string>();
}
