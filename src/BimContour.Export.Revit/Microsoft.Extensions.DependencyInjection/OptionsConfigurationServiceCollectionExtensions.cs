using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class OptionsConfigurationServiceCollectionExtensions
{
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, IConfiguration config) where TOptions : class
	{
		return services.Configure<TOptions>(Microsoft.Extensions.Options.Options.DefaultName, config);
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, string? name, IConfiguration config) where TOptions : class
	{
		return services.Configure<TOptions>(name, config, (BinderOptions _) =>
		{
		});
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, IConfiguration config, Action<BinderOptions>? configureBinder) where TOptions : class
	{
		return services.Configure<TOptions>(Microsoft.Extensions.Options.Options.DefaultName, config, configureBinder);
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, string? name, IConfiguration config, Action<BinderOptions>? configureBinder) where TOptions : class
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(services, "services");
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(config, "config");
		services.AddOptions();
		services.AddSingleton((IOptionsChangeTokenSource<TOptions>)new ConfigurationChangeTokenSource<TOptions>(name, config));
		return services.AddSingleton((IConfigureOptions<TOptions>)new NamedConfigureFromConfigurationOptions<TOptions>(name, config, configureBinder));
	}
}
