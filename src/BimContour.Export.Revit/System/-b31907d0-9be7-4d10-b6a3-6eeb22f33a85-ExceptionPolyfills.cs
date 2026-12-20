using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ENotNull] object? argument, [_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
