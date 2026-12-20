using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ENotNull] object argument, [_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
