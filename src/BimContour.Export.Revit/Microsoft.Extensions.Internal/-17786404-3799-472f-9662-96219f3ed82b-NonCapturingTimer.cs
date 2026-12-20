using System;
using System.Threading;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Internal;

internal static class _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ENonCapturingTimer
{
	public static Timer Create(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
	{
		_003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EArgumentNullThrowHelper.ThrowIfNull(callback, "callback");
		bool flag = false;
		try
		{
			if (!ExecutionContext.IsFlowSuppressed())
			{
				ExecutionContext.SuppressFlow();
				flag = true;
			}
			return new Timer(callback, state, dueTime, period);
		}
		finally
		{
			if (flag)
			{
				ExecutionContext.RestoreFlow();
			}
		}
	}
}
