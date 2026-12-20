using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

[ExposeServices(new Type[] { typeof(ICachedServiceProvider) })]
internal class CachedServiceProvider : CachedServiceProviderBase, ICachedServiceProvider, ICachedServiceProviderBase, IKeyedServiceProvider, IServiceProvider, IScopedDependency
{
	public CachedServiceProvider(IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
	}
}
