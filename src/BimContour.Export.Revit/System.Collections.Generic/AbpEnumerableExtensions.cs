using System.Linq;

namespace System.Collections.Generic;

internal static class AbpEnumerableExtensions
{
	public static string JoinAsString(this IEnumerable<string> source, string separator)
	{
		return string.Join(separator, source);
	}

	public static string JoinAsString<T>(this IEnumerable<T> source, string separator)
	{
		return string.Join(separator, source);
	}

	public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition, Func<T, bool> predicate)
	{
		if (!condition)
		{
			return source;
		}
		return source.Where(predicate);
	}

	public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition, Func<T, int, bool> predicate)
	{
		if (!condition)
		{
			return source;
		}
		return source.Where(predicate);
	}
}
