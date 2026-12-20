using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ENotNull] object? argument, [_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
