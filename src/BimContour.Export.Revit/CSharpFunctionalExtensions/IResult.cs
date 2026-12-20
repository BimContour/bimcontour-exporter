namespace CSharpFunctionalExtensions;

internal interface IResult
{
	bool IsFailure { get; }

	bool IsSuccess { get; }
}
internal interface IResult<out T, out E> : IResult, IValue<T>, IError<E>
{
}
internal interface IResult<out T> : IResult<T, string>, IResult, IValue<T>, IError<string>
{
}
