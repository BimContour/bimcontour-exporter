using System.Diagnostics;

namespace System.Collections.Generic;

[DebuggerDisplay("{Value}", Name = "[{Key}]")]
internal readonly struct _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TKey Key { get; }

	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TValue Value { get; }

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem(TKey key, TValue value)
	{
		Key = key;
		Value = value;
	}

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem(KeyValuePair<TKey, TValue> keyValue)
	{
		Key = keyValue.Key;
		Value = keyValue.Value;
	}
}
