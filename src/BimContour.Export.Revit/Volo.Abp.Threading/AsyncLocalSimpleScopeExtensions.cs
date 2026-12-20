using System;
using System.Threading;

namespace Volo.Abp.Threading;

internal static class AsyncLocalSimpleScopeExtensions
{
	public static IDisposable SetScoped<T>(this AsyncLocal<T?> asyncLocal, T value)
	{
		T value2 = asyncLocal.Value;
		asyncLocal.Value = value;
		return new DisposeAction<(AsyncLocal<T>, T)>(((AsyncLocal<T?>, T?) state) =>
		{
			(AsyncLocal<T?>, T?) tuple = state;
			AsyncLocal<T> item = tuple.Item1;
			T item2 = tuple.Item2;
			item.Value = item2;
		}, (asyncLocal, value2));
	}
}
