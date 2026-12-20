using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

internal class ServiceActivatedActionList : List<KeyValuePair<ServiceDescriptor, Action<IOnServiceActivatedContext>>>
{
	public List<Action<IOnServiceActivatedContext>> GetActions(ServiceDescriptor descriptor)
	{
		return (from x in this
			where x.Key == descriptor
			select x.Value).ToList();
	}
}
