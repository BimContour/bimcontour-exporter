using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ENotNull] object? argument, [_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
