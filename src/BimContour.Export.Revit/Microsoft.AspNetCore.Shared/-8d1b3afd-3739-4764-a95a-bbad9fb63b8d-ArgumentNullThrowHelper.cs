using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EArgumentNullThrowHelper
{
	public static void ThrowIfNull([_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ENotNull] object? argument, [_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	public static void ThrowIfNullOrEmpty([_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ENotNull] string? argument, [_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ECallerArgumentExpression("argument")] string? paramName = null)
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

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentNullException(paramName);
	}
}
