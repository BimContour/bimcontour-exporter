using System;
using System.Collections.Generic;

namespace Volo.Abp.EventBus.Distributed;

internal class InboxConfigDictionary : Dictionary<string, InboxConfig>
{
	public void Configure(Action<InboxConfig> configAction)
	{
		Configure("Default", configAction);
	}

	public void Configure(string outboxName, Action<InboxConfig> configAction)
	{
		InboxConfig orAdd = this.GetOrAdd(outboxName, () => new InboxConfig(outboxName));
		configAction(orAdd);
	}
}
