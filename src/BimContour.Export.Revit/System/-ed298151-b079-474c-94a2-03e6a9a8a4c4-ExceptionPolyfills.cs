using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNull] object argument, [_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
