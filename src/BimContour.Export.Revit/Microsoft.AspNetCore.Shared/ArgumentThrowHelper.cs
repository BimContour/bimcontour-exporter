using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class ArgumentThrowHelper
{
	public static void ThrowIfNullOrEmpty([_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNull] string? argument, [_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null || argument == string.Empty)
		{
			ArgumentNullThrowHelper.ThrowIfNull(argument, "argument");
			Throw(paramName);
		}
	}

	[_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentException("The value cannot be an empty string.", paramName);
	}

	public static void ThrowIfNullOrWhiteSpace([_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNull] string? argument, [_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		ArgumentNullThrowHelper.ThrowIfNull(argument, "argument");
		if (string.IsNullOrWhiteSpace(argument))
		{
			ThrowNullOrWhiteSpaceException(paramName);
		}
	}

	[_003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EDoesNotReturn]
	internal static void ThrowNullOrWhiteSpaceException(string? paramName)
	{
		throw new ArgumentException("The value cannot be an empty or whitespace string.", paramName);
	}
}
