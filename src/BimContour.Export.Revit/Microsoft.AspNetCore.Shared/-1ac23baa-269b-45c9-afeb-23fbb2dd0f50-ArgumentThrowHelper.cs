using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentThrowHelper
{
	public static void ThrowIfNullOrEmpty([_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNull] string? argument, [_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null || argument == string.Empty)
		{
			_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(argument, "argument");
			Throw(paramName);
		}
	}

	[_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentException("The value cannot be an empty string.", paramName);
	}

	public static void ThrowIfNullOrWhiteSpace([_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNull] string? argument, [_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(argument, "argument");
		if (string.IsNullOrWhiteSpace(argument))
		{
			ThrowNullOrWhiteSpaceException(paramName);
		}
	}

	[_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDoesNotReturn]
	internal static void ThrowNullOrWhiteSpaceException(string? paramName)
	{
		throw new ArgumentException("The value cannot be an empty or whitespace string.", paramName);
	}
}
