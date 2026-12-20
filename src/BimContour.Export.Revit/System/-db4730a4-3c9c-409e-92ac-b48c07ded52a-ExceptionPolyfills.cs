using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ENotNull] object? argument, [_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
