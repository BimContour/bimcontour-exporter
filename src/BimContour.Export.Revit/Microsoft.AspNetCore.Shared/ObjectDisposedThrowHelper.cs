using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AspNetCore.Shared;

internal static class ObjectDisposedThrowHelper
{
	public static void ThrowIf([_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EDoesNotReturnIf(true)] bool condition, object instance)
	{
		if (condition)
		{
			ThrowObjectDisposedException(instance);
		}
	}

	public static void ThrowIf([_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EDoesNotReturnIf(true)] bool condition, Type type)
	{
		if (condition)
		{
			ThrowObjectDisposedException(type);
		}
	}

	[_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(object instance)
	{
		throw new ObjectDisposedException(instance?.GetType().FullName);
	}

	[_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EDoesNotReturn]
	private static void ThrowObjectDisposedException(Type type)
	{
		throw new ObjectDisposedException(type?.FullName);
	}
}
