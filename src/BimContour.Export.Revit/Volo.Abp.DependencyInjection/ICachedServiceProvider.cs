using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

internal interface ICachedServiceProvider : ICachedServiceProviderBase, IKeyedServiceProvider, IServiceProvider
{
}
