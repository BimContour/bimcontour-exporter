using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ENotNull] object? argument, [_003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ENotNull] string? argument, [_003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ECallerArgumentExpression("argument")] string? paramName = null)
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

	[_003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
