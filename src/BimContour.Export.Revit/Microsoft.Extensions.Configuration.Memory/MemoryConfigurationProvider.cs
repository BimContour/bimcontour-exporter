using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration.Memory;

internal class MemoryConfigurationProvider : ConfigurationProvider, IEnumerable<KeyValuePair<string, string?>>, IEnumerable
{
	private readonly MemoryConfigurationSource _source;

	public MemoryConfigurationProvider(MemoryConfigurationSource source)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(source, "source");
		_source = source;
		if (_source.InitialData == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> initialDatum in _source.InitialData)
		{
			Data.Add(initialDatum.Key, initialDatum.Value);
		}
	}

	public void Add(string key, string? value)
	{
		Data.Add(key, value);
	}

	public IEnumerator<KeyValuePair<string, string?>> GetEnumerator()
	{
		return Data.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
