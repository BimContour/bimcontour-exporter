using System;

namespace Volo.Abp.DependencyInjection;

internal interface IClientScopeServiceProviderAccessor
{
	IServiceProvider ServiceProvider { get; }
}
