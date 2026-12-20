using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ENotNull] object argument, [_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
