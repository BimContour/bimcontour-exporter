using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class ArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNull] object? argument, [_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNull] string? argument, [_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ECallerArgumentExpression("argument")] string? paramName = null)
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

	[_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
