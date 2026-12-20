using System;
using CSharpFunctionalExtensions;

namespace BimContourCore.Domain.Shared.CSharpFunctionals.Result.Extensions;

internal static class ResultExtensions
{
	public static Result<K, E> Bind<T, K, E>(this Result<T, E> result, Func<T, Result<K, E>> func)
	{
		if (result.IsFailure)
		{
			return CSharpFunctionalExtensions.Result.Failure<K, E>(result.Error);
		}
		return func(result.Value);
	}

	public static Result<K> Bind<T, K>(this Result<T> result, Func<T, Result<K>> func)
	{
		if (result.IsFailure)
		{
			return CSharpFunctionalExtensions.Result.Failure<K>(result.Error);
		}
		return func(result.Value);
	}

	public static Result<K> Bind<K>(this CSharpFunctionalExtensions.Result result, Func<Result<K>> func)
	{
		if (result.IsFailure)
		{
			return CSharpFunctionalExtensions.Result.Failure<K>(result.Error);
		}
		return func();
	}

	public static CSharpFunctionalExtensions.Result Bind<T>(this Result<T> result, Func<T, CSharpFunctionalExtensions.Result> func)
	{
		if (result.IsFailure)
		{
			return result;
		}
		return func(result.Value);
	}

	public static CSharpFunctionalExtensions.Result Bind(this CSharpFunctionalExtensions.Result result, Func<CSharpFunctionalExtensions.Result> func)
	{
		if (result.IsFailure)
		{
			return result;
		}
		return func();
	}
}
