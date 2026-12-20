using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ENotNull] object? argument, [_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
