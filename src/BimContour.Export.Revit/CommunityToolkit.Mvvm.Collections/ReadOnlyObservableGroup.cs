using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace CommunityToolkit.Mvvm.Collections;

[DebuggerDisplay("Key = {Key}, Count = {Count}")]
internal sealed class ReadOnlyObservableGroup<TKey, TElement> : ReadOnlyObservableCollection<TElement>, IReadOnlyObservableGroup<TKey, TElement>, IReadOnlyObservableGroup<TKey>, IReadOnlyObservableGroup, INotifyPropertyChanged, INotifyCollectionChanged, IEnumerable, IReadOnlyList<TElement>, IEnumerable<TElement>, IReadOnlyCollection<TElement>, IGrouping<TKey, TElement> where TKey : notnull
{
	public TKey Key { get; }

	object IReadOnlyObservableGroup.Key => Key;

	object? IReadOnlyObservableGroup.this[int index] => base[index];

	public ReadOnlyObservableGroup(TKey key, ObservableCollection<TElement> collection)
		: base(collection)
	{
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		Key = key;
	}

	public ReadOnlyObservableGroup(ObservableGroup<TKey, TElement> group)
		: base((ObservableCollection<TElement>)group)
	{
		Key = group.Key;
	}
}
