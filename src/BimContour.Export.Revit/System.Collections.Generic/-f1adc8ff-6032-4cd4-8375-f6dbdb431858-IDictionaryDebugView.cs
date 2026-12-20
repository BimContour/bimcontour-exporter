using System.Diagnostics;

namespace System.Collections.Generic;

internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EIDictionaryDebugView<TKey, TValue>
{
	private readonly IDictionary<TKey, TValue> _dict;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>[] Items
	{
		get
		{
			KeyValuePair<TKey, TValue>[] array = new KeyValuePair<TKey, TValue>[_dict.Count];
			_dict.CopyTo(array, 0);
			_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>[] array2 = new _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDebugViewDictionaryItem<TKey, TValue>(array[i]);
			}
			return array2;
		}
	}

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EIDictionaryDebugView(IDictionary<TKey, TValue> dictionary)
	{
		_dict = dictionary ?? throw new ArgumentNullException("dictionary");
	}
}
