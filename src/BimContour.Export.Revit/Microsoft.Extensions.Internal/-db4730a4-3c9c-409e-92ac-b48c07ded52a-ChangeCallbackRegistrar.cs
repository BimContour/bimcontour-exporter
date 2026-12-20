using System;
using System.Threading;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Internal;

internal static class _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EChangeCallbackRegistrar
{
	internal static IDisposable UnsafeRegisterChangeCallback<T>(Action<object?> callback, object? state, CancellationToken token, Action<T> onFailure, T onFailureState)
	{
		bool flag = false;
		if (!ExecutionContext.IsFlowSuppressed())
		{
			ExecutionContext.SuppressFlow();
			flag = true;
		}
		try
		{
			return token.Register(callback, state);
		}
		catch (ObjectDisposedException)
		{
			onFailure(onFailureState);
		}
		finally
		{
			if (flag)
			{
				ExecutionContext.RestoreFlow();
			}
		}
		return _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EEmptyDisposable.Instance;
	}
}
