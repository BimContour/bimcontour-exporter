using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using BimContourCore.Domain.Shared.CSharpFunctionals.Result.Extensions;

namespace CSharpFunctionalExtensions;

internal static class ResultExtensions
{
	public static Result<K> BindWithTransactionScope<T, K>(this Result<T> self, Func<T, Result<K>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Result<K> BindWithTransactionScope<K>(this Result self, Func<Result<K>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Result BindWithTransactionScope<T>(this Result<T> self, Func<T, Result> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Result BindWithTransactionScope(this Result self, Func<Result> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Result<K, E> BindWithTransactionScope<T, K, E>(this Result<T, E> self, Func<T, Result<K, E>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K, E>> BindWithTransactionScope<T, K, E>(this Task<Result<T, E>> self, Func<T, Task<Result<K, E>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Task<Result<K>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<K>(this Task<Result> self, Func<Task<Result<K>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope<T>(this Task<Result<T>> self, Func<T, Task<Result>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope(this Task<Result> self, Func<Task<Result>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K, E>> BindWithTransactionScope<T, K, E>(this Task<Result<T, E>> self, Func<T, Result<K, E>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Result<K>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<K>(this Task<Result> self, Func<Result<K>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope<T>(this Task<Result<T>> self, Func<T, Result> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope(this Task<Result> self, Func<Result> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K, E>> BindWithTransactionScope<T, K, E>(this Result<T, E> self, Func<T, Task<Result<K, E>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<T, K>(this Result<T> self, Func<T, Task<Result<K>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result<K>> BindWithTransactionScope<K>(this Result self, Func<Task<Result<K>>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope<T>(this Result<T> self, Func<T, Task<Result>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Task<Result> BindWithTransactionScope(this Result self, Func<Task<Result>> f)
	{
		return WithTransactionScope(() => self.Bind(f));
	}

	public static Result<T> Check<T>(this Result<T> result, Func<T, Result> func)
	{
		return result.Bind(func).Map(() => result.Value);
	}

	public static Result<T> Check<T, K>(this Result<T> result, Func<T, Result<K>> func)
	{
		return result.Bind(func).Map((K _) => result.Value);
	}

	public static Result<T, E> Check<T, K, E>(this Result<T, E> result, Func<T, Result<K, E>> func)
	{
		return result.Bind(func).Map((K _) => result.Value);
	}

	public static Result<T> CheckIf<T>(this Result<T> result, bool condition, Func<T, Result> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result<T> CheckIf<T, K>(this Result<T> result, bool condition, Func<T, Result<K>> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result<T, E> CheckIf<T, K, E>(this Result<T, E> result, bool condition, Func<T, Result<K, E>> func)
	{
		if (condition)
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result<T> CheckIf<T>(this Result<T> result, Func<T, bool> predicate, Func<T, Result> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result<T> CheckIf<T, K>(this Result<T> result, Func<T, bool> predicate, Func<T, Result<K>> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result<T, E> CheckIf<T, K, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, Result<K, E>> func)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Check(func);
		}
		return result;
	}

	public static Result Combine(this IEnumerable<Result> results, string errorMessageSeparator = null)
	{
		return Result.Combine(results, errorMessageSeparator);
	}

	public static Result<IEnumerable<T>, E> Combine<T, E>(this IEnumerable<Result<T, E>> results) where E : ICombine
	{
		results = results.ToList();
		Result<bool, E> result = Result.Combine(results);
		return result.IsSuccess ? Result.Success<IEnumerable<T>, E>(results.Select((Result<T, E> e) => e.Value)) : Result.Failure<IEnumerable<T>, E>(result.Error);
	}

	public static Result<IEnumerable<T>, E> Combine<T, E>(this IEnumerable<Result<T, E>> results, Func<IEnumerable<E>, E> composerError)
	{
		results = results.ToList();
		Result<bool, E> result = Result.Combine(results, composerError);
		return result.IsSuccess ? Result.Success<IEnumerable<T>, E>(results.Select((Result<T, E> e) => e.Value)) : Result.Failure<IEnumerable<T>, E>(result.Error);
	}

	public static Result<IEnumerable<T>> Combine<T>(this IEnumerable<Result<T>> results, string errorMessageSeparator = null)
	{
		results = results.ToList();
		Result result = Result.Combine(results, errorMessageSeparator);
		return result.IsSuccess ? Result.Success(results.Select((Result<T> e) => e.Value)) : Result.Failure<IEnumerable<T>>(result.Error);
	}

	public static Result<K, E> Combine<T, K, E>(this IEnumerable<Result<T, E>> results, Func<IEnumerable<T>, K> composer, Func<IEnumerable<E>, E> composerError)
	{
		Result<IEnumerable<T>, E> result = results.Combine(composerError);
		return result.IsSuccess ? Result.Success<K, E>(composer(result.Value)) : Result.Failure<K, E>(result.Error);
	}

	public static Result<K, E> Combine<T, K, E>(this IEnumerable<Result<T, E>> results, Func<IEnumerable<T>, K> composer) where E : ICombine
	{
		Result<IEnumerable<T>, E> result = results.Combine();
		return result.IsSuccess ? Result.Success<K, E>(composer(result.Value)) : Result.Failure<K, E>(result.Error);
	}

	public static Result<K> Combine<T, K>(this IEnumerable<Result<T>> results, Func<IEnumerable<T>, K> composer, string errorMessageSeparator = null)
	{
		Result<IEnumerable<T>> result = results.Combine(errorMessageSeparator);
		return result.IsSuccess ? Result.Success(composer(result.Value)) : Result.Failure<K>(result.Error);
	}

	public static void Deconstruct(this Result result, out bool isSuccess, out bool isFailure)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
	}

	public static void Deconstruct(this Result result, out bool isSuccess, out bool isFailure, out string error)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
		error = (result.IsFailure ? result.Error : null);
	}

	public static void Deconstruct<T>(this Result<T> result, out bool isSuccess, out bool isFailure)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
	}

	public static void Deconstruct<T>(this Result<T> result, out bool isSuccess, out bool isFailure, out T value)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
		value = (result.IsSuccess ? result.Value : default(T));
	}

	public static void Deconstruct<T>(this Result<T> result, out bool isSuccess, out bool isFailure, out T value, out string error)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
		value = (result.IsSuccess ? result.Value : default(T));
		error = (result.IsFailure ? result.Error : null);
	}

	public static void Deconstruct<T, E>(this Result<T, E> result, out bool isSuccess, out bool isFailure)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
	}

	public static void Deconstruct<T, E>(this Result<T, E> result, out bool isSuccess, out bool isFailure, out T value)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
		value = (result.IsSuccess ? result.Value : default(T));
	}

	public static void Deconstruct<T, E>(this Result<T, E> result, out bool isSuccess, out bool isFailure, out T value, out E error)
	{
		isSuccess = result.IsSuccess;
		isFailure = result.IsFailure;
		value = (result.IsSuccess ? result.Value : default(T));
		error = (result.IsFailure ? result.Error : default(E));
	}

	public static Result<T, E> Ensure<T, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, E> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!predicate(result.Value))
		{
			return Result.Failure<T, E>(errorPredicate(result.Value));
		}
		return result;
	}

	public static Result<T, E> Ensure<T, E>(this Result<T, E> result, Func<T, bool> predicate, E error)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!predicate(result.Value))
		{
			return Result.Failure<T, E>(error);
		}
		return result;
	}

	public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, string errorMessage)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!predicate(result.Value))
		{
			return Result.Failure<T>(errorMessage);
		}
		return result;
	}

	public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, Func<T, string> errorPredicate)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!predicate(result.Value))
		{
			return Result.Failure<T>(errorPredicate(result.Value));
		}
		return result;
	}

	public static Result Ensure(this Result result, Func<bool> predicate, string errorMessage)
	{
		if (result.IsFailure)
		{
			return result;
		}
		if (!predicate())
		{
			return Result.Failure(errorMessage);
		}
		return result;
	}

	public static T Finally<T>(this Result result, Func<Result, T> func)
	{
		return func(result);
	}

	public static K Finally<T, K>(this Result<T> result, Func<Result<T>, K> func)
	{
		return func(result);
	}

	public static K Finally<T, K, E>(this Result<T, E> result, Func<Result<T, E>, K> func)
	{
		return func(result);
	}

	public static Result<K, E> Map<T, K, E>(this Result<T, E> result, Func<T, K> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K, E>(result.Error);
		}
		return Result.Success<K, E>(func(result.Value));
	}

	public static Result<K> Map<T, K>(this Result<T> result, Func<T, K> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(func(result.Value));
	}

	public static Result<K> Map<K>(this Result result, Func<K> func)
	{
		if (result.IsFailure)
		{
			return Result.Failure<K>(result.Error);
		}
		return Result.Success(func());
	}

	public static Result MapError(this Result result, Func<string, string> errorFactory)
	{
		if (result.IsFailure)
		{
			return Result.Failure(errorFactory(result.Error));
		}
		return Result.Success();
	}

	public static Result<T> MapError<T>(this Result<T> result, Func<string, string> errorFactory)
	{
		if (result.IsFailure)
		{
			return Result.Failure<T>(errorFactory(result.Error));
		}
		return Result.Success(result.Value);
	}

	public static Result<T, E> MapError<T, E>(this Result<T> result, Func<string, E> errorFactory)
	{
		if (result.IsFailure)
		{
			return Result.Failure<T, E>(errorFactory(result.Error));
		}
		return Result.Success<T, E>(result.Value);
	}

	public static Result<T> MapError<T, E>(this Result<T, E> result, Func<E, string> errorFactory)
	{
		if (result.IsFailure)
		{
			return Result.Failure<T>(errorFactory(result.Error));
		}
		return Result.Success(result.Value);
	}

	public static Result<T, E2> MapError<T, E, E2>(this Result<T, E> result, Func<E, E2> errorFactory)
	{
		if (result.IsFailure)
		{
			return Result.Failure<T, E2>(errorFactory(result.Error));
		}
		return Result.Success<T, E2>(result.Value);
	}

	public static async Task<Result> MapError(this Task<Result> resultTask, Func<string, string> errorFactory)
	{
		return (await resultTask.DefaultAwait()).MapError(errorFactory);
	}

	public static async Task<Result<T>> MapError<T>(this Task<Result<T>> resultTask, Func<string, string> errorFactory)
	{
		return (await resultTask.DefaultAwait()).MapError(errorFactory);
	}

	public static async Task<Result<T, E>> MapError<T, E>(this Task<Result<T>> resultTask, Func<string, E> errorFactory)
	{
		return (await resultTask.DefaultAwait()).MapError(errorFactory);
	}

	public static async Task<Result<T>> MapError<T, E>(this Task<Result<T, E>> resultTask, Func<E, string> errorFactory)
	{
		return (await resultTask.DefaultAwait()).MapError(errorFactory);
	}

	public static async Task<Result<T, E2>> MapError<T, E, E2>(this Task<Result<T, E>> resultTask, Func<E, E2> errorFactory)
	{
		return (await resultTask.DefaultAwait()).MapError(errorFactory);
	}

	public static Result<K> MapWithTransactionScope<T, K>(this Result<T> self, Func<T, K> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Result<K> MapWithTransactionScope<K>(this Result self, Func<K> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Task<K>> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<K>(this Task<Result> self, Func<Task<K>> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, K> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<K>(this Task<Result> self, Func<K> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<T, K>(this Result<T> self, Func<T, Task<K>> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static Task<Result<K>> MapWithTransactionScope<K>(this Result self, Func<Task<K>> f)
	{
		return WithTransactionScope(() => self.Map(f));
	}

	public static K Match<T, K, E>(this Result<T, E> result, Func<T, K> onSuccess, Func<E, K> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static K Match<K, T>(this Result<T> result, Func<T, K> onSuccess, Func<string, K> onFailure)
	{
		return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
	}

	public static T Match<T>(this Result result, Func<T> onSuccess, Func<string, T> onFailure)
	{
		return result.IsSuccess ? onSuccess() : onFailure(result.Error);
	}

	public static void Match<T, E>(this Result<T, E> result, Action<T> onSuccess, Action<E> onFailure)
	{
		if (result.IsSuccess)
		{
			onSuccess(result.Value);
		}
		else
		{
			onFailure(result.Error);
		}
	}

	public static void Match<T>(this Result<T> result, Action<T> onSuccess, Action<string> onFailure)
	{
		if (result.IsSuccess)
		{
			onSuccess(result.Value);
		}
		else
		{
			onFailure(result.Error);
		}
	}

	public static void Match(this Result result, Action onSuccess, Action<string> onFailure)
	{
		if (result.IsSuccess)
		{
			onSuccess();
		}
		else
		{
			onFailure(result.Error);
		}
	}

	public static Result<T, E> OnFailure<T, E>(this Result<T, E> result, Action action)
	{
		if (result.IsFailure)
		{
			action();
		}
		return result;
	}

	public static Result<T> OnFailure<T>(this Result<T> result, Action action)
	{
		if (result.IsFailure)
		{
			action();
		}
		return result;
	}

	public static Result OnFailure(this Result result, Action action)
	{
		if (result.IsFailure)
		{
			action();
		}
		return result;
	}

	public static Result<T, E> OnFailure<T, E>(this Result<T, E> result, Action<E> action)
	{
		if (result.IsFailure)
		{
			action(result.Error);
		}
		return result;
	}

	public static Result<T> OnFailure<T>(this Result<T> result, Action<string> action)
	{
		if (result.IsFailure)
		{
			action(result.Error);
		}
		return result;
	}

	public static Result OnFailure(this Result result, Action<string> action)
	{
		if (result.IsFailure)
		{
			action(result.Error);
		}
		return result;
	}

	public static Result<T, E> OnFailureCompensate<T, E>(this Result<T, E> result, Func<Result<T, E>> func)
	{
		if (result.IsFailure)
		{
			return func();
		}
		return result;
	}

	public static Result<T> OnFailureCompensate<T>(this Result<T> result, Func<Result<T>> func)
	{
		if (result.IsFailure)
		{
			return func();
		}
		return result;
	}

	public static Result OnFailureCompensate(this Result result, Func<Result> func)
	{
		if (result.IsFailure)
		{
			return func();
		}
		return result;
	}

	public static Result<T, E> OnFailureCompensate<T, E>(this Result<T, E> result, Func<E, Result<T, E>> func)
	{
		if (result.IsFailure)
		{
			return func(result.Error);
		}
		return result;
	}

	public static Result<T> OnFailureCompensate<T>(this Result<T> result, Func<string, Result<T>> func)
	{
		if (result.IsFailure)
		{
			return func(result.Error);
		}
		return result;
	}

	public static Result OnFailureCompensate(this Result result, Func<string, Result> func)
	{
		if (result.IsFailure)
		{
			return func(result.Error);
		}
		return result;
	}

	public static Result OnSuccessTry(this Result result, Action action, Func<Exception, string> errorHandler = null)
	{
		return result.IsFailure ? result : Result.Try(action, errorHandler);
	}

	public static Result<T> OnSuccessTry<T>(this Result result, Func<T> func, Func<Exception, string> errorHandler = null)
	{
		return result.IsFailure ? Result.Failure<T>(result.Error) : Result.Try(func, errorHandler);
	}

	public static Result OnSuccessTry<T>(this Result<T> result, Action<T> action, Func<Exception, string> errorHandler = null)
	{
		return result.IsFailure ? Result.Failure(result.Error) : Result.Try(() =>
		{
			action(result.Value);
		}, errorHandler);
	}

	public static Result<K> OnSuccessTry<T, K>(this Result<T> result, Func<T, K> func, Func<Exception, string> errorHandler = null)
	{
		return result.IsFailure ? Result.Failure<K>(result.Error) : Result.Try(() => func(result.Value), errorHandler);
	}

	public static async Task<Result> OnSuccessTry(this Task<Result> task, Func<Task> func, Func<Exception, string> errorHandler = null)
	{
		return await (await task.DefaultAwait()).OnSuccessTry(func, errorHandler);
	}

	public static async Task<Result<T>> OnSuccessTry<T>(this Task<Result> task, Func<Task<T>> func, Func<Exception, string> errorHandler = null)
	{
		return await (await task.DefaultAwait()).OnSuccessTry(func, errorHandler);
	}

	public static async Task<Result> OnSuccessTry<T>(this Task<Result<T>> task, Func<T, Task> func, Func<Exception, string> errorHandler = null)
	{
		return await (await task.DefaultAwait()).OnSuccessTry(func, errorHandler);
	}

	public static async Task<Result<K>> OnSuccessTry<T, K>(this Task<Result<T>> task, Func<T, Task<K>> func, Func<Exception, string> errorHandler = null)
	{
		return await (await task.DefaultAwait()).OnSuccessTry(func, errorHandler);
	}

	public static async Task<Result> OnSuccessTry(this Task<Result> task, Action action, Func<Exception, string> errorHandler = null)
	{
		return (await task.DefaultAwait()).OnSuccessTry(action, errorHandler);
	}

	public static async Task<Result<T>> OnSuccessTry<T>(this Task<Result> task, Func<T> func, Func<Exception, string> errorHandler = null)
	{
		return (await task.DefaultAwait()).OnSuccessTry(func, errorHandler);
	}

	public static async Task<Result> OnSuccessTry<T>(this Task<Result<T>> task, Action<T> action, Func<Exception, string> errorHandler = null)
	{
		return (await task.DefaultAwait()).OnSuccessTry(action, errorHandler);
	}

	public static async Task<Result<K>> OnSuccessTry<T, K>(this Task<Result<T>> task, Func<T, K> action, Func<Exception, string> errorHandler = null)
	{
		return (await task.DefaultAwait()).OnSuccessTry(action, errorHandler);
	}

	public static async Task<Result> OnSuccessTry(this Result result, Func<Task> func, Func<Exception, string> errorHandler = null)
	{
		return (!result.IsFailure) ? (await Result.Try(func, errorHandler)) : result;
	}

	public static async Task OnSuccessTry<T>(this Result<T> result, Func<T, Task> func)
	{
		if (result.IsSuccess)
		{
			await func(result.Value);
		}
	}

	public static async Task OnSuccessTry<T, E>(this Result<T, E> result, Func<T, Task> func)
	{
		if (result.IsSuccess)
		{
			await func(result.Value);
		}
	}

	public static async Task<Result<T>> OnSuccessTry<T>(this Result result, Func<Task<T>> func, Func<Exception, string> errorHandler = null)
	{
		return (!result.IsFailure) ? (await Result.Try(func, errorHandler)) : Result.Failure<T>(result.Error);
	}

	public static async Task<Result> OnSuccessTry<T>(this Result<T> result, Func<T, Task> func, Func<Exception, string> errorHandler = null)
	{
		return (!result.IsFailure) ? (await Result.Try(async () =>
		{
			await func(result.Value);
		}, errorHandler)) : Result.Failure(result.Error);
	}

	public static async Task<Result<K>> OnSuccessTry<T, K>(this Result<T> result, Func<T, Task<K>> func, Func<Exception, string> errorHandler = null)
	{
		return (!result.IsFailure) ? (await Result.Try(async () => await func(result.Value), errorHandler)) : Result.Failure<K>(result.Error);
	}

	public static Result<TR> SelectMany<T, TK, TR>(this Result<T> result, Func<T, Result<TK>> func, Func<T, TK, TR> project)
	{
		return result.Bind(func).Map((TK x) => project(result.Value, x));
	}

	public static Result<TR, TE> SelectMany<T, TK, TE, TR>(this Result<T, TE> result, Func<T, Result<TK, TE>> func, Func<T, TK, TR> project)
	{
		return result.Bind(func).Map((TK x) => project(result.Value, x));
	}

	public static async Task<Result<TR>> SelectMany<T, TK, TR>(this Task<Result<T>> resultTask, Func<T, Task<Result<TK>>> func, Func<T, TK, TR> project)
	{
		return await (await resultTask.DefaultAwait()).SelectMany(func, project).DefaultAwait();
	}

	public static async Task<Result<TR, TE>> SelectMany<T, TK, TE, TR>(this Task<Result<T, TE>> resultTask, Func<T, Task<Result<TK, TE>>> func, Func<T, TK, TR> project)
	{
		return await (await resultTask.DefaultAwait()).SelectMany(func, project).DefaultAwait();
	}

	public static async Task<Result<TR>> SelectMany<T, TK, TR>(this Task<Result<T>> resultTask, Func<T, Result<TK>> func, Func<T, TK, TR> project)
	{
		return (await resultTask.DefaultAwait()).SelectMany(func, project);
	}

	public static async Task<Result<TR, TE>> SelectMany<T, TK, TE, TR>(this Task<Result<T, TE>> resultTask, Func<T, Result<TK, TE>> func, Func<T, TK, TR> project)
	{
		return (await resultTask.DefaultAwait()).SelectMany(func, project);
	}

	public static Task<Result<TR>> SelectMany<T, TK, TR>(this Result<T> result, Func<T, Task<Result<TK>>> func, Func<T, TK, TR> project)
	{
		return result.Bind(func).Map((TK x) => project(result.Value, x));
	}

	public static Task<Result<TR, TE>> SelectMany<T, TK, TE, TR>(this Result<T, TE> result, Func<T, Task<Result<TK, TE>>> func, Func<T, TK, TR> project)
	{
		return result.Bind(func).Map((TK x) => project(result.Value, x));
	}

	public static Result Tap(this Result result, Action action)
	{
		if (result.IsSuccess)
		{
			action();
		}
		return result;
	}

	public static Result<T> Tap<T>(this Result<T> result, Action action)
	{
		if (result.IsSuccess)
		{
			action();
		}
		return result;
	}

	public static Result<T> Tap<T>(this Result<T> result, Action<T> action)
	{
		if (result.IsSuccess)
		{
			action(result.Value);
		}
		return result;
	}

	public static Result<T, E> Tap<T, E>(this Result<T, E> result, Action action)
	{
		if (result.IsSuccess)
		{
			action();
		}
		return result;
	}

	public static Result<T, E> Tap<T, E>(this Result<T, E> result, Action<T> action)
	{
		if (result.IsSuccess)
		{
			action(result.Value);
		}
		return result;
	}

	public static Result TapIf(this Result result, bool condition, Action action)
	{
		if (condition)
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T> TapIf<T>(this Result<T> result, bool condition, Action action)
	{
		if (condition)
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T> TapIf<T>(this Result<T> result, bool condition, Action<T> action)
	{
		if (condition)
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T, E> TapIf<T, E>(this Result<T, E> result, bool condition, Action action)
	{
		if (condition)
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T, E> TapIf<T, E>(this Result<T, E> result, bool condition, Action<T> action)
	{
		if (condition)
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Action action)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Action<T> action)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T, E> TapIf<T, E>(this Result<T, E> result, Func<T, bool> predicate, Action action)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	public static Result<T, E> TapIf<T, E>(this Result<T, E> result, Func<T, bool> predicate, Action<T> action)
	{
		if (result.IsSuccess && predicate(result.Value))
		{
			return result.Tap(action);
		}
		return result;
	}

	private static T WithTransactionScope<T>(Func<T> f) where T : IResult
	{
		using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
		T result = f();
		if (result.IsSuccess)
		{
			transactionScope.Complete();
		}
		return result;
	}

	private static async Task<T> WithTransactionScope<T>(Func<Task<T>> f) where T : IResult
	{
		using TransactionScope trans = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
		T result = await f().DefaultAwait();
		if (result.IsSuccess)
		{
			trans.Complete();
		}
		return result;
	}

	[Obsolete("Use Finally() instead.")]
	public static T OnBoth<T>(this Result result, Func<Result, T> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static K OnBoth<T, K>(this Result<T> result, Func<Result<T>, K> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Finally() instead.")]
	public static K OnBoth<T, K, E>(this Result<T, E> result, Func<Result<T, E>, K> func)
	{
		return result.Finally(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Result<K, E> OnSuccess<T, K, E>(this Result<T, E> result, Func<T, K> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Result<K> OnSuccess<T, K>(this Result<T> result, Func<T, K> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Map() instead.")]
	public static Result<K> OnSuccess<K>(this Result result, Func<K> func)
	{
		return result.Map(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Result<K, E> OnSuccess<T, K, E>(this Result<T, E> result, Func<T, Result<K, E>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Result<K> OnSuccess<T, K>(this Result<T> result, Func<T, Result<K>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Result<K> OnSuccess<K>(this Result result, Func<Result<K>> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Result OnSuccess<T>(this Result<T> result, Func<T, Result> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Bind() instead.")]
	public static Result OnSuccess(this Result result, Func<Result> func)
	{
		return result.Bind(func);
	}

	[Obsolete("Use Tap() instead.")]
	public static Result<T, E> OnSuccess<T, E>(this Result<T, E> result, Action<T> action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Result<T> OnSuccess<T>(this Result<T> result, Action<T> action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use Tap() instead.")]
	public static Result OnSuccess(this Result result, Action action)
	{
		return result.Tap(action);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Result<K> OnSuccessWithTransactionScope<T, K>(this Result<T> self, Func<T, K> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Result<K> OnSuccessWithTransactionScope<K>(this Result self, Func<K> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Result<K> OnSuccessWithTransactionScope<T, K>(this Result<T> self, Func<T, Result<K>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Result<K> OnSuccessWithTransactionScope<K>(this Result self, Func<Result<K>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Result OnSuccessWithTransactionScope<T>(this Result<T> self, Func<T, Result> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Result OnSuccessWithTransactionScope(this Result self, Func<Result> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Task<K>> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Task<Result> self, Func<Task<K>> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Task<Result<K>>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Task<Result> self, Func<Task<Result<K>>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope<T>(this Task<Result<T>> self, Func<T, Task<Result>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope(this Task<Result> self, Func<Task<Result>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, K> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Task<Result> self, Func<K> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Task<Result<T>> self, Func<T, Result<K>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Task<Result> self, Func<Result<K>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope<T>(this Task<Result<T>> self, Func<T, Result> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope(this Task<Result> self, Func<Result> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Result<T> self, Func<T, Task<K>> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use MapWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Result self, Func<Task<K>> f)
	{
		return self.MapWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<T, K>(this Result<T> self, Func<T, Task<Result<K>>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result<K>> OnSuccessWithTransactionScope<K>(this Result self, Func<Task<Result<K>>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope<T>(this Result<T> self, Func<T, Task<Result>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use BindWithTransactionScope() instead.")]
	public static Task<Result> OnSuccessWithTransactionScope(this Result self, Func<Task<Result>> f)
	{
		return self.BindWithTransactionScope(f);
	}

	[Obsolete("Use Check() instead.")]
	public static Result<T> Tap<T>(this Result<T> result, Func<T, Result> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Result<T> Tap<T, K>(this Result<T> result, Func<T, Result<K>> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use Check() instead.")]
	public static Result<T, E> Tap<T, K, E>(this Result<T, E> result, Func<T, Result<K, E>> func)
	{
		return result.Check(func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T> TapIf<T>(this Result<T> result, bool condition, Func<T, Result> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T> TapIf<T, K>(this Result<T> result, bool condition, Func<T, Result<K>> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T, E> TapIf<T, K, E>(this Result<T, E> result, bool condition, Func<T, Result<K, E>> func)
	{
		return result.CheckIf(condition, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T> TapIf<T>(this Result<T> result, Func<T, bool> predicate, Func<T, Result> func)
	{
		return result.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T> TapIf<T, K>(this Result<T> result, Func<T, bool> predicate, Func<T, Result<K>> func)
	{
		return result.CheckIf(predicate, func);
	}

	[Obsolete("Use CheckIf() instead.")]
	public static Result<T, E> TapIf<T, K, E>(this Result<T, E> result, Func<T, bool> predicate, Func<T, Result<K, E>> func)
	{
		return result.CheckIf(predicate, func);
	}
}
