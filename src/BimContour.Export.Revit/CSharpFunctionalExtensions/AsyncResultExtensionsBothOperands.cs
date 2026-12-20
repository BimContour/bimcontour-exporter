using System;
using System.Threading.Tasks;

namespace CSharpFunctionalExtensions;

internal static class AsyncResultExtensionsBothOperands
{
	public static async Task<Result<K, E>> Bind<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<Result<K, E>>> func)
	{
		return await (await resultTask.DefaultAwait()).Bind(func).DefaultAwait();
	}

	public static async Task<Result<K>> Bind<T, K>(this Task<Result<T>> resultTask, Func<T, Task<Result<K>>> func)
	{
		return await (await resultTask.DefaultAwait()).Bind(func).DefaultAwait();
	}

	public static async Task<Result<K>> Bind<K>(this Task<Result> resultTask, Func<Task<Result<K>>> func)
	{
		return await (await resultTask.DefaultAwait()).Bind(func).DefaultAwait();
	}

	public static async Task<Result> Bind<T>(this Task<Result<T>> resultTask, Func<T, Task<Result>> func)
	{
		return await (await resultTask.DefaultAwait()).Bind(func).DefaultAwait();
	}

	public static async Task<Result> Bind(this Task<Result> resultTask, Func<Task<Result>> func)
	{
		return await (await resultTask.DefaultAwait()).Bind(func).DefaultAwait();
	}

	public static async Task<Result<T>> Check<T>(this Task<Result<T>> resultTask, Func<T, Task<Result>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		return await result.Bind(func).Map(() => result.Value).DefaultAwait();
	}

	public static async Task<Result<T>> Check<T, K>(this Task<Result<T>> resultTask, Func<T, Task<Result<K>>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		return await result.Bind(func).Map((K _) => result.Value).DefaultAwait();
	}

	public static async Task<Result<T, E>> Check<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<Result<K, E>>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		return await result.Bind(func).Map((K _) => result.Value).DefaultAwait();
	}

	public static Task<Result<T>> CheckIf<T>(this Task<Result<T>> resultTask, bool condition, Func<T, Task<Result>> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static Task<Result<T>> CheckIf<T, K>(this Task<Result<T>> resultTask, bool condition, Func<T, Task<Result<K>>> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> CheckIf<T, K, E>(this Task<Result<T, E>> resultTask, bool condition, Func<T, Task<Result<K, E>>> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static async Task<Result<T>> CheckIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task<Result>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Check(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> CheckIf<T, K>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task<Result<K>>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Check(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> CheckIf<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, Task<Result<K, E>>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Check(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, Task<bool>> predicate, string errorMessage)
	{
		Result<T> result = await resultTask.DefaultAwait();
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

	public static async Task<Result<T, E>> Ensure<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task<bool>> predicate, E error)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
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

	public static async Task<Result<T, E>> Ensure<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task<bool>> predicate, Func<T, E> errorPredicate)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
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

	public static async Task<Result<T, E>> Ensure<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task<bool>> predicate, Func<T, Task<E>> errorPredicate)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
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

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, Task<bool>> predicate, Func<T, string> errorPredicate)
	{
		Result<T> result = await resultTask.DefaultAwait();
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

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, Task<bool>> predicate, Func<T, Task<string>> errorPredicate)
	{
		Result<T> result = await resultTask.DefaultAwait();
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

	public static async Task<Result> Ensure(this Task<Result> resultTask, Func<Task<bool>> predicate, string errorMessage)
	{
		Result result = await resultTask.DefaultAwait();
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

	public static async Task<T> Finally<T>(this Task<Result> resultTask, Func<Result, Task<T>> func)
	{
		return await func(await resultTask.DefaultAwait()).DefaultAwait();
	}

	public static async Task<K> Finally<T, K>(this Task<Result<T>> resultTask, Func<Result<T>, Task<K>> func)
	{
		return await func(await resultTask.DefaultAwait()).DefaultAwait();
	}

	public static async Task<K> Finally<T, K, E>(this Task<Result<T, E>> resultTask, Func<Result<T, E>, Task<K>> func)
	{
		return await func(await resultTask.DefaultAwait()).DefaultAwait();
	}

	public static async Task<Result<K, E>> Map<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<K>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return Result.Failure<K, E>(result.Error);
		}
		return Result.Success<K, E>(await func(result.Value).DefaultAwait());
	}

	public static async Task<Result<K>> Map<T, K>(this Task<Result<T>> resultTask, Func<T, Task<K>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(await func(result.Value).DefaultAwait());
	}

	public static async Task<Result<K>> Map<K>(this Task<Result> resultTask, Func<Task<K>> func)
	{
		Result result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(await func().DefaultAwait());
	}

	public static async Task<Result<T, E>> OnFailure<T, E>(this Task<Result<T, E>> resultTask, Func<Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailure<T>(this Task<Result<T>> resultTask, Func<Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> OnFailure(this Task<Result> resultTask, Func<Task> func)
	{
		Result result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailure<T>(this Task<Result<T>> resultTask, Func<string, Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailure<T, E>(this Task<Result<T, E>> resultTask, Func<E, Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailureCompensate<T, E>(this Task<Result<T, E>> resultTask, Func<Task<Result<T, E>>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Task<Result<T>> resultTask, Func<Task<Result<T>>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> OnFailureCompensate(this Task<Result> resultTask, Func<Task<Result>> func)
	{
		Result result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Task<Result<T>> resultTask, Func<string, Task<Result<T>>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> OnFailureCompensate<T, E>(this Task<Result<T, E>> resultTask, Func<E, Task<Result<T, E>>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return await func(result.Error).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result> Tap(this Task<Result> resultTask, Func<Task> func)
	{
		Result result = await resultTask.DefaultAwait();
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Func<Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Func<T, Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess)
		{
			await func(result.Value).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Task<Result<T, E>> resultTask, Func<Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess)
		{
			await func().DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess)
		{
			await func(result.Value).DefaultAwait();
		}
		return result;
	}

	public static Task<Result> TapIf(this Task<Result> resultTask, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return resultTask.Tap(func);
		}
		return resultTask;
	}

	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return resultTask.Tap(func);
		}
		return resultTask;
	}

	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Func<T, Task> func)
	{
		if (condition)
		{
			return resultTask.Tap(func);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, bool condition, Func<Task> func)
	{
		if (condition)
		{
			return resultTask.Tap(func);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, bool condition, Func<T, Task> func)
	{
		if (condition)
		{
			return resultTask.Tap(func);
		}
		return resultTask;
	}

	public static async Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Tap(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Tap(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Tap(func).DefaultAwait();
		}
		return result;
	}

	public static async Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, Task> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return await result.Tap(func).DefaultAwait();
		}
		return result;
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<T> OnBoth<T>(this Task<Result> resultTask, Func<Result, Task<T>> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K>(this Task<Result<T>> resultTask, Func<Result<T>, Task<K>> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K, E>(this Task<Result<T, E>> resultTask, Func<Result<T, E>, Task<K>> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<K>> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Task<Result<T>> resultTask, Func<T, Task<K>> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Task<Result> resultTask, Func<Task<K>> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<Result<K, E>>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Task<Result<T>> resultTask, Func<T, Task<Result<K>>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Task<Result> resultTask, Func<Task<Result<K>>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess<T>(this Task<Result<T>> resultTask, Func<T, Task<Result>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess(this Task<Result> resultTask, Func<Task<Result>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result<T, E>> OnSuccess<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task> action)
	{
		return resultTask.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result<T>> OnSuccess<T>(this Task<Result<T>> resultTask, Func<T, Task> action)
	{
		return resultTask.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result> OnSuccess(this Task<Result> resultTask, Func<Task> action)
	{
		return resultTask.Tap(action);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Func<T, Task<Result>> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T, K>(this Task<Result<T>> resultTask, Func<T, Task<Result<K>>> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T, E>> Tap<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<Result<K, E>>> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Func<T, Task<Result>> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Task<Result<T>> resultTask, bool condition, Func<T, Task<Result<K>>> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Task<Result<T, E>> resultTask, bool condition, Func<T, Task<Result<K, E>>> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task<Result>> func)
	{
		return resultTask.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task<Result<K>>> func)
	{
		return resultTask.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, Task<Result<K, E>>> func)
	{
		return resultTask.CheckIf(predicate, func);
	}
}
