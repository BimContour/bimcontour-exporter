using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ENotNull] object argument, [_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
