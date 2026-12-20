using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using CSharpFunctionalExtensions.Internal;

namespace CSharpFunctionalExtensions;

[Serializable]
internal struct Result : IResult, ISerializable
{
	internal static class Messages
	{
		public static readonly string ErrorIsInaccessibleForSuccess = "You attempted to access the Error property for a successful result. A successful result has no Error.";

		public static readonly string ErrorObjectIsNotProvidedForFailure = "You attempted to create a failure result, which must have an error, but a null error object (or empty string) was passed to the constructor.";

		public static readonly string ErrorObjectIsProvidedForSuccess = "You attempted to create a success result, which cannot have an error, but a non-null error object was passed to the constructor.";

		public static readonly string ConvertFailureExceptionOnSuccess = "ConvertFailure failed because the Result is in a success state.";

		public static string ValueIsInaccessibleForFailure(string error)
		{
			return "You attempted to access the Value property for a failed result. A failed result has no Value. The error was: " + error;
		}
	}

	public static string ErrorMessagesSeparator = ", ";

	public static bool DefaultConfigureAwait = false;

	private static readonly Func<Exception, string> DefaultTryErrorHandler = (Exception exc) => exc.Message;

	private readonly string _error;

	public bool IsFailure { get; }

	public bool IsSuccess => !IsFailure;

	public string Error => ResultCommonLogic.GetErrorWithSuccessGuard(IsFailure, _error);

	public static Result Combine(IEnumerable<Result> results, string errorMessagesSeparator = null)
	{
		List<Result> list = results.Where((Result x) => x.IsFailure).ToList();
		if (list.Count == 0)
		{
			return Success();
		}
		string error = string.Join(errorMessagesSeparator ?? ErrorMessagesSeparator, AggregateMessages(list.Select((Result x) => x.Error)));
		return Failure(error);
	}

	public static Result Combine<T>(IEnumerable<Result<T>> results, string errorMessagesSeparator = null)
	{
		IEnumerable<Result> results2 = results.Select((Func<Result<T>, Result>)((Result<T> result) => result));
		return Combine(results2, errorMessagesSeparator);
	}

	public static Result<bool, E> Combine<T, E>(IEnumerable<Result<T, E>> results, Func<IEnumerable<E>, E> composerError)
	{
		List<Result<T, E>> list = results.Where((Result<T, E> x) => x.IsFailure).ToList();
		if (list.Count == 0)
		{
			return Success<bool, E>(value: true);
		}
		E error = composerError(list.Select((Result<T, E> x) => x.Error));
		return Failure<bool, E>(error);
	}

	public static Result<bool, E> Combine<T, E>(IEnumerable<Result<T, E>> results) where E : ICombine
	{
		return Combine(results, (IEnumerable<E> errors) => errors.Aggregate((E x, E y) => (E)x.Combine(y)));
	}

	public static Result Combine(params Result[] results)
	{
		return Combine(results, ErrorMessagesSeparator);
	}

	public static Result Combine<T>(params Result<T>[] results)
	{
		return Combine(results, ErrorMessagesSeparator);
	}

	public static Result<bool, E> Combine<T, E>(params Result<T, E>[] results) where E : ICombine
	{
		return Combine(results, (IEnumerable<E> errors) => errors.Aggregate((E x, E y) => (E)x.Combine(y)));
	}

	public static Result Combine(string errorMessagesSeparator, params Result[] results)
	{
		return Combine(results, errorMessagesSeparator);
	}

	public static Result Combine<T>(string errorMessagesSeparator, params Result<T>[] results)
	{
		return Combine(results, errorMessagesSeparator);
	}

	public static Result<bool, E> Combine<T, E>(Func<IEnumerable<E>, E> composerError, params Result<T, E>[] results)
	{
		return Combine(results, composerError);
	}

	private static IEnumerable<string> AggregateMessages(IEnumerable<string> messages)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string message in messages)
		{
			if (!dictionary.ContainsKey(message))
			{
				dictionary.Add(message, 0);
			}
			dictionary[message]++;
		}
		return dictionary.Select((KeyValuePair<string, int> x) => (x.Value == 1) ? x.Key : $"{x.Key} ({x.Value}×)");
	}

	public Result<K> ConvertFailure<K>()
	{
		if (IsSuccess)
		{
			throw new InvalidOperationException(Messages.ConvertFailureExceptionOnSuccess);
		}
		return Failure<K>(Error);
	}

	public static Result Failure(string error)
	{
		return new Result(isFailure: true, error);
	}

	public static Result<T> Failure<T>(string error)
	{
		return new Result<T>(isFailure: true, error, default);
	}

	public static Result<T, E> Failure<T, E>(E error)
	{
		return new Result<T, E>(isFailure: true, error, default);
	}

	public static Result FailureIf(bool isFailure, string error)
	{
		return SuccessIf(!isFailure, error);
	}

	public static Result FailureIf(Func<bool> failurePredicate, string error)
	{
		return SuccessIf(!failurePredicate(), error);
	}

	public static async Task<Result> FailureIf(Func<Task<bool>> failurePredicate, string error)
	{
		return SuccessIf(!(await failurePredicate().DefaultAwait()), error);
	}

	public static Result<T> FailureIf<T>(bool isFailure, T value, string error)
	{
		return SuccessIf(!isFailure, value, error);
	}

	public static Result<T> FailureIf<T>(Func<bool> failurePredicate, T value, string error)
	{
		return SuccessIf(!failurePredicate(), value, error);
	}

	public static async Task<Result<T>> FailureIf<T>(Func<Task<bool>> failurePredicate, T value, string error)
	{
		return SuccessIf(!(await failurePredicate().DefaultAwait()), value, error);
	}

	public static Result<T, E> FailureIf<T, E>(bool isFailure, T value, E error)
	{
		return SuccessIf(!isFailure, value, error);
	}

	public static Result<T, E> FailureIf<T, E>(Func<bool> failurePredicate, T value, E error)
	{
		return SuccessIf(!failurePredicate(), value, error);
	}

	public static async Task<Result<T, E>> FailureIf<T, E>(Func<Task<bool>> failurePredicate, T value, E error)
	{
		return SuccessIf(!(await failurePredicate().DefaultAwait()), value, error);
	}

	public static Result FirstFailureOrSuccess(params Result[] results)
	{
		for (int i = 0; i < results.Length; i++)
		{
			Result result = results[i];
			if (result.IsFailure)
			{
				return result;
			}
		}
		return Success();
	}

	public static Result Success()
	{
		return new Result(isFailure: false, null);
	}

	public static Result<T> Success<T>(T value)
	{
		return new Result<T>(isFailure: false, null, value);
	}

	public static Result<T, E> Success<T, E>(T value)
	{
		return new Result<T, E>(isFailure: false, default, value);
	}

	public static Result SuccessIf(bool isSuccess, string error)
	{
		return isSuccess ? Success() : Failure(error);
	}

	public static Result SuccessIf(Func<bool> predicate, string error)
	{
		return SuccessIf(predicate(), error);
	}

	public static async Task<Result> SuccessIf(Func<Task<bool>> predicate, string error)
	{
		return SuccessIf(await predicate().DefaultAwait(), error);
	}

	public static Result<T> SuccessIf<T>(bool isSuccess, T value, string error)
	{
		return isSuccess ? Success(value) : Failure<T>(error);
	}

	public static Result<T> SuccessIf<T>(Func<bool> predicate, T value, string error)
	{
		return SuccessIf(predicate(), value, error);
	}

	public static async Task<Result<T>> SuccessIf<T>(Func<Task<bool>> predicate, T value, string error)
	{
		return SuccessIf(await predicate().DefaultAwait(), value, error);
	}

	public static Result<T, E> SuccessIf<T, E>(bool isSuccess, T value, E error)
	{
		return isSuccess ? Success<T, E>(value) : Failure<T, E>(error);
	}

	public static Result<T, E> SuccessIf<T, E>(Func<bool> predicate, T value, E error)
	{
		return SuccessIf(predicate(), value, error);
	}

	public static async Task<Result<T, E>> SuccessIf<T, E>(Func<Task<bool>> predicate, T value, E error)
	{
		return SuccessIf(await predicate().DefaultAwait(), value, error);
	}

	public override string ToString()
	{
		return IsSuccess ? "Success" : ("Failure(" + Error + ")");
	}

	public static Result Try(Action action, Func<Exception, string> errorHandler = null)
	{
		errorHandler = errorHandler ?? DefaultTryErrorHandler;
		try
		{
			action();
			return Success();
		}
		catch (Exception arg)
		{
			string error = errorHandler(arg);
			return Failure(error);
		}
	}

	public static async Task<Result> Try(Func<Task> action, Func<Exception, string> errorHandler = null)
	{
		errorHandler = errorHandler ?? DefaultTryErrorHandler;
		try
		{
			await action().DefaultAwait();
			return Success();
		}
		catch (Exception arg)
		{
			string message = errorHandler(arg);
			return Failure(message);
		}
	}

	public static Result<T> Try<T>(Func<T> func, Func<Exception, string> errorHandler = null)
	{
		errorHandler = errorHandler ?? DefaultTryErrorHandler;
		try
		{
			return Success(func());
		}
		catch (Exception arg)
		{
			string error = errorHandler(arg);
			return Failure<T>(error);
		}
	}

	public static async Task<Result<T>> Try<T>(Func<Task<T>> func, Func<Exception, string> errorHandler = null)
	{
		errorHandler = errorHandler ?? DefaultTryErrorHandler;
		try
		{
			return Success(await func().DefaultAwait());
		}
		catch (Exception arg)
		{
			string message = errorHandler(arg);
			return Failure<T>(message);
		}
	}

	public static Result<T, E> Try<T, E>(Func<T> func, Func<Exception, E> errorHandler)
	{
		try
		{
			return Success<T, E>(func());
		}
		catch (Exception arg)
		{
			E error = errorHandler(arg);
			return Failure<T, E>(error);
		}
	}

	public static async Task<Result<T, E>> Try<T, E>(Func<Task<T>> func, Func<Exception, E> errorHandler)
	{
		try
		{
			return Success<T, E>(await func().DefaultAwait());
		}
		catch (Exception ex)
		{
			Exception exc = ex;
			E error = errorHandler(exc);
			return Failure<T, E>(error);
		}
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result Create(bool isSuccess, string error)
	{
		return SuccessIf(isSuccess, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result Create(Func<bool> predicate, string error)
	{
		return SuccessIf(predicate, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Task<Result> Create(Func<Task<bool>> predicate, string error)
	{
		return SuccessIf(predicate, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result<T> Create<T>(bool isSuccess, T value, string error)
	{
		return SuccessIf(isSuccess, value, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result<T> Create<T>(Func<bool> predicate, T value, string error)
	{
		return SuccessIf(predicate, value, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Task<Result<T>> Create<T>(Func<Task<bool>> predicate, T value, string error)
	{
		return SuccessIf(predicate, value, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result<T, E> Create<T, E>(bool isSuccess, T value, E error)
	{
		return SuccessIf(isSuccess, value, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Result<T, E> Create<T, E>(Func<bool> predicate, T value, E error)
	{
		return SuccessIf(predicate, value, error);
	}

	[Obsolete("Use SuccessIf() instead.")]
	public static Task<Result<T, E>> Create<T, E>(Func<Task<bool>> predicate, T value, E error)
	{
		return SuccessIf(predicate, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result CreateFailure(bool isFailure, string error)
	{
		return FailureIf(isFailure, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result CreateFailure(Func<bool> failurePredicate, string error)
	{
		return FailureIf(failurePredicate, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Task<Result> CreateFailure(Func<Task<bool>> failurePredicate, string error)
	{
		return FailureIf(failurePredicate, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result<T> CreateFailure<T>(bool isFailure, T value, string error)
	{
		return FailureIf(isFailure, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result<T> CreateFailure<T>(Func<bool> failurePredicate, T value, string error)
	{
		return FailureIf(failurePredicate, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Task<Result<T>> CreateFailure<T>(Func<Task<bool>> failurePredicate, T value, string error)
	{
		return FailureIf(failurePredicate, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result<T, E> CreateFailure<T, E>(bool isFailure, T value, E error)
	{
		return FailureIf(isFailure, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Result<T, E> CreateFailure<T, E>(Func<bool> failurePredicate, T value, E error)
	{
		return FailureIf(failurePredicate, value, error);
	}

	[Obsolete("Use FailureIf() instead.")]
	public static Task<Result<T, E>> CreateFailure<T, E>(Func<Task<bool>> failurePredicate, T value, E error)
	{
		return FailureIf(failurePredicate, value, error);
	}

	[Obsolete("Use Failure() instead.")]
	public static Result Fail(string error)
	{
		return Failure(error);
	}

	[Obsolete("Use Failure() instead.")]
	public static Result<T> Fail<T>(string error)
	{
		return Failure<T>(error);
	}

	[Obsolete("Use Failure() instead.")]
	public static Result<T, E> Fail<T, E>(E error)
	{
		return Failure<T, E>(error);
	}

	[Obsolete("Use Success() instead.")]
	public static Result Ok()
	{
		return Success();
	}

	[Obsolete("Use Success() instead.")]
	public static Result<T> Ok<T>(T value)
	{
		return Success(value);
	}

	[Obsolete("Use Success() instead.")]
	public static Result<T, E> Ok<T, E>(T value)
	{
		return Success<T, E>(value);
	}

	private Result(bool isFailure, string error)
	{
		IsFailure = ResultCommonLogic.ErrorStateGuard(isFailure, error);
		_error = error;
	}

	private Result(SerializationInfo info, StreamingContext context)
	{
		SerializationValue<string> serializationValue = ResultCommonLogic.Deserialize(info);
		IsFailure = serializationValue.IsFailure;
		_error = serializationValue.Error;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		ResultCommonLogic.GetObjectData(this, info);
	}
}
[Serializable]
internal struct Result<T> : IResult<T>, IResult<T, string>, IResult, IValue<T>, IError<string>, ISerializable
{
	private readonly string _error;

	private readonly T _value;

	public bool IsFailure { get; }

	public bool IsSuccess => !IsFailure;

	public string Error => ResultCommonLogic.GetErrorWithSuccessGuard(IsFailure, _error);

	public T Value
	{
		get
		{
			if (!IsSuccess)
			{
				throw new ResultFailureException(Error);
			}
			return _value;
		}
	}

	public Result ConvertFailure()
	{
		if (IsSuccess)
		{
			throw new InvalidOperationException(Result.Messages.ConvertFailureExceptionOnSuccess);
		}
		return Result.Failure(Error);
	}

	public Result<K> ConvertFailure<K>()
	{
		if (IsSuccess)
		{
			throw new InvalidOperationException(Result.Messages.ConvertFailureExceptionOnSuccess);
		}
		return Result.Failure<K>(Error);
	}

	public override string ToString()
	{
		return IsSuccess ? $"Success({Value})" : ("Failure(" + Error + ")");
	}

	internal Result(bool isFailure, string error, T value)
	{
		IsFailure = ResultCommonLogic.ErrorStateGuard(isFailure, error);
		_error = error;
		_value = ((value is IResult<T> result) ? result.Value : value);
	}

	private Result(SerializationInfo info, StreamingContext context)
	{
		SerializationValue<string> serializationValue = ResultCommonLogic.Deserialize(info);
		IsFailure = serializationValue.IsFailure;
		_error = serializationValue.Error;
		_value = (IsFailure ? default(T) : ((T)info.GetValue("Value", typeof(T))));
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		ResultCommonLogic.GetObjectData(this, info, this);
	}

	public static implicit operator Result<T>(T value)
	{
		if (value is IResult<T> result)
		{
			string error = (result.IsFailure ? result.Error : null);
			T value2 = (result.IsSuccess ? result.Value : default(T));
			return new Result<T>(result.IsFailure, error, value2);
		}
		return Result.Success(value);
	}

	public static implicit operator Result(Result<T> result)
	{
		if (result.IsSuccess)
		{
			return Result.Success();
		}
		return Result.Failure(result.Error);
	}
}
[Serializable]
internal struct Result<T, E> : IResult<T, E>, IResult, IValue<T>, IError<E>, ISerializable
{
	private readonly E _error;

	private readonly T _value;

	public bool IsFailure { get; }

	public bool IsSuccess => !IsFailure;

	public E Error => ResultCommonLogic.GetErrorWithSuccessGuard(IsFailure, _error);

	public T Value
	{
		get
		{
			if (!IsSuccess)
			{
				throw new ResultFailureException<E>(Error);
			}
			return _value;
		}
	}

	public Result<K, E> ConvertFailure<K>()
	{
		if (IsSuccess)
		{
			throw new InvalidOperationException(Result.Messages.ConvertFailureExceptionOnSuccess);
		}
		return Result.Failure<K, E>(Error);
	}

	public override string ToString()
	{
		return IsSuccess ? $"Success({Value})" : $"Failure({Error})";
	}

	internal Result(bool isFailure, E error, T value)
	{
		IsFailure = ResultCommonLogic.ErrorStateGuard(isFailure, error);
		_error = error;
		_value = value;
	}

	private Result(SerializationInfo info, StreamingContext context)
	{
		SerializationValue<E> serializationValue = ResultCommonLogic.Deserialize<E>(info);
		IsFailure = serializationValue.IsFailure;
		_error = serializationValue.Error;
		_value = (IsFailure ? default(T) : ((T)info.GetValue("Value", typeof(T))));
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		ResultCommonLogic.GetObjectData(this, info, this);
	}

	public static implicit operator Result<T, E>(T value)
	{
		if (value is IResult<T, E> result)
		{
			E error = (result.IsFailure ? result.Error : default(E));
			T value2 = (result.IsSuccess ? result.Value : default(T));
			return new Result<T, E>(result.IsFailure, error, value2);
		}
		return Result.Success<T, E>(value);
	}

	public static implicit operator Result<T, E>(E error)
	{
		if (error is IResult<T, E> result)
		{
			E error2 = (result.IsFailure ? result.Error : default(E));
			T value = (result.IsSuccess ? result.Value : default(T));
			return new Result<T, E>(result.IsFailure, error2, value);
		}
		return Result.Failure<T, E>(error);
	}
}
