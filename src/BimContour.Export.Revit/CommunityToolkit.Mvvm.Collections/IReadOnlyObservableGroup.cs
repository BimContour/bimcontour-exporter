using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace CommunityToolkit.Mvvm.Collections;

internal interface IReadOnlyObservableGroup : INotifyPropertyChanged, INotifyCollectionChanged, IEnumerable
{
	object Key { get; }

	int Count { get; }

	object? this[int index] { get; }
}
internal interface IReadOnlyObservableGroup<out TKey, out TElement> : IReadOnlyObservableGroup<TKey>, IReadOnlyObservableGroup, INotifyPropertyChanged, INotifyCollectionChanged, IEnumerable, IReadOnlyList<TElement>, IEnumerable<TElement>, IReadOnlyCollection<TElement>, IGrouping<TKey, TElement> where TKey : notnull
{
	new TElement this[int index] { get; }
}
internal interface IReadOnlyObservableGroup<out TKey> : IReadOnlyObservableGroup, INotifyPropertyChanged, INotifyCollectionChanged, IEnumerable where TKey : notnull
{
	new TKey Key { get; }
}
