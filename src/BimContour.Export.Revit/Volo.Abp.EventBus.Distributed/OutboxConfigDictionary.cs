using System;
using System.Collections.Generic;

namespace Volo.Abp.EventBus.Distributed;

internal class OutboxConfigDictionary : Dictionary<string, OutboxConfig>
{
	public void Configure(Action<OutboxConfig> configAction)
	{
		Configure("Default", configAction);
	}

	public void Configure(string outboxName, Action<OutboxConfig> configAction)
	{
		OutboxConfig orAdd = this.GetOrAdd(outboxName, () => new OutboxConfig(outboxName));
		configAction(orAdd);
	}
}
