using System.Diagnostics;

namespace System.Collections.Generic;

internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDictionaryValueCollectionDebugView<TKey, TValue>
{
	private readonly ICollection<TValue> _collection;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public TValue[] Items
	{
		get
		{
			TValue[] array = new TValue[_collection.Count];
			_collection.CopyTo(array, 0);
			return array;
		}
	}

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDictionaryValueCollectionDebugView(ICollection<TValue> collection)
	{
		_collection = collection ?? throw new ArgumentNullException("collection");
	}
}
