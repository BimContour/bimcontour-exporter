using System;
using System.Threading;

namespace Microsoft.Extensions.Internal;

internal static class NonCapturingTimer
{
	public static Timer Create(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
	{
		_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EExceptionPolyfills.ThrowIfNull(callback, "callback");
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
