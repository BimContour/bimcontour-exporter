using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

internal interface IRootServiceProvider : IKeyedServiceProvider, IServiceProvider
{
}
