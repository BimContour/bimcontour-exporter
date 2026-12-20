using System;

namespace Microsoft.Extensions.Configuration;

internal static class ChainedBuilderExtensions
{
	public static IConfigurationBuilder AddConfiguration(this IConfigurationBuilder configurationBuilder, IConfiguration config)
	{
		return configurationBuilder.AddConfiguration(config, shouldDisposeConfiguration: false);
	}

	public static IConfigurationBuilder AddConfiguration(this IConfigurationBuilder configurationBuilder, IConfiguration config, bool shouldDisposeConfiguration)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(configurationBuilder, "configurationBuilder");
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(config, "config");
		configurationBuilder.Add(new ChainedConfigurationSource
		{
			Configuration = config,
			ShouldDisposeConfiguration = shouldDisposeConfiguration
		});
		return configurationBuilder;
	}
}
