namespace CSharpFunctionalExtensions;

internal interface IValue<out T>
{
	T Value { get; }
}
