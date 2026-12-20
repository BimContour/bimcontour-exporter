using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ENotNull] object argument, [_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
