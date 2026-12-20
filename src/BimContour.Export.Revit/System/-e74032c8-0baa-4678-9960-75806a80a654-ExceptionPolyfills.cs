using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ENotNull] object argument, [_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
