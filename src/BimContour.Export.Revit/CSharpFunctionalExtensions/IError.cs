namespace CSharpFunctionalExtensions;

internal interface IError<out E>
{
	E Error { get; }
}
