using System;

namespace Volo.Abp.DependencyInjection;

internal interface IServiceProviderAccessor
{
	IServiceProvider ServiceProvider { get; }
}
