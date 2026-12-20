using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ENotNull] object argument, [_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
