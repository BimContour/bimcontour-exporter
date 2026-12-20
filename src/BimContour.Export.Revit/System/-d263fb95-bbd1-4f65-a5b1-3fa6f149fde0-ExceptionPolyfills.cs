using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ENotNull] object? argument, [_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
