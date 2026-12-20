using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EObjectDisposedThrowHelper
{
	public static void ThrowIf([_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
