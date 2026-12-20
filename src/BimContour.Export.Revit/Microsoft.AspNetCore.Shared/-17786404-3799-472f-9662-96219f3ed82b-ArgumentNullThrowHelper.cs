using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ENotNull] object? argument, [_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ENotNull] string? argument, [_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
		else if (argument.Length == 0)
		{
			throw new ArgumentException("Must not be null or empty", paramName);
		}
	}

	[_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
