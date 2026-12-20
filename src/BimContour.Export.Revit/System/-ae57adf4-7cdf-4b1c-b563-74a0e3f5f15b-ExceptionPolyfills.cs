using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ENotNull] object? argument, [_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
