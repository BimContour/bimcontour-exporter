using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ENotNull] object argument, [_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
