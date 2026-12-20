using System;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionContainerBuilderExtensions
{
	public static ServiceProvider BuildServiceProvider(this IServiceCollection services)
	{
		return services.BuildServiceProvider(ServiceProviderOptions.Default);
	}

	public static ServiceProvider BuildServiceProvider(this IServiceCollection services, bool validateScopes)
	{
		return services.BuildServiceProvider(new ServiceProviderOptions
		{
			ValidateScopes = validateScopes
		});
	}

	public static ServiceProvider BuildServiceProvider(this IServiceCollection services, ServiceProviderOptions options)
	{
		_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EExceptionPolyfills.ThrowIfNull(services, "services");
		_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EExceptionPolyfills.ThrowIfNull(options, "options");
		return new ServiceProvider(services, options);
	}
}
