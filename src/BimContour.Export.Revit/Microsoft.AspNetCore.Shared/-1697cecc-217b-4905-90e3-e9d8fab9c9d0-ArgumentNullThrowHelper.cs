using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ENotNull] object argument, [_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ENotNull] string argument, [_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ECallerArgumentExpression("argument")] string paramName = null)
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

	[_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EDoesNotReturn]
	internal static void Throw(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
