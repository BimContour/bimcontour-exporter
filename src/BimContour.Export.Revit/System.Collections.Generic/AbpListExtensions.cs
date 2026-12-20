using System.Linq;
using Volo.Abp;

namespace System.Collections.Generic;

internal static class AbpListExtensions
{
	public static void InsertRange<T>(this IList<T> source, int index, IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			source.Insert(index++, item);
		}
	}

	public static int FindIndex<T>(this IList<T> source, Predicate<T> selector)
	{
		for (int i = 0; i < source.Count; i++)
		{
			if (selector(source[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static void AddFirst<T>(this IList<T> source, T item)
	{
		source.Insert(0, item);
	}

	public static void AddLast<T>(this IList<T> source, T item)
	{
		source.Insert(source.Count, item);
	}

	public static void InsertAfter<T>(this IList<T> source, T existingItem, T item)
	{
		int num = source.IndexOf(existingItem);
		if (num < 0)
		{
			source.AddFirst(item);
		}
		else
		{
			source.Insert(num + 1, item);
		}
	}

	public static void InsertAfter<T>(this IList<T> source, Predicate<T> selector, T item)
	{
		int num = source.FindIndex(selector);
		if (num < 0)
		{
			source.AddFirst(item);
		}
		else
		{
			source.Insert(num + 1, item);
		}
	}

	public static void InsertBefore<T>(this IList<T> source, T existingItem, T item)
	{
		int num = source.IndexOf(existingItem);
		if (num < 0)
		{
			source.AddLast(item);
		}
		else
		{
			source.Insert(num, item);
		}
	}

	public static void InsertBefore<T>(this IList<T> source, Predicate<T> selector, T item)
	{
		int num = source.FindIndex(selector);
		if (num < 0)
		{
			source.AddLast(item);
		}
		else
		{
			source.Insert(num, item);
		}
	}

	public static void ReplaceWhile<T>(this IList<T> source, Predicate<T> selector, T item)
	{
		for (int i = 0; i < source.Count; i++)
		{
			if (selector(source[i]))
			{
				source[i] = item;
			}
		}
	}

	public static void ReplaceWhile<T>(this IList<T> source, Predicate<T> selector, Func<T, T> itemFactory)
	{
		for (int i = 0; i < source.Count; i++)
		{
			T val = source[i];
			if (selector(val))
			{
				source[i] = itemFactory(val);
			}
		}
	}

	public static void ReplaceOne<T>(this IList<T> source, Predicate<T> selector, T item)
	{
		for (int i = 0; i < source.Count; i++)
		{
			if (selector(source[i]))
			{
				source[i] = item;
				break;
			}
		}
	}

	public static void ReplaceOne<T>(this IList<T> source, Predicate<T> selector, Func<T, T> itemFactory)
	{
		for (int i = 0; i < source.Count; i++)
		{
			T val = source[i];
			if (selector(val))
			{
				source[i] = itemFactory(val);
				break;
			}
		}
	}

	public static void ReplaceOne<T>(this IList<T> source, T item, T replaceWith)
	{
		for (int i = 0; i < source.Count; i++)
		{
			if (Comparer<T>.Default.Compare(source[i], item) == 0)
			{
				source[i] = replaceWith;
				break;
			}
		}
	}

	public static void MoveItem<T>(this List<T> source, Predicate<T> selector, int targetIndex)
	{
		if (!targetIndex.IsBetween(0, source.Count - 1))
		{
			throw new IndexOutOfRangeException("targetIndex should be between 0 and " + (source.Count - 1));
		}
		int num = source.FindIndex(0, selector);
		if (num != targetIndex)
		{
			T item = source[num];
			source.RemoveAt(num);
			source.Insert(targetIndex, item);
		}
	}

	public static T GetOrAdd<T>(this IList<T> source, Func<T, bool> selector, Func<T> factory)
	{
		Check.NotNull(source, "source");
		T val = source.FirstOrDefault(selector);
		if (val == null)
		{
			val = factory();
			source.Add(val);
		}
		return val;
	}

	public static List<T> SortByDependencies<T>(this IEnumerable<T> source, Func<T, IEnumerable<T>> getDependencies, IEqualityComparer<T>? comparer = null) where T : notnull
	{
		List<T> list = new List<T>();
		Dictionary<T, bool> visited = new Dictionary<T, bool>(comparer);
		foreach (T item in source)
		{
			SortByDependenciesVisit(item, getDependencies, list, visited);
		}
		return list;
	}

	private static void SortByDependenciesVisit<T>(T item, Func<T, IEnumerable<T>> getDependencies, List<T> sorted, Dictionary<T, bool> visited) where T : notnull
	{
		if (visited.TryGetValue(item, out var value))
		{
			if (value)
			{
				T val = item;
				throw new ArgumentException("Cyclic dependency found! Item: " + val);
			}
			return;
		}
		visited[item] = true;
		IEnumerable<T> enumerable = getDependencies(item);
		if (enumerable != null)
		{
			foreach (T item2 in enumerable)
			{
				SortByDependenciesVisit(item2, getDependencies, sorted, visited);
			}
		}
		visited[item] = false;
		sorted.Add(item);
	}
}
