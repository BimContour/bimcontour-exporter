using System.Collections.Generic;

namespace BimContourCore.Domain.Shared.Hashes;

internal class ConditionHashContainer
{
	public string Name { get; set; }

	public List<ConditionHashContainer> ConditionHashContainers { get; set; }

	public IConditionHash ConditionHash { get; set; }
}
