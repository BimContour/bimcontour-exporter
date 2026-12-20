using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class OptionsBuilderConfigurationExtensions
{
	internal const string RequiresDynamicCodeMessage = "Binding strongly typed objects to configuration values may require generating dynamic code at runtime.";

	internal const string TrimmingRequiredUnreferencedCodeMessage = "TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.";

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static OptionsBuilder<TOptions> Bind<TOptions>(this OptionsBuilder<TOptions> optionsBuilder, IConfiguration config) where TOptions : class
	{
		return optionsBuilder.Bind(config, (BinderOptions _) =>
		{
		});
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static OptionsBuilder<TOptions> Bind<TOptions>(this OptionsBuilder<TOptions> optionsBuilder, IConfiguration config, Action<BinderOptions>? configureBinder) where TOptions : class
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(optionsBuilder, "optionsBuilder");
		optionsBuilder.Services.Configure<TOptions>(optionsBuilder.Name, config, configureBinder);
		return optionsBuilder;
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public static OptionsBuilder<TOptions> BindConfiguration<TOptions>(this OptionsBuilder<TOptions> optionsBuilder, string configSectionPath, Action<BinderOptions>? configureBinder = null) where TOptions : class
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(optionsBuilder, "optionsBuilder");
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(configSectionPath, "configSectionPath");
		optionsBuilder.Configure((TOptions opts, IConfiguration config) =>
		{
			IConfiguration configuration;
			if (!string.Equals("", configSectionPath, StringComparison.OrdinalIgnoreCase))
			{
				IConfiguration section = config.GetSection(configSectionPath);
				configuration = section;
			}
			else
			{
				configuration = config;
			}
			configuration.Bind(opts, configureBinder);
		});
		optionsBuilder.Services.AddSingleton<IOptionsChangeTokenSource<TOptions>, ConfigurationChangeTokenSource<TOptions>>((IServiceProvider sp) => new ConfigurationChangeTokenSource<TOptions>(optionsBuilder.Name, sp.GetRequiredService<IConfiguration>()));
		return optionsBuilder;
	}
}
