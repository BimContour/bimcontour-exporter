using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNull] object? argument, [_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNull] string? argument, [_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ECallerArgumentExpression("argument")] string? paramName = null)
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

	[_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
