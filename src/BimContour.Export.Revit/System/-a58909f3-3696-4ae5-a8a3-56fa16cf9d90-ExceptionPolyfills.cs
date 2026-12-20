using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ENotNull] object? argument, [_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
