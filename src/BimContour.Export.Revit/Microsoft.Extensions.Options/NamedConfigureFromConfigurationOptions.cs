using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.Options;

internal class NamedConfigureFromConfigurationOptions<TOptions> : ConfigureNamedOptions<TOptions> where TOptions : class
{
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public NamedConfigureFromConfigurationOptions(string? name, IConfiguration config)
		: this(name, config, (Action<BinderOptions>?)((BinderOptions _) =>
		{
		}))
	{
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public NamedConfigureFromConfigurationOptions(string? name, IConfiguration config, Action<BinderOptions>? configureBinder)
		: base(name, (Action<TOptions>?)((TOptions options) =>
		{
			config.Bind(options, configureBinder);
		}))
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(config, "config");
	}
}
