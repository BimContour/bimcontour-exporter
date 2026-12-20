using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration;

internal class ConfigurationBuilder : IConfigurationBuilder
{
	private readonly List<IConfigurationSource> _sources = new List<IConfigurationSource>();

	public IList<IConfigurationSource> Sources => _sources;

	public IDictionary<string, object> Properties { get; } = new Dictionary<string, object>();

	public IConfigurationBuilder Add(IConfigurationSource source)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(source, "source");
		_sources.Add(source);
		return this;
	}

	public IConfigurationRoot Build()
	{
		List<IConfigurationProvider> list = new List<IConfigurationProvider>();
		foreach (IConfigurationSource source in _sources)
		{
			IConfigurationProvider item = source.Build(this);
			list.Add(item);
		}
		return new ConfigurationRoot(list);
	}
}
