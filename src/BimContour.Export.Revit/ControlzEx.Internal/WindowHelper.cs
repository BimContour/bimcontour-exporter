using System;
using ControlzEx.Standard;

namespace ControlzEx.Internal;

internal static class WindowHelper
{
	public static bool IsWindowHandleValid(IntPtr windowHandle)
	{
		if (windowHandle != IntPtr.Zero)
		{
			return NativeMethods.IsWindow(windowHandle);
		}
		return false;
	}
}
