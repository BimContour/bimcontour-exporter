using System.Collections.Generic;
using System.Linq;

namespace Nito.Disposables.Internals;

internal static class EnumerableExtensions
{
	public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source) where T : class
	{
		return source.Where((T x) => x != null);
	}
}
