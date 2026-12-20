using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BimContourCore.Domain.Shared.CSharpFunctionals.Result.Extensions;

namespace CSharpFunctionalExtensions;

internal static class AsyncResultExtensionsLeftOperand
{
	public static async Task<Result<K, E>> Bind<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Result<K, E>> func)
	{
		return (await resultTask.DefaultAwait()).Bind(func);
	}

	public static async Task<Result<K>> Bind<T, K>(this Task<Result<T>> resultTask, Func<T, Result<K>> func)
	{
		return (await resultTask.DefaultAwait()).Bind(func);
	}

	public static async Task<Result<K>> Bind<K>(this Task<Result> resultTask, Func<Result<K>> func)
	{
		return (await resultTask.DefaultAwait()).Bind(func);
	}

	public static async Task<Result> Bind<T>(this Task<Result<T>> resultTask, Func<T, Result> func)
	{
		return (await resultTask.DefaultAwait()).Bind(func);
	}

	public static async Task<Result> Bind(this Task<Result> resultTask, Func<Result> func)
	{
		return (await resultTask.DefaultAwait()).Bind(func);
	}

	public static async Task<Result<T>> Check<T>(this Task<Result<T>> resultTask, Func<T, Result> func)
	{
		return (await resultTask.DefaultAwait()).Check(func);
	}

	public static async Task<Result<T>> Check<T, K>(this Task<Result<T>> resultTask, Func<T, Result<K>> func)
	{
		return (await resultTask.DefaultAwait()).Check(func);
	}

	public static async Task<Result<T, E>> Check<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Result<K, E>> func)
	{
		return (await resultTask.DefaultAwait()).Check(func);
	}

	public static Task<Result<T>> CheckIf<T>(this Task<Result<T>> resultTask, bool condition, Func<T, Result> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static Task<Result<T>> CheckIf<T, K>(this Task<Result<T>> resultTask, bool condition, Func<T, Result<K>> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> CheckIf<T, K, E>(this Task<Result<T, E>> resultTask, bool condition, Func<T, Result<K, E>> func)
	{
		if (condition)
		{
			return resultTask.Check(func);
		}
		return resultTask;
	}

	public static async Task<Result<T>> CheckIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Result> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static async Task<Result<T>> CheckIf<T, K>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Result<K>> func)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static async Task<Result<T, E>> CheckIf<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, Result<K, E>> func)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static async Task<Result> Combine(this IEnumerable<Task<Result>> tasks, string errorMessageSeparator = null)
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<E>, E> composerError)
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(composerError);
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this IEnumerable<Task<Result<T, E>>> tasks) where E : ICombine
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine();
	}

	public static async Task<Result<IEnumerable<T>>> Combine<T>(this IEnumerable<Task<Result<T>>> tasks, string errorMessageSeparator = null)
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result> Combine(this Task<IEnumerable<Result>> task, string errorMessageSeparator = null)
	{
		return (await task.DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this Task<IEnumerable<Result<T, E>>> task, Func<IEnumerable<E>, E> composerError)
	{
		return (await task.DefaultAwait()).Combine(composerError);
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this Task<IEnumerable<Result<T, E>>> task) where E : ICombine
	{
		return (await task.DefaultAwait()).Combine();
	}

	public static async Task<Result<IEnumerable<T>>> Combine<T>(this Task<IEnumerable<Result<T>>> task, string errorMessageSeparator = null)
	{
		return (await task.DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result> Combine(this Task<IEnumerable<Task<Result>>> task, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).Combine(errorMessageSeparator).DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<E>, E> composerError)
	{
		return await (await task.DefaultAwait()).Combine(composerError).DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>, E>> Combine<T, E>(this Task<IEnumerable<Task<Result<T, E>>>> task) where E : ICombine
	{
		return await (await task.DefaultAwait()).Combine().DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>>> Combine<T>(this Task<IEnumerable<Task<Result<T>>>> task, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).Combine(errorMessageSeparator).DefaultAwait();
	}

	public static async Task<Result<K, E>> Combine<T, K, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<T>, K> composer, Func<IEnumerable<E>, E> composerError)
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(composer, composerError);
	}

	public static async Task<Result<K, E>> Combine<T, K, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<T>, K> composer) where E : ICombine
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(composer);
	}

	public static async Task<Result<K>> Combine<T, K>(this IEnumerable<Task<Result<T>>> tasks, Func<IEnumerable<T>, K> composer, string errorMessageSeparator = null)
	{
		return (await Task.WhenAll(tasks).DefaultAwait()).Combine(composer, errorMessageSeparator);
	}

	public static async Task<Result<K, E>> Combine<T, K, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<T>, K> composer, Func<IEnumerable<E>, E> composerError)
	{
		return await (await task.DefaultAwait()).Combine(composer, composerError).DefaultAwait();
	}

	public static async Task<Result<K, E>> Combine<T, K, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<T>, K> composer) where E : ICombine
	{
		return await (await task.DefaultAwait()).Combine(composer).DefaultAwait();
	}

	public static async Task<Result<K>> Combine<T, K>(this Task<IEnumerable<Task<Result<T>>>> task, Func<IEnumerable<T>, K> composer, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).Combine(composer, errorMessageSeparator).DefaultAwait();
	}

	public static async Task<Result> CombineInOrder(this IEnumerable<Task<Result>> tasks, string errorMessageSeparator = null)
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result<IEnumerable<T>, E>> CombineInOrder<T, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<E>, E> composerError)
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(composerError);
	}

	public static async Task<Result<IEnumerable<T>, E>> CombineInOrder<T, E>(this IEnumerable<Task<Result<T, E>>> tasks) where E : ICombine
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine();
	}

	public static async Task<Result<IEnumerable<T>>> CombineInOrder<T>(this IEnumerable<Task<Result<T>>> tasks, string errorMessageSeparator = null)
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(errorMessageSeparator);
	}

	public static async Task<Result> CombineInOrder(this Task<IEnumerable<Task<Result>>> task, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).CombineInOrder(errorMessageSeparator).DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>, E>> CombineInOrder<T, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<E>, E> composerError)
	{
		return await (await task.DefaultAwait()).CombineInOrder(composerError).DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>, E>> CombineInOrder<T, E>(this Task<IEnumerable<Task<Result<T, E>>>> task) where E : ICombine
	{
		return await (await task.DefaultAwait()).CombineInOrder().DefaultAwait();
	}

	public static async Task<Result<IEnumerable<T>>> CombineInOrder<T>(this Task<IEnumerable<Task<Result<T>>>> task, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).CombineInOrder(errorMessageSeparator).DefaultAwait();
	}

	public static async Task<Result<K, E>> CombineInOrder<T, K, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<T>, K> composer, Func<IEnumerable<E>, E> composerError)
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(composer, composerError);
	}

	public static async Task<Result<K, E>> CombineInOrder<T, K, E>(this IEnumerable<Task<Result<T, E>>> tasks, Func<IEnumerable<T>, K> composer) where E : ICombine
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(composer);
	}

	public static async Task<Result<K>> CombineInOrder<T, K>(this IEnumerable<Task<Result<T>>> tasks, Func<IEnumerable<T>, K> composer, string errorMessageSeparator = null)
	{
		return (await CompleteInOrder(tasks).DefaultAwait()).Combine(composer, errorMessageSeparator);
	}

	public static async Task<Result<K, E>> CombineInOrder<T, K, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<T>, K> composer, Func<IEnumerable<E>, E> composerError)
	{
		return await (await task.DefaultAwait()).CombineInOrder(composer, composerError).DefaultAwait();
	}

	public static async Task<Result<K, E>> CombineInOrder<T, K, E>(this Task<IEnumerable<Task<Result<T, E>>>> task, Func<IEnumerable<T>, K> composer) where E : ICombine
	{
		return await (await task.DefaultAwait()).CombineInOrder(composer).DefaultAwait();
	}

	public static async Task<Result<K>> CombineInOrder<T, K>(this Task<IEnumerable<Task<Result<T>>>> task, Func<IEnumerable<T>, K> composer, string errorMessageSeparator = null)
	{
		return await (await task.DefaultAwait()).CombineInOrder(composer, errorMessageSeparator).DefaultAwait();
	}

	public static async Task<T[]> CompleteInOrder<T>(IEnumerable<Task<T>> tasks)
	{
		List<T> results = new List<T>();
		foreach (Task<T> task in tasks)
		{
			List<T> list = results;
			list.Add(await task.DefaultAwait());
		}
		return results.ToArray();
	}

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, string errorMessage)
	{
		return (await resultTask.DefaultAwait()).Ensure(predicate, errorMessage);
	}

	public static async Task<Result<T, E>> Ensure<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, E error)
	{
		return (await resultTask.DefaultAwait()).Ensure(predicate, error);
	}

	public static async Task<Result<T, E>> Ensure<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, E> errorPredicate)
	{
		return (await resultTask.DefaultAwait()).Ensure(predicate, errorPredicate);
	}

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, string> errorPredicate)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return result;
		}
		return result.Ensure(predicate, errorPredicate(result.Value));
	}

	public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Task<string>> errorPredicate)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsFailure)
		{
			return result;
		}
		Result<T> result2 = result;
		return result2.Ensure(predicate, await errorPredicate(result.Value));
	}

	public static async Task<Result> Ensure(this Task<Result> resultTask, Func<bool> predicate, string errorMessage)
	{
		return (await resultTask.DefaultAwait()).Ensure(predicate, errorMessage);
	}

	public static async Task<T> Finally<T>(this Task<Result> resultTask, Func<Result, T> func)
	{
		return (await resultTask.DefaultAwait()).Finally(func);
	}

	public static async Task<K> Finally<T, K>(this Task<Result<T>> resultTask, Func<Result<T>, K> func)
	{
		return (await resultTask.DefaultAwait()).Finally(func);
	}

	public static async Task<K> Finally<T, K, E>(this Task<Result<T, E>> resultTask, Func<Result<T, E>, K> func)
	{
		return (await resultTask.DefaultAwait()).Finally(func);
	}

	public static async Task<Result<K, E>> Map<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, K> func)
	{
		return (await resultTask.DefaultAwait()).Map(func);
	}

	public static async Task<Result<K>> Map<T, K>(this Task<Result<T>> resultTask, Func<T, K> func)
	{
		return (await resultTask.DefaultAwait()).Map(func);
	}

	public static async Task<Result<K>> Map<K>(this Task<Result> resultTask, Func<K> func)
	{
		return (await resultTask.DefaultAwait()).Map(func);
	}

	public static async Task<K> Match<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Task<K>> onSuccess, Func<E, Task<K>> onFailure)
	{
		return await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task<K> Match<K, T>(this Task<Result<T>> resultTask, Func<T, Task<K>> onSuccess, Func<string, Task<K>> onFailure)
	{
		return await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task<T> Match<T>(this Task<Result> resultTask, Func<Task<T>> onSuccess, Func<string, Task<T>> onFailure)
	{
		return await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task Match<T, E>(this Task<Result<T, E>> resultTask, Func<T, Task> onSuccess, Func<E, Task> onFailure)
	{
		await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task Match<T>(this Task<Result<T>> resultTask, Func<T, Task> onSuccess, Func<string, Task> onFailure)
	{
		await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task Match(this Task<Result> resultTask, Func<Task> onSuccess, Func<string, Task> onFailure)
	{
		await (await resultTask.DefaultAwait()).Match(onSuccess, onFailure).DefaultAwait();
	}

	public static async Task<K> Match<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, K> onSuccess, Func<E, K> onFailure)
	{
		return (await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static async Task<K> Match<K, T>(this Task<Result<T>> resultTask, Func<T, K> onSuccess, Func<string, K> onFailure)
	{
		return (await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static async Task<T> Match<T>(this Task<Result> resultTask, Func<T> onSuccess, Func<string, T> onFailure)
	{
		return (await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static async Task Match<T, E>(this Task<Result<T, E>> resultTask, Action<T> onSuccess, Action<E> onFailure)
	{
		(await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static async Task Match<T>(this Task<Result<T>> resultTask, Action<T> onSuccess, Action<string> onFailure)
	{
		(await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static async Task Match(this Task<Result> resultTask, Action onSuccess, Action<string> onFailure)
	{
		(await resultTask.DefaultAwait()).Match(onSuccess, onFailure);
	}

	public static Task<K> Match<T, K, E>(this Result<T, E> result, Func<T, Task<K>> onSuccess, Func<E, Task<K>> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static Task<K> Match<K, T>(this Result<T> result, Func<T, Task<K>> onSuccess, Func<string, Task<K>> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static Task<T> Match<T>(this Result result, Func<Task<T>> onSuccess, Func<string, Task<T>> onFailure)
	{
		return result.IsSuccess ? onSuccess() : onFailure(result.Error);
	}

	public static Task Match<T, E>(this Result<T, E> result, Func<T, Task> onSuccess, Func<E, Task> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static Task Match<T>(this Result<T> result, Func<T, Task> onSuccess, Func<string, Task> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static Task Match(this Result result, Func<Task> onSuccess, Func<string, Task> onFailure)
	{
		return result.IsSuccess ? onSuccess() : onFailure(result.Error);
	}

	public static async Task<Result<T>> OnFailure<T>(this Task<Result<T>> resultTask, Action action)
	{
		return (await resultTask.DefaultAwait()).OnFailure(action);
	}

	public static async Task<Result> OnFailure(this Task<Result> resultTask, Action action)
	{
		return (await resultTask.DefaultAwait()).OnFailure(action);
	}

	public static async Task<Result<T>> OnFailure<T>(this Task<Result<T>> resultTask, Action<string> action)
	{
		return (await resultTask.DefaultAwait()).OnFailure(action);
	}

	public static async Task<Result<T, E>> OnFailure<T, E>(this Task<Result<T, E>> resultTask, Action<E> action)
	{
		return (await resultTask.DefaultAwait()).OnFailure(action);
	}

	public static async Task<Result> OnFailure(this Task<Result> resultTask, Action<string> action)
	{
		return (await resultTask.DefaultAwait()).OnFailure(action);
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Task<Result<T>> resultTask, Func<Result<T>> func)
	{
		return (await resultTask.DefaultAwait()).OnFailureCompensate(func);
	}

	public static async Task<Result> OnFailureCompensate(this Task<Result> resultTask, Func<Result> func)
	{
		return (await resultTask.DefaultAwait()).OnFailureCompensate(func);
	}

	public static async Task<Result<T>> OnFailureCompensate<T>(this Task<Result<T>> resultTask, Func<string, Result<T>> func)
	{
		return (await resultTask.DefaultAwait()).OnFailureCompensate(func);
	}

	public static async Task<Result<T, E>> OnFailureCompensate<T, E>(this Task<Result<T, E>> resultTask, Func<E, Result<T, E>> func)
	{
		return (await resultTask.DefaultAwait()).OnFailureCompensate(func);
	}

	public static async Task<Result> OnFailureCompensate(this Task<Result> resultTask, Func<string, Result> func)
	{
		return (await resultTask.DefaultAwait()).OnFailureCompensate(func);
	}

	public static async Task<Result> Tap(this Task<Result> resultTask, Action action)
	{
		return (await resultTask.DefaultAwait()).Tap(action);
	}

	public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Action action)
	{
		return (await resultTask.DefaultAwait()).Tap(action);
	}

	public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Action<T> action)
	{
		return (await resultTask.DefaultAwait()).Tap(action);
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Task<Result<T, E>> resultTask, Action action)
	{
		return (await resultTask.DefaultAwait()).Tap(action);
	}

	public static async Task<Result<T, E>> Tap<T, E>(this Task<Result<T, E>> resultTask, Action<T> action)
	{
		return (await resultTask.DefaultAwait()).Tap(action);
	}

	public static Task<Result> TapIf(this Task<Result> resultTask, bool condition, Action action)
	{
		if (condition)
		{
			return resultTask.Tap(action);
		}
		return resultTask;
	}

	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Action action)
	{
		if (condition)
		{
			return resultTask.Tap(action);
		}
		return resultTask;
	}

	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Action<T> action)
	{
		if (condition)
		{
			return resultTask.Tap(action);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, bool condition, Action action)
	{
		if (condition)
		{
			return resultTask.Tap(action);
		}
		return resultTask;
	}

	public static Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, bool condition, Action<T> action)
	{
		if (condition)
		{
			return resultTask.Tap(action);
		}
		return resultTask;
	}

	public static async Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Action action)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static async Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Action<T> action)
	{
		Result<T> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static async Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Action action)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static async Task<Result<T, E>> TapIf<T, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Action<T> action)
	{
		Result<T, E> result = await resultTask.DefaultAwait();
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<T> OnBoth<T>(this Task<Result> resultTask, Func<Result, T> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K>(this Task<Result<T>> resultTask, Func<Result<T>, K> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static Task<K> OnBoth<T, K, E>(this Task<Result<T, E>> resultTask, Func<Result<T, E>, K> func)
	{
		return resultTask.Finally(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, K> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Task<Result<T>> resultTask, Func<T, K> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Task<Result> resultTask, Func<K> func)
	{
		return resultTask.Map(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K, E>> OnSuccess<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Result<K, E>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<T, K>(this Task<Result<T>> resultTask, Func<T, Result<K>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result<K>> OnSuccess<K>(this Task<Result> resultTask, Func<Result<K>> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess<T>(this Task<Result<T>> resultTask, Func<T, Result> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Task<Result> OnSuccess(this Task<Result> resultTask, Func<Result> func)
	{
		return resultTask.Bind(func);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result<T>> OnSuccess<T>(this Task<Result<T>> resultTask, Action<T> action)
	{
		return resultTask.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Task<Result> OnSuccess(this Task<Result> resultTask, Action action)
	{
		return resultTask.Tap(action);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Func<T, Result> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T>> Tap<T, K>(this Task<Result<T>> resultTask, Func<T, Result<K>> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Task<Result<T, E>> Tap<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, Result<K, E>> func)
	{
		return resultTask.Check(func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, bool condition, Func<T, Result> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Task<Result<T>> resultTask, bool condition, Func<T, Result<K>> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Task<Result<T, E>> resultTask, bool condition, Func<T, Result<K, E>> func)
	{
		return resultTask.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Result> func)
	{
		return resultTask.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T>> TapIf<T, K>(this Task<Result<T>> resultTask, Func<T, bool> predicate, Func<T, Result<K>> func)
	{
		return resultTask.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Task<Result<T, E>> TapIf<T, K, E>(this Task<Result<T, E>> resultTask, Func<T, bool> predicate, Func<T, Result<K, E>> func)
	{
		return resultTask.CheckIf(predicate, func);
	}
}
