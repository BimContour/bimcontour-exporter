using System;
using System.Threading.Tasks;

namespace CSharpFunctionalExtensions;

internal static class AsyncMaybeExtensions
{
	public static async Task<Result<T>> ToResult<T>(this Task<Maybe<T>> maybeTask, string errorMessage)
	{
		return (await maybeTask.DefaultAwait()).ToResult(errorMessage);
	}

	public static async Task<Result<T, E>> ToResult<T, E>(this Task<Maybe<T>> maybeTask, E error)
	{
		return (await maybeTask.DefaultAwait()).ToResult(error);
	}

	public static async Task<Maybe<T>> Where<T>(this Task<Maybe<T>> maybeTask, Func<T, bool> predicate)
	{
		return (await maybeTask.DefaultAwait()).Where(predicate);
	}

	public static async Task<Maybe<T>> Where<T>(this Maybe<T> maybe, Func<T, Task<bool>> predicate)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<T>.None;
		}
		if (await predicate(maybe.Value).DefaultAwait())
		{
			return maybe;
		}
		return Maybe<T>.None;
	}

	public static async Task<Maybe<T>> Where<T>(this Task<Maybe<T>> maybeTask, Func<T, Task<bool>> predicate)
	{
		return await (await maybeTask.DefaultAwait()).Where(predicate).DefaultAwait();
	}

	public static async Task<Maybe<K>> Map<T, K>(this Task<Maybe<T>> maybeTask, Func<T, K> selector)
	{
		return (await maybeTask.DefaultAwait()).Map(selector);
	}

	public static async Task<Maybe<K>> Map<T, K>(this Maybe<T> maybe, Func<T, Task<K>> selector)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<K>.None;
		}
		return await selector(maybe.Value).DefaultAwait();
	}

	public static async Task<Maybe<K>> Map<T, K>(this Task<Maybe<T>> maybeTask, Func<T, Task<K>> selector)
	{
		return await (await maybeTask.DefaultAwait()).Map(selector).DefaultAwait();
	}

	public static async Task<Maybe<K>> Bind<T, K>(this Task<Maybe<T>> maybeTask, Func<T, Maybe<K>> selector)
	{
		return (await maybeTask.DefaultAwait()).Bind(selector);
	}

	public static Task<Maybe<K>> Bind<T, K>(this Maybe<T> maybe, Func<T, Task<Maybe<K>>> selector)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<K>.None.AsCompletedTask();
		}
		return selector(maybe.Value);
	}

	public static async Task<Maybe<K>> Bind<T, K>(this Task<Maybe<T>> maybeTask, Func<T, Task<Maybe<K>>> selector)
	{
		return await (await maybeTask.DefaultAwait()).Bind(selector).DefaultAwait();
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, T fallback)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return Maybe<T>.From(fallback);
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Task<T> fallback)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return Maybe<T>.From(await fallback.DefaultAwait());
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Func<T> fallbackOperation)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return Maybe<T>.From(fallbackOperation());
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Func<Task<T>> fallbackOperation)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return Maybe<T>.From(await fallbackOperation().DefaultAwait());
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Maybe<T> fallback)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return fallback;
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Func<Maybe<T>> fallbackOperation)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return fallbackOperation();
		}
		return maybe;
	}

	public static async Task<Maybe<T>> Or<T>(this Task<Maybe<T>> maybeTask, Func<Task<Maybe<T>>> fallbackOperation)
	{
		Maybe<T> maybe = await maybeTask.DefaultAwait();
		if (maybe.HasNoValue)
		{
			return await fallbackOperation().DefaultAwait();
		}
		return maybe;
	}
}
