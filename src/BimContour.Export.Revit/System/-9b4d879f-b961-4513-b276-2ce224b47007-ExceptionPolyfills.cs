using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ENotNull] object? argument, [_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
