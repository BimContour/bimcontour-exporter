using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.Options;

internal class ConfigurationChangeTokenSource<TOptions> : IOptionsChangeTokenSource<TOptions>
{
	private readonly IConfiguration _config;

	public string Name { get; }

	public ConfigurationChangeTokenSource(IConfiguration config)
		: this(Options.DefaultName, config)
	{
	}

	public ConfigurationChangeTokenSource(string? name, IConfiguration config)
	{
		_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills.ThrowIfNull(config, "config");
		_config = config;
		Name = name ?? Options.DefaultName;
	}

	public IChangeToken GetChangeToken()
	{
		return _config.GetReloadToken();
	}
}
