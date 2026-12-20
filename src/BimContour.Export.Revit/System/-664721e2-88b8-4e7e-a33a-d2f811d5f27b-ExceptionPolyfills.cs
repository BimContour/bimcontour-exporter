using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNull] object argument, [_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
