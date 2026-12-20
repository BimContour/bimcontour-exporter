using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.Options;

internal class ConfigureFromConfigurationOptions<TOptions> : ConfigureOptions<TOptions> where TOptions : class
{
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresDynamicCode("Binding strongly typed objects to configuration values may require generating dynamic code at runtime.")]
	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCode("TOptions's dependent types may have their members trimmed. Ensure all required members are preserved.")]
	public ConfigureFromConfigurationOptions(IConfiguration config)
		: base((Action<TOptions>?)((TOptions options) =>
		{
			config.Bind(options);
		}))
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(config, "config");
	}
}
