using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ENotNull] object argument, [_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ENotNull] string argument, [_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ECallerArgumentExpression("argument")] string paramName = null)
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

	[_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EDoesNotReturn]
	internal static void Throw(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
