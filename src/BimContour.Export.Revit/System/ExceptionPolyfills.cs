using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class ExceptionPolyfills
{
		public static void ThrowIfNull([_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ENotNull] object argument, [CallerArgumentExpression("argument")] string paramName = null)
		{
			if (argument == null)
			{
				ThrowArgumentNullException(paramName);
			}
		}

		public static void ThrowIf([_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturnIf(true)] bool condition, object instance)
		{
			if (condition)
			{
				ThrowObjectDisposedException(instance);
			}
		}

		public static void ThrowIf([_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturnIf(true)] bool condition, Type type)
		{
			if (condition)
			{
				ThrowObjectDisposedException(type);
			}
		}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
