using System;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp;

internal class ApplicationInitializationContext : IServiceProviderAccessor
{
	public IServiceProvider ServiceProvider { get; set; }

	public ApplicationInitializationContext(IServiceProvider serviceProvider)
	{
		Check.NotNull(serviceProvider, "serviceProvider");
		ServiceProvider = serviceProvider;
	}
}
