using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003ENotNull] object argument, [_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
