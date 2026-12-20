using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpFunctionalExtensions;

internal static class MaybeExtensions
{
	public static Result<T> ToResult<T>(this Maybe<T> maybe, string errorMessage)
	{
		if (maybe.HasNoValue)
		{
			return Result.Failure<T>(errorMessage);
		}
		return Result.Success(maybe.Value);
	}

	public static Result<T, E> ToResult<T, E>(this Maybe<T> maybe, E error)
	{
		if (maybe.HasNoValue)
		{
			return Result.Failure<T, E>(error);
		}
		return Result.Success<T, E>(maybe.Value);
	}

	public static T Unwrap<T>(this Maybe<T> maybe, T defaultValue = default(T))
	{
		return maybe.Unwrap((T x) => x, defaultValue);
	}

	public static K Unwrap<T, K>(this Maybe<T> maybe, Func<T, K> selector, K defaultValue = default(K))
	{
		if (maybe.HasValue)
		{
			return selector(maybe.Value);
		}
		return defaultValue;
	}

	public static List<T> ToList<T>(this Maybe<T> maybe)
	{
		return maybe.Unwrap((T value) => new List<T> { value }, new List<T>());
	}

	public static Maybe<T> Where<T>(this Maybe<T> maybe, Func<T, bool> predicate)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<T>.None;
		}
		if (predicate(maybe.Value))
		{
			return maybe;
		}
		return Maybe<T>.None;
	}

	public static Maybe<K> Select<T, K>(this Maybe<T> maybe, Func<T, K> selector)
	{
		return maybe.Map(selector);
	}

	[Obsolete("Use Bind instead of this method")]
	public static Maybe<K> Select<T, K>(this Maybe<T> maybe, Func<T, Maybe<K>> selector)
	{
		return maybe.Bind(selector);
	}

	public static Maybe<K> SelectMany<T, K>(this Maybe<T> maybe, Func<T, Maybe<K>> selector)
	{
		return maybe.Bind(selector);
	}

	public static Maybe<V> SelectMany<T, U, V>(this Maybe<T> maybe, Func<T, Maybe<U>> selector, Func<T, U, V> project)
	{
		return maybe.Unwrap((T x) => selector(x).Unwrap((U u) => project(x, u), Maybe<V>.None), Maybe<V>.None);
	}

	public static Maybe<K> Map<T, K>(this Maybe<T> maybe, Func<T, K> selector)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<K>.None;
		}
		return selector(maybe.Value);
	}

	public static Maybe<K> Bind<T, K>(this Maybe<T> maybe, Func<T, Maybe<K>> selector)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<K>.None;
		}
		return selector(maybe.Value);
	}

	public static void Execute<T>(this Maybe<T> maybe, Action<T> action)
	{
		if (!maybe.HasNoValue)
		{
			action(maybe.Value);
		}
	}

	public static Maybe<T> Or<T>(this Maybe<T> maybe, Func<T> fallbackOperation)
	{
		if (maybe.HasNoValue)
		{
			return Maybe<T>.From(fallbackOperation());
		}
		return maybe;
	}

	public static Maybe<T> Or<T>(this Maybe<T> maybe, Maybe<T> fallback)
	{
		if (maybe.HasNoValue)
		{
			return fallback;
		}
		return maybe;
	}

	public static Maybe<T> Or<T>(this Maybe<T> maybe, Func<Maybe<T>> fallbackOperation)
	{
		if (maybe.HasNoValue)
		{
			return fallbackOperation();
		}
		return maybe;
	}

	public static TE Match<TE, T>(this Maybe<T> maybe, Func<T, TE> Some, Func<TE> None)
	{
		return maybe.HasValue ? Some(maybe.Value) : None();
	}

	public static void Match<T>(this Maybe<T> maybe, Action<T> Some, Action None)
	{
		if (maybe.HasValue)
		{
			Some(maybe.Value);
		}
		else
		{
			None();
		}
	}

	public static TE Match<TE, TKey, TValue>(this Maybe<KeyValuePair<TKey, TValue>> maybe, Func<TKey, TValue, TE> Some, Func<TE> None)
	{
		return maybe.HasValue ? Some(maybe.Value.Key, maybe.Value.Value) : None();
	}

	public static void Match<TKey, TValue>(this Maybe<KeyValuePair<TKey, TValue>> maybe, Action<TKey, TValue> Some, Action None)
	{
		if (maybe.HasValue)
		{
			Some(maybe.Value.Key, maybe.Value.Value);
		}
		else
		{
			None();
		}
	}

	public static IEnumerable<U> Choose<T, U>(this IEnumerable<Maybe<T>> source, Func<T, U> selector)
	{
		foreach (Maybe<T> item in source)
		{
			if (item.HasValue)
			{
				yield return selector(item.Value);
			}
		}
	}

	public static Maybe<T> TryFirst<T>(this IEnumerable<T> source)
	{
		if (source.Any())
		{
			return Maybe<T>.From(source.First());
		}
		return Maybe<T>.None;
	}

	public static Maybe<T> TryFirst<T>(this IEnumerable<T> source, Func<T, bool> predicate)
	{
		List<T> list = source.Where(predicate).Take(1).ToList();
		if (list.Any())
		{
			return Maybe<T>.From(list[0]);
		}
		return Maybe<T>.None;
	}

	public static Maybe<T> TryLast<T>(this IEnumerable<T> source)
	{
		if (source.Any())
		{
			return Maybe<T>.From(source.Last());
		}
		return Maybe<T>.None;
	}

	public static Maybe<T> TryLast<T>(this IEnumerable<T> source, Func<T, bool> predicate)
	{
		T val = source.LastOrDefault(predicate);
		if (val != null)
		{
			return Maybe<T>.From(val);
		}
		return Maybe<T>.None;
	}

	public static Maybe<V> TryFind<K, V>(this IReadOnlyDictionary<K, V> dict, K key)
	{
		if (dict.ContainsKey(key))
		{
			return dict[key];
		}
		return Maybe<V>.None;
	}
}
