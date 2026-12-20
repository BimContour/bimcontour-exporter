using System;

namespace CSharpFunctionalExtensions;

internal class ResultSuccessException : Exception
{
	internal ResultSuccessException()
		: base(Result.Messages.ErrorIsInaccessibleForSuccess)
	{
	}
}
