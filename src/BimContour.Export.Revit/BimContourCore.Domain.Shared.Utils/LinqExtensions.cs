using System;
using System.Collections.Generic;
using System.Linq;

namespace BimContourCore.Domain.Shared.Utils;

internal static class LinqExtensions
{
	public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
	{
		if (source == null)
		{
			return true;
		}
		if (source is ICollection<T> collection)
		{
			return collection.Count == 0;
		}
		if (source is IReadOnlyCollection<T> readOnlyCollection)
		{
			return readOnlyCollection.Count == 0;
		}
		return !source.Any();
	}

	public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> items, Func<T, TKey> property)
	{
		GeneralPropertyComparer<T, TKey> comparer = new GeneralPropertyComparer<T, TKey>(property);
		return items.Distinct(comparer);
	}
}
