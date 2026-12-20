using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

[ExposeServices(new Type[] { typeof(ITransientCachedServiceProvider) })]
internal class TransientCachedServiceProvider : CachedServiceProviderBase, ITransientCachedServiceProvider, ICachedServiceProviderBase, IKeyedServiceProvider, IServiceProvider, ITransientDependency
{
	public TransientCachedServiceProvider(IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
	}
}
