using System;
using System.Threading.Tasks;

namespace CSharpFunctionalExtensions;

internal static class AsyncResultExtensionsRightOperand
{
	public static Task<Result<K, E>> Bind<T, K, E>(this Result<T, E> result, Func<T, Task<Result<K, E>>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K, E>(result.Error).AsCompletedTask();
		}
		return func(result.Value);
	}

	public static Task<Result<K>> Bind<T, K>(this Result<T> result, Func<T, Task<Result<K>>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error).AsCompletedTask();
		}
		return func(result.Value);
	}

	public static Task<Result<K>> Bind<K>(this Result result, Func<Task<Result<K>>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error).AsCompletedTask();
		}
		return func();
	}

	public static Task<Result> Bind<T>(this Result<T> result, Func<T, Task<Result>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure(result.Error).AsCompletedTask();
		}
		return func(result.Value);
	}

	public static Task<Result> Bind(this Result result, Func<Task<Result>> func)
	{
		if (result.IsFailure)
		{
			return result.AsCompletedTask();
		}
		return func();
	}

	public static async Task<Result<T>> Check<T>(this Result<T> result, Func<T, Task<Result>> func)
	{
		return await result.Bind(func).Map(() => result.Value).DefaultAwait();
	}

	public static async Task<Result<T>> Check<T, K>(this Result<T> result, Func<T, Task<Result<K>>> func)
	{
		return await result.Bind(func).Map((K _) => result.Value).DefaultAwait();
	}

	public static async Task<Result<T, E>> Check<T, K, E>(this Result<T, E> result, Func<T, Task<Result<K, E>>> func)
	{
		return await result.Bind(func).Map((K _) => result.Value).DefaultAwait();
	}

	public static Task<Result<T>> CheckIf<T>(this Result<T> result, bool condition, Func<T, Task<Result>> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> CheckIf<T, K>(this Result<T> result, bool condition, Func<T, Task<Result<K>>> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> CheckIf<T, K, E>(this Result<T, E> result, bool condition, Func<T, Task<Result<K, E>>> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> CheckIf<T>(this Result<T> result, Func<T, bool> predicate, Func<T, Task<Result>> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> CheckIf<T, K>(this Result<T> result, Func<T, bool> predicate, Func<T, Task<Result<K>>> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> CheckIf<T, K, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, Task<Result<K, E>>> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return Task.FromResult(result);
	}

	public static async Task<Result<T>> Ensure<T>(this Result<T> result, Func<T, Task<bool>> predicate, string errorMessage)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T>(errorMessage);
		}
		return result;
	}

	public static async Task<Result<T, E>> Ensure<T, E>(this Result<T, E> result, Func<T, Task<bool>> predicate, E error)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T, E>(error);
		}
		return result;
	}

	public static async Task<Result<T, E>> Ensure<T, E>(this Result<T, E> result, Func<T, Task<bool>> predicate, Func<T, E> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T, E>(errorPredicate(result.Value));
		}
		return result;
	}

	public static async Task<Result<T, E>> Ensure<T, E>(this Result<T, E> result, Func<T, Task<bool>> predicate, Func<T, Task<E>> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T, E>(await errorPredicate(result.Value));
		}
		return result;
	}

	public static async Task<Result<T>> Ensure<T>(this Result<T> result, Func<T, Task<bool>> predicate, Func<T, string> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T>(errorPredicate(result.Value));
		}
		return result;
	}

	public static async Task<Result<T>> Ensure<T>(this Result<T> result, Func<T, Task<bool>> predicate, Func<T, Task<string>> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate(result.Value).DefaultAwait()))
		{
			return Result.Failure<T>(await errorPredicate(result.Value));
		}
		return result;
	}

	public static async Task<Result> Ensure(this Result result, Func<Task<bool>> predicate, string errorMessage)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!(await predicate().DefaultAwait()))
		{
			return Result.Failure(errorMessage);
		}
		return result;
	}

	public static async Task<T> Finally<T>(this Result result, Func<Result, Task<T>> func)
	{
		return await func(result).DefaultAwait();
	}

	public static async Task<K> Finally<T, K>(this Result<T> result, Func<Result<T>, Task<K>> func)
	{
		return await func(result).DefaultAwait();
	}

	public static async Task<K> Finally<T, K, E>(this Result<T, E> result, Func<Result<T, E>, Task<K>> func)
	{
		return await func(result).DefaultAwait();
	}

	public static async Task<Result<K, E>> Map<T, K, E>(this Result<T, E> result, Func<T, Task<K>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K, E>(result.Error);
		}
		return Result.Success<K, E>(await func(result.Value).DefaultAwait());
	}

	public static async Task<Result<K>> Map<T, K>(this Result<T> result, Func<T, Task<K>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(await func(result.Value).DefaultAwait());
	}

	public static async Task<Result<K>> Map<T, K>(this Result<T> result, Func<T, Task<Result<K>>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return await func(result.Value).DefaultAwait();
	}

	public static async Task<Result<K>> Map<K>(this Result result, Func<Task<K>> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(await func().DefaultAwait());
	}

	public static async Task<Result<T>> OnFailure<T>(this Result<T> result, Func<Task> func)
	{
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailure<T, E>(this Result<T, E> result, Func<Task> func)
	{
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> OnFailure(this Result result, Func<Task> func)
	{
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailure<T>(this Result<T> result, Func<string, Task> func)
	{
		if (result.IsFailure)
		{
			await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailure<T, E>(this Result<T, E> result, Func<E, Task> func)
	{
		if (result.IsFailure)
		{
			await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Result<T> result, Func<Task<Result<T>>> func)
	{
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailureCompensate<T, E>(this Result<T, E> result, Func<Task<Result<T, E>>> func)
	{
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> OnFailureCompensate(this Result result, Func<Task<Result>> func)
	{
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Result<T> result, Func<string, Task<Result<T>>> func)
	{
		if (result.IsFailure)
		{
			return await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailureCompensate<T, E>(this Result<T, E> result, Func<E, Task<Result<T, E>>> func)
	{
		if (result.IsFailure)
		{
			return await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> Tap(this Result result, Func<Task> func)
	{
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> Tap<T>(this Result<T> result, Func<Task> func)
	{
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> Tap<T>(this Result<T> result, Func<T, Task> func)
	{
		if (result.IsSuccess)
		{
			await func(result.Value).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Result<T, E> result, Func<Task> func)
	{
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Result<T, E> result, Func<T, Task> func)
	{
		if (result.IsSuccess)
		{
			await func(result.Value).DefaultAwait();
		}
		return result;
	}

	public static Task<Result> TapIf(this Result result, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> TapIf<T>(this Result<T> result, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> TapIf<T>(this Result<T> result, bool condition, Func<T, Task> func)
	{
		if (condition)
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Result<T, E> result, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Result<T, E> result, bool condition, Func<T, Task> func)
	{
		if (condition)
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Func<Task> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T>> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Func<T, Task> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Result<T, E> result, Func<T, bool> predicate, Func<Task> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, Task> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(func);
		}
		return Task.FromResult(result);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<T> OnBoth<T>(this Result result, Func<Result, Task<T>> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K>(this Result<T> result, Func<Result<T>, Task<K>> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K, E>(this Result<T, E> result, Func<Result<T, E>, Task<K>> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Result<T, E> result, Func<T, Task<K>> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Result<T> result, Func<T, Task<K>> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Result result, Func<Task<K>> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Result<T, E> result, Func<T, Task<Result<K, E>>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Result<T> result, Func<T, Task<Result<K>>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Result result, Func<Task<Result<K>>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess<T>(this Result<T> result, Func<T, Task<Result>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess(this Result result, Func<Task<Result>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result<T, E>> OnSuccess<T, E>(this Result<T, E> result, Func<T, Task> action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result<T>> OnSuccess<T>(this Result<T> result, Func<T, Task> action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result> OnSuccess(this Result result, Func<Task> action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T>(this Result<T> result, Func<T, Task<Result>> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T, K>(this Result<T> result, Func<T, Task<Result<K>>> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T, E>> Tap<T, K, E>(this Result<T, E> result, Func<T, Task<Result<K, E>>> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Result<T> result, bool condition, Func<T, Task<Result>> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Result<T> result, bool condition, Func<T, Task<Result<K>>> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Result<T, E> result, bool condition, Func<T, Task<Result<K, E>>> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Func<T, Task<Result>> func)
	{
		return result.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Result<T> result, Func<T, bool> predicate, Func<T, Task<Result<K>>> func)
	{
		return result.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, Task<Result<K, E>>> func)
	{
		return result.CheckIf(predicate, func);
	}
}
