using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration.Memory;

namespace Microsoft.Extensions.Configuration;

internal static class MemoryConfigurationBuilderExtensions
{
	public static IConfigurationBuilder AddInMemoryCollection(this IConfigurationBuilder configurationBuilder)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(configurationBuilder, "configurationBuilder");
		configurationBuilder.Add(new MemoryConfigurationSource());
		return configurationBuilder;
	}

	public static IConfigurationBuilder AddInMemoryCollection(this IConfigurationBuilder configurationBuilder, IEnumerable<KeyValuePair<string, string?>>? initialData)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(configurationBuilder, "configurationBuilder");
		configurationBuilder.Add(new MemoryConfigurationSource
		{
			InitialData = initialData
		});
		return configurationBuilder;
	}
}
