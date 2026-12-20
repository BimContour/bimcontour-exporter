using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ENotNull] object? argument, [_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
