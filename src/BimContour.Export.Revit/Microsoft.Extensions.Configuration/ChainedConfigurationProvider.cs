using System;
using System.Collections.Generic;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.Configuration;

internal class ChainedConfigurationProvider : IConfigurationProvider, IDisposable
{
	private readonly IConfiguration _config;

	private readonly bool _shouldDisposeConfig;

	public IConfiguration Configuration => _config;

	public ChainedConfigurationProvider(ChainedConfigurationSource source)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(source, "source");
		_config = source.Configuration ?? throw new ArgumentException(_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ESR.Format(_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ESR.InvalidNullArgument, "source.Configuration"), "source");
		_shouldDisposeConfig = source.ShouldDisposeConfiguration;
	}

	public bool TryGet(string key, out string? value)
	{
		value = _config[key];
		return !string.IsNullOrEmpty(value);
	}

	public void Set(string key, string? value)
	{
		_config[key] = value;
	}

	public IChangeToken GetReloadToken()
	{
		return _config.GetReloadToken();
	}

	public void Load()
	{
	}

	public IEnumerable<string> GetChildKeys(IEnumerable<string> earlierKeys, string? parentPath)
	{
		IConfiguration configuration;
		if (parentPath != null)
		{
			IConfiguration section = _config.GetSection(parentPath);
			configuration = section;
		}
		else
		{
			configuration = _config;
		}
		List<string> list = new List<string>();
		foreach (IConfigurationSection child in configuration.GetChildren())
		{
			list.Add(child.Key);
		}
		list.AddRange(earlierKeys);
		list.Sort(ConfigurationKeyComparer.Comparison);
		return list;
	}

	public void Dispose()
	{
		if (_shouldDisposeConfig)
		{
			(_config as IDisposable)?.Dispose();
		}
	}
}
