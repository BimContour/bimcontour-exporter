using System.Collections;
using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Linq.Dynamic.Core;

internal static class DynamicEnumerableAsyncExtensions
{
	private static readonly MethodInfo ToListAsyncGenericMethod;

	static DynamicEnumerableAsyncExtensions()
	{
		ToListAsyncGenericMethod = typeof(DynamicEnumerableAsyncExtensions).GetTypeInfo().GetDeclaredMethods("ToListAsync").First((MethodInfo x) => x.IsGenericMethod);
	}

	public static async Task<dynamic[]> ToDynamicArrayAsync(this IEnumerable source, Type type, CancellationToken cancellationToken = default(CancellationToken))
	{
		return (await (ConfiguredTaskAwaitable<List<object>>)Check.NotNull(source, "source").ToDynamicListAsync(Check.NotNull(type, "type"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ToArray();
	}

	public static async Task<dynamic[]> ToDynamicArrayAsync(this IEnumerable source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return (await ToListAsync<object>(Check.NotNull(source, "source"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ToArray();
	}

	public static async Task<T[]> ToDynamicArrayAsync<T>(this IEnumerable source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return (await ToListAsync<T>(Check.NotNull(source, "source"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ToArray();
	}

	public static async Task<List<dynamic>> ToDynamicListAsync(this IEnumerable source, Type type, CancellationToken cancellationToken = default(CancellationToken))
	{
		Check.NotNull(source, "source");
		Check.NotNull(type, "type");
		Task task = (Task)ToListAsyncGenericMethod.MakeGenericMethod(type).Invoke(source, new object[2] { source, cancellationToken });
		await task.ConfigureAwait(continueOnCapturedContext: false);
		return ((IList)task.GetType().GetProperty("Result").GetValue(task)).Cast<object>().ToList();
	}

	public static Task<List<dynamic>> ToDynamicListAsync(this IEnumerable source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ToListAsync<object>(Check.NotNull(source, "source"), cancellationToken);
	}

	public static Task<List<T>> ToDynamicListAsync<T>(this IEnumerable source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ToListAsync<T>(Check.NotNull(source, "source"), cancellationToken);
	}

	private static async Task<List<T>> ToListAsync<T>(IEnumerable source, CancellationToken cancellationToken)
	{
		if (source is IEnumerable<T> source2)
		{
			return source2.ToList();
		}
		return source.Cast<T>().ToList();
	}
}
