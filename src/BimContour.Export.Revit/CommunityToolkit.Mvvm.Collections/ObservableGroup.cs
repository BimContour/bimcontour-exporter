using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.Collections.Internals;

namespace CommunityToolkit.Mvvm.Collections;

[DebuggerDisplay("Key = {Key}, Count = {Count}")]
internal sealed class ObservableGroup<TKey, TElement> : ObservableCollection<TElement>, IReadOnlyObservableGroup<TKey, TElement>, IReadOnlyObservableGroup<TKey>, IReadOnlyObservableGroup, INotifyPropertyChanged, INotifyCollectionChanged, IEnumerable, IReadOnlyList<TElement>, IEnumerable<TElement>, IReadOnlyCollection<TElement>, IGrouping<TKey, TElement> where TKey : notnull
{
	private TKey key;

	public TKey Key
	{
		get
		{
			return key;
		}
		set
		{
			ArgumentNullException.For<TKey>.ThrowIfNull(value, "value");
			if (!EqualityComparer<TKey>.Default.Equals(key, value))
			{
				key = value;
				OnPropertyChanged(ObservableGroupHelper.KeyChangedEventArgs);
			}
		}
	}

	object IReadOnlyObservableGroup.Key => Key;

	object? IReadOnlyObservableGroup.this[int index] => base[index];

	public ObservableGroup(TKey key)
	{
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		this.key = key;
	}

	public ObservableGroup(IGrouping<TKey, TElement> grouping)
		: base((IEnumerable<TElement>)grouping)
	{
		key = grouping.Key;
	}

	public ObservableGroup(TKey key, IEnumerable<TElement> collection)
		: base(collection)
	{
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		this.key = key;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool TryGetList([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhen(true)] out List<TElement>? list)
	{
		list = Items as List<TElement>;
		return list != null;
	}
}
