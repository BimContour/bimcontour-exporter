#define TRACE
using System;
using System.Diagnostics;

namespace ControlzEx.Standard;

internal static class MonitorHelper
{
	public static MONITORINFO GetMonitorInfoFromPoint()
	{
		if (TryGetMonitorInfoFromPoint(out var monitorInfo))
		{
			return monitorInfo;
		}
		return default;
	}

	public static bool TryGetMonitorInfoFromPoint(out MONITORINFO monitorInfo)
	{
		try
		{
			POINT cursorPos = NativeMethods.GetCursorPos();
			IntPtr intPtr = NativeMethods.MonitorFromPoint(cursorPos, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (intPtr != IntPtr.Zero)
			{
				monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
				return true;
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			Trace.TraceError("Could not get the monitor info with the current cursor position: {0}", ex);
		}
		monitorInfo = default;
		return false;
	}
}
