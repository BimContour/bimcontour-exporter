using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills
{


	public static void ThrowIfNull([_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ENotNull] object argument, [_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ECallerArgumentExpression("argument")] string paramName = null)
	{
		if (argument == null)
		{
			ThrowArgumentNullException(paramName);
		}
	}

	[_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	public static void ThrowIf([_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
