using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ENotNull] object? argument, [_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
