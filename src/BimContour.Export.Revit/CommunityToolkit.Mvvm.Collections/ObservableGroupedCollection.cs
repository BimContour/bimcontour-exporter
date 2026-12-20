using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Collections;

internal sealed class ObservableGroupedCollection<TKey, TElement> : ObservableCollection<ObservableGroup<TKey, TElement>>, ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable where TKey : notnull
{
	IEnumerable<TElement> ILookup<TKey, TElement>.this[TKey key]
	{
		get
		{
			IEnumerable<TElement> enumerable = null;
			if (key != null)
			{
				enumerable = this.FirstGroupByKeyOrDefault(key);
			}
			return enumerable ?? Enumerable.Empty<TElement>();
		}
	}

	public ObservableGroupedCollection()
	{
	}

	public ObservableGroupedCollection(IEnumerable<IGrouping<TKey, TElement>> collection)
		: base(collection?.Select((IGrouping<TKey, TElement> group) => new ObservableGroup<TKey, TElement>(group)))
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool TryGetList([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhen(true)] out List<ObservableGroup<TKey, TElement>>? list)
	{
		list = Items as List<ObservableGroup<TKey, TElement>>;
		return list != null;
	}

	bool ILookup<TKey, TElement>.Contains(TKey key)
	{
		if (key != null)
		{
			return this.FirstGroupByKey(key) != null;
		}
		return false;
	}

	IEnumerator<IGrouping<TKey, TElement>> IEnumerable<IGrouping<TKey, TElement>>.GetEnumerator()
	{
		return GetEnumerator();
	}
}
