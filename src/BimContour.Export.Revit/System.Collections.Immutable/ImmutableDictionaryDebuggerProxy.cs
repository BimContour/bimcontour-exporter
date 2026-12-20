using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace System.Collections.Immutable;

internal sealed class ImmutableDictionaryDebuggerProxy<TKey, TValue>
{
	private readonly IReadOnlyDictionary<TKey, TValue> _dictionary;

	private _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>[] _cachedContents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>[] Contents => _cachedContents ?? (_cachedContents = _dictionary.Select((KeyValuePair<TKey, TValue> kv) => new _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>(kv)).ToArray(_dictionary.Count));

	public ImmutableDictionaryDebuggerProxy(IReadOnlyDictionary<TKey, TValue> dictionary)
	{
		Requires.NotNull(dictionary, "dictionary");
		_dictionary = dictionary;
	}
}
