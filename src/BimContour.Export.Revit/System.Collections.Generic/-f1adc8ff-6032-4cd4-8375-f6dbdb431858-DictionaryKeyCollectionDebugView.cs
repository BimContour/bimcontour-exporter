using System.Diagnostics;

namespace System.Collections.Generic;

internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDictionaryKeyCollectionDebugView<TKey, TValue>
{
	private readonly ICollection<TKey> _collection;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public TKey[] Items
	{
		get
		{
			TKey[] array = new TKey[_collection.Count];
			_collection.CopyTo(array, 0);
			return array;
		}
	}

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDictionaryKeyCollectionDebugView(ICollection<TKey> collection)
	{
		_collection = collection ?? throw new ArgumentNullException("collection");
	}
}
