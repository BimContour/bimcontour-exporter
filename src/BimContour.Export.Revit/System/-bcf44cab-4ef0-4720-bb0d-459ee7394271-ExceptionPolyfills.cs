using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ENotNull] object argument, [_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
