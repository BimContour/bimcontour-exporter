using System;

namespace Volo.Abp;

internal class ApplicationShutdownContext
{
	public IServiceProvider ServiceProvider { get; }

	public ApplicationShutdownContext(IServiceProvider serviceProvider)
	{
		Check.NotNull(serviceProvider, "serviceProvider");
		ServiceProvider = serviceProvider;
	}
}
