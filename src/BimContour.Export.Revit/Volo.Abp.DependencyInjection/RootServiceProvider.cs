using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

[ExposeServices(new Type[] { typeof(IRootServiceProvider) })]
internal class RootServiceProvider : IRootServiceProvider, IKeyedServiceProvider, IServiceProvider, ISingletonDependency
{
	protected IServiceProvider ServiceProvider { get; }

	public RootServiceProvider(IObjectAccessor<IServiceProvider> objectAccessor)
	{
		ServiceProvider = objectAccessor.Value;
	}

	public virtual object? GetService(Type serviceType)
	{
		return ServiceProvider.GetService(serviceType);
	}

	public object? GetKeyedService(Type serviceType, object? serviceKey)
	{
		return ServiceProvider.GetKeyedService(serviceType, serviceKey);
	}

	public virtual object GetRequiredKeyedService(Type serviceType, object? serviceKey)
	{
		return ServiceProvider.GetRequiredKeyedService(serviceType, serviceKey);
	}
}
