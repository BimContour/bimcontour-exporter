using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal class OptionsCache<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions> : IOptionsMonitorCache<TOptions> where TOptions : class
{
	private readonly ConcurrentDictionary<string, Lazy<TOptions>> _cache = new ConcurrentDictionary<string, Lazy<TOptions>>(1, 31, StringComparer.Ordinal);

	public void Clear()
	{
		_cache.Clear();
	}

	public virtual TOptions GetOrAdd(string? name, Func<TOptions> createOptions)
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(createOptions, "createOptions");
		if (name == null)
		{
			name = Options.DefaultName;
		}
		if (!_cache.TryGetValue(name, out Lazy<TOptions> value))
		{
			value = _cache.GetOrAdd(name, new Lazy<TOptions>(createOptions));
		}
		return value.Value;
	}

	internal TOptions GetOrAdd<TArg>(string? name, Func<string, TArg, TOptions> createOptions, TArg factoryArgument)
	{
		string localName = name;
		return GetOrAdd(name, () => createOptions(localName ?? Options.DefaultName, factoryArgument));
	}

	internal bool TryGetValue(string? name, [_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EMaybeNullWhen(false)] out TOptions options)
	{
		if (_cache.TryGetValue(name ?? Options.DefaultName, out Lazy<TOptions> value))
		{
			options = value.Value;
			return true;
		}
		options = null;
		return false;
	}

	public virtual bool TryAdd(string? name, TOptions options)
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(options, "options");
		return _cache.TryAdd(name ?? Options.DefaultName, new Lazy<TOptions>(() => options));
	}

	public virtual bool TryRemove(string? name)
	{
		Lazy<TOptions> value;
		return _cache.TryRemove(name ?? Options.DefaultName, out value);
	}
}
