using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Collections;

internal sealed class ReadOnlyObservableGroupedCollection<TKey, TElement> : ReadOnlyObservableCollection<ReadOnlyObservableGroup<TKey, TElement>>, ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable where TKey : notnull
{
	IEnumerable<TElement> ILookup<TKey, TElement>.this[TKey key]
	{
		get
		{
			IEnumerable<TElement> enumerable = null;
			if (key != null)
			{
				enumerable = FirstGroupByKeyOrDefault(key);
			}
			return enumerable ?? Enumerable.Empty<TElement>();
		}
	}

	public ReadOnlyObservableGroupedCollection(ObservableCollection<ObservableGroup<TKey, TElement>> collection)
		: base(new ObservableCollection<ReadOnlyObservableGroup<TKey, TElement>>(collection?.Select((ObservableGroup<TKey, TElement> g) => new ReadOnlyObservableGroup<TKey, TElement>(g))))
	{
		collection.CollectionChanged += OnSourceCollectionChanged;
	}

	public ReadOnlyObservableGroupedCollection(ObservableCollection<ReadOnlyObservableGroup<TKey, TElement>> collection)
		: base(collection)
	{
	}

	bool ILookup<TKey, TElement>.Contains(TKey key)
	{
		if (key != null)
		{
			return FirstGroupByKeyOrDefault(key) != null;
		}
		return false;
	}

	IEnumerator<IGrouping<TKey, TElement>> IEnumerable<IGrouping<TKey, TElement>>.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		ObservableCollection<ReadOnlyObservableGroup<TKey, TElement>> observableCollection = (ObservableCollection<ReadOnlyObservableGroup<TKey, TElement>>)Items;
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (e.NewItems.Count == 1)
			{
				ObservableGroup<TKey, TElement> observableGroup = (ObservableGroup<TKey, TElement>)e.NewItems[0];
				observableCollection.Insert(e.NewStartingIndex, new ReadOnlyObservableGroup<TKey, TElement>(observableGroup));
			}
			else if (e.NewItems.Count > 1)
			{
				ThrowNotSupportedExceptionForRangeOperation();
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			if (e.OldItems.Count == 1)
			{
				observableCollection.RemoveAt(e.OldStartingIndex);
			}
			else if (e.OldItems.Count > 1)
			{
				ThrowNotSupportedExceptionForRangeOperation();
			}
			break;
		case NotifyCollectionChangedAction.Replace:
			if (e.OldItems.Count == 1 && e.NewItems.Count == 1)
			{
				ObservableGroup<TKey, TElement> observableGroup2 = (ObservableGroup<TKey, TElement>)e.NewItems[0];
				observableCollection[e.OldStartingIndex] = new ReadOnlyObservableGroup<TKey, TElement>(observableGroup2);
			}
			else if (e.OldItems.Count > 1 || e.NewItems.Count > 1)
			{
				ThrowNotSupportedExceptionForRangeOperation();
			}
			break;
		case NotifyCollectionChangedAction.Move:
			if (e.OldItems.Count == 1 && e.NewItems.Count == 1)
			{
				observableCollection.Move(e.OldStartingIndex, e.NewStartingIndex);
			}
			else if (e.OldItems.Count > 1 || e.NewItems.Count > 1)
			{
				ThrowNotSupportedExceptionForRangeOperation();
			}
			break;
		case NotifyCollectionChangedAction.Reset:
			observableCollection.Clear();
			break;
		}
		[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
		static void ThrowNotSupportedExceptionForRangeOperation()
		{
			throw new NotSupportedException("ReadOnlyObservableGroupedCollection<TKey, TValue> doesn't support operations on multiple items at once.\nIf this exception was thrown, it likely means support for batched item updates has been added to the underlying ObservableCollection<T> type, and this implementation doesn't support that feature yet.\nPlease consider opening an issue in https://aka.ms/toolkit/dotnet to report this.");
		}
	}

	private IEnumerable<TElement>? FirstGroupByKeyOrDefault(TKey key)
	{
		if (Items is List<ReadOnlyObservableGroup<TKey, TElement>> list)
		{
			foreach (ReadOnlyObservableGroup<TKey, TElement> item in list)
			{
				if (EqualityComparer<TKey>.Default.Equals(item.Key, key))
				{
					return item;
				}
			}
			return null;
		}
		return FirstGroupByKeyOrDefaultFallback(this, key);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static IEnumerable<TElement>? FirstGroupByKeyOrDefaultFallback(ReadOnlyObservableGroupedCollection<TKey, TElement> source, TKey y)
		{
			return source.FirstOrDefault((ReadOnlyObservableGroup<TKey, TElement> group) => EqualityComparer<TKey>.Default.Equals(group.Key, y));
		}
	}
}
