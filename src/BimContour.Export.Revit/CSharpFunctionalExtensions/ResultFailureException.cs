using System;

namespace CSharpFunctionalExtensions;

internal class ResultFailureException : Exception
{
	public string Error { get; }

	internal ResultFailureException(string error)
		: base(Result.Messages.ValueIsInaccessibleForFailure(error))
	{
		Error = error;
	}
}
internal class ResultFailureException<E> : ResultFailureException
{
	public new E Error { get; }

	internal ResultFailureException(E error)
		: base(Result.Messages.ValueIsInaccessibleForFailure(error.ToString()))
	{
		Error = error;
	}
}
