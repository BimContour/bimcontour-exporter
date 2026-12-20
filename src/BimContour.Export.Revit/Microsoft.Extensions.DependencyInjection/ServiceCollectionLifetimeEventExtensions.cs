using System;
using System.Collections.Generic;
using Volo.Abp.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionLifetimeEventExtensions
{
	public static void OnActivated(this IServiceCollection services, ServiceDescriptor descriptor, Action<IOnServiceActivatedContext> onActivatedAction)
	{
		GetOrCreateOnActivatedActionList(services).Add(new KeyValuePair<ServiceDescriptor, Action<IOnServiceActivatedContext>>(descriptor, onActivatedAction));
	}

	public static ServiceActivatedActionList GetServiceActivatedActionList(this IServiceCollection services)
	{
		return GetOrCreateOnActivatedActionList(services);
	}

	private static ServiceActivatedActionList GetOrCreateOnActivatedActionList(IServiceCollection services)
	{
		ServiceActivatedActionList serviceActivatedActionList = services.GetSingletonInstanceOrNull<IObjectAccessor<ServiceActivatedActionList>>()?.Value;
		if (serviceActivatedActionList == null)
		{
			serviceActivatedActionList = new ServiceActivatedActionList();
			services.AddObjectAccessor(serviceActivatedActionList);
		}
		return serviceActivatedActionList;
	}
}
