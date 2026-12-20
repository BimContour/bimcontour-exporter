using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ENotNull] object? argument, [_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
