using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

internal interface ITransientCachedServiceProvider : ICachedServiceProviderBase, IKeyedServiceProvider, IServiceProvider
{
}
