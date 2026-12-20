using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Collections;

internal static class ObservableGroupedCollectionExtensions
{
	public static ObservableGroup<TKey, TElement> FirstGroupByKey<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		ObservableGroup<TKey, TElement>? observableGroup = source.FirstGroupByKeyOrDefault(key);
		if (observableGroup == null)
		{
			ThrowArgumentExceptionForKeyNotFound();
		}
		return observableGroup;
		[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
		static void ThrowArgumentExceptionForKeyNotFound()
		{
			throw new InvalidOperationException("The requested key was not present in the collection.");
		}
	}

	public static ObservableGroup<TKey, TElement>? FirstGroupByKeyOrDefault<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (EqualityComparer<TKey>.Default.Equals(item.Key, key))
				{
					return item;
				}
			}
			return null;
		}
		return FirstGroupByKeyOrDefaultFallback(source, key);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement>? FirstGroupByKeyOrDefaultFallback(ObservableGroupedCollection<TKey, TElement> source2, TKey y)
		{
			return source2.FirstOrDefault((ObservableGroup<TKey, TElement> group) => EqualityComparer<TKey>.Default.Equals(group.Key, y));
		}
	}

	public static ObservableGroup<TKey, TElement> AddGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key);
		source.Add(observableGroup);
		return observableGroup;
	}

	public static ObservableGroup<TKey, TElement> AddGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, IGrouping<TKey, TElement> grouping) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		System.ExceptionPolyfills.ThrowIfNull(grouping, "grouping");
		ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(grouping);
		source.Add(observableGroup);
		return observableGroup;
	}

	public static ObservableGroup<TKey, TElement> AddGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, IEnumerable<TElement> collection) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		System.ExceptionPolyfills.ThrowIfNull(collection, "collection");
		ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key, collection);
		source.Add(observableGroup);
		return observableGroup;
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (Comparer<TKey>.Default.Compare(key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, key);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, TKey val)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (Comparer<TKey>.Default.Compare(val, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(val);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, IGrouping<TKey, TElement> grouping) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		System.ExceptionPolyfills.ThrowIfNull(grouping, "grouping");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (Comparer<TKey>.Default.Compare(grouping.Key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(grouping);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, grouping);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, IGrouping<TKey, TElement> grouping2)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (Comparer<TKey>.Default.Compare(grouping2.Key, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(grouping2);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, IEnumerable<TElement> collection) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		System.ExceptionPolyfills.ThrowIfNull(collection, "collection");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (Comparer<TKey>.Default.Compare(key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key, collection);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, key, collection);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, TKey val, IEnumerable<TElement> collection2)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (Comparer<TKey>.Default.Compare(val, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(val, collection2);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, IComparer<TKey> comparer) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (comparer.Compare(key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, key, comparer);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, TKey val, IComparer<TKey> comparer2)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (comparer2.Compare(val, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(val);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, IGrouping<TKey, TElement> grouping, IComparer<TKey> comparer) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		System.ExceptionPolyfills.ThrowIfNull(grouping, "grouping");
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (comparer.Compare(grouping.Key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(grouping);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, grouping, comparer);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, IGrouping<TKey, TElement> grouping2, IComparer<TKey> comparer2)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (comparer2.Compare(grouping2.Key, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(grouping2);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> InsertGroup<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, IComparer<TKey> comparer, IEnumerable<TElement> collection) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		System.ExceptionPolyfills.ThrowIfNull(collection, "collection");
		if (source.TryGetList(out List<ObservableGroup<TKey, TElement>> list))
		{
			int num = 0;
			foreach (ObservableGroup<TKey, TElement> item in list)
			{
				if (comparer.Compare(key, item.Key) < 0)
				{
					break;
				}
				num++;
			}
			ObservableGroup<TKey, TElement> observableGroup = new ObservableGroup<TKey, TElement>(key, collection);
			source.Insert(num, observableGroup);
			return observableGroup;
		}
		return InsertGroupFallback(source, key, comparer, collection);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static ObservableGroup<TKey, TElement> InsertGroupFallback(ObservableGroupedCollection<TKey, TElement> observableGroupedCollection, TKey val, IComparer<TKey> comparer2, IEnumerable<TElement> collection2)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TElement> item2 in observableGroupedCollection)
			{
				if (comparer2.Compare(val, item2.Key) < 0)
				{
					break;
				}
				num2++;
			}
			ObservableGroup<TKey, TElement> observableGroup2 = new ObservableGroup<TKey, TElement>(val, collection2);
			observableGroupedCollection.Insert(num2, observableGroup2);
			return observableGroup2;
		}
	}

	public static ObservableGroup<TKey, TElement> AddItem<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, TElement item) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		ObservableGroup<TKey, TElement> observableGroup = source.FirstGroupByKeyOrDefault(key);
		if (observableGroup == null)
		{
			observableGroup = new ObservableGroup<TKey, TElement>(key) { item };
			source.Add(observableGroup);
		}
		else
		{
			observableGroup.Add(item);
		}
		return observableGroup;
	}

	public static ObservableGroup<TKey, TElement> InsertItem<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, TElement item) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		ObservableGroup<TKey, TElement> observableGroup = source.FirstGroupByKeyOrDefault(key);
		List<TElement> list;
		if (observableGroup == null)
		{
			observableGroup = source.InsertGroup(key, new TElement[1] { item });
		}
		else if (observableGroup.TryGetList(out list))
		{
			int num = 0;
			foreach (TElement item2 in list)
			{
				if (Comparer<TElement>.Default.Compare(item, item2) < 0)
				{
					break;
				}
				num++;
			}
			observableGroup.Insert(num, item);
		}
		else
		{
			InsertItemFallback(observableGroup, item);
		}
		return observableGroup;
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void InsertItemFallback(ObservableCollection<TElement> observableCollection, TElement val)
		{
			int num2 = 0;
			foreach (TElement item3 in observableCollection)
			{
				if (Comparer<TElement>.Default.Compare(val, item3) < 0)
				{
					break;
				}
				num2++;
			}
			observableCollection.Insert(num2, val);
		}
	}

	public static ObservableGroup<TKey, TElement> InsertItem<TKey, TElement>(this ObservableGroupedCollection<TKey, TElement> source, TKey key, IComparer<TKey> keyComparer, TElement item, IComparer<TElement> itemComparer) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		System.ExceptionPolyfills.ThrowIfNull(keyComparer, "keyComparer");
		System.ExceptionPolyfills.ThrowIfNull(itemComparer, "itemComparer");
		ObservableGroup<TKey, TElement> observableGroup = source.FirstGroupByKeyOrDefault(key);
		List<TElement> list;
		if (observableGroup == null)
		{
			observableGroup = source.InsertGroup(key, keyComparer, new TElement[1] { item });
		}
		else if (observableGroup.TryGetList(out list))
		{
			int num = 0;
			foreach (TElement item2 in list)
			{
				if (itemComparer.Compare(item, item2) < 0)
				{
					break;
				}
				num++;
			}
			observableGroup.Insert(num, item);
		}
		else
		{
			InsertItemFallback(observableGroup, item, itemComparer);
		}
		return observableGroup;
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void InsertItemFallback(ObservableCollection<TElement> observableCollection, TElement val, IComparer<TElement> comparer)
		{
			int num2 = 0;
			foreach (TElement item3 in observableCollection)
			{
				if (comparer.Compare(val, item3) < 0)
				{
					break;
				}
				num2++;
			}
			observableCollection.Insert(num2, val);
		}
	}

	public static void RemoveGroup<TKey, TValue>(this ObservableGroupedCollection<TKey, TValue> source, TKey key) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		if (source.TryGetList(out List<ObservableGroup<TKey, TValue>> list))
		{
			int num = 0;
			{
				foreach (ObservableGroup<TKey, TValue> item in list)
				{
					if (EqualityComparer<TKey>.Default.Equals(item.Key, key))
					{
						source.RemoveAt(num);
						break;
					}
					num++;
				}
				return;
			}
		}
		RemoveGroupFallback(source, key);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void RemoveGroupFallback(ObservableGroupedCollection<TKey, TValue> observableGroupedCollection, TKey y)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TValue> item2 in observableGroupedCollection)
			{
				if (EqualityComparer<TKey>.Default.Equals(item2.Key, y))
				{
					observableGroupedCollection.RemoveAt(num2);
					break;
				}
				num2++;
			}
		}
	}

	public static void RemoveItem<TKey, TValue>(this ObservableGroupedCollection<TKey, TValue> source, TKey key, TValue item, bool removeGroupIfEmpty = true) where TKey : notnull
	{
		System.ExceptionPolyfills.ThrowIfNull(source, "source");
		ArgumentNullException.For<TKey>.ThrowIfNull(key, "key");
		if (source.TryGetList(out List<ObservableGroup<TKey, TValue>> list))
		{
			int num = 0;
			{
				foreach (ObservableGroup<TKey, TValue> item2 in list)
				{
					if (EqualityComparer<TKey>.Default.Equals(item2.Key, key))
					{
						if ((item2.Remove(item) & removeGroupIfEmpty) && item2.Count == 0)
						{
							source.RemoveAt(num);
						}
						break;
					}
					num++;
				}
				return;
			}
		}
		RemoveItemFallback(source, key, item, removeGroupIfEmpty);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void RemoveItemFallback(ObservableGroupedCollection<TKey, TValue> observableGroupedCollection, TKey y, TValue item2, bool flag)
		{
			int num2 = 0;
			foreach (ObservableGroup<TKey, TValue> item3 in observableGroupedCollection)
			{
				if (EqualityComparer<TKey>.Default.Equals(item3.Key, y))
				{
					if ((item3.Remove(item2) & flag) && item3.Count == 0)
					{
						observableGroupedCollection.RemoveAt(num2);
					}
					break;
				}
				num2++;
			}
		}
	}
}
