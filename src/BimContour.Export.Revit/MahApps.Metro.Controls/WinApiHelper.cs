using System;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using ControlzEx.Standard;

namespace MahApps.Metro.Controls;

internal static class WinApiHelper
{
	public static Size GetMonitorWorkSize(this Visual visual)
	{
		if (visual != null && PresentationSource.FromVisual(visual) is HwndSource { IsDisposed: false, RootVisual: not null } hwndSource && hwndSource.Handle != IntPtr.Zero)
		{
			IntPtr intPtr = NativeMethods.MonitorFromWindow(hwndSource.Handle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (intPtr != IntPtr.Zero)
			{
				MONITORINFO monitorInfoW = NativeMethods.GetMonitorInfoW(intPtr);
				return new Size(monitorInfoW.rcWork.Width, monitorInfoW.rcWork.Height);
			}
		}
		return default;
	}

	internal static string GetWindowText(this Window window)
	{
		if (window != null && PresentationSource.FromVisual(window) is HwndSource { IsDisposed: false, RootVisual: not null } hwndSource && hwndSource.Handle != IntPtr.Zero)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			NativeMethods.GetWindowText(hwndSource.Handle, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}
		return null;
	}

	internal static Rect GetWindowBoundingRectangle(this Window window)
	{
		Rect result = new Rect(0.0, 0.0, 0.0, 0.0);
		if (window != null && PresentationSource.FromVisual(window) is HwndSource { IsDisposed: false, RootVisual: not null } hwndSource && hwndSource.Handle != IntPtr.Zero)
		{
			RECT rECT = new RECT(0, 0, 0, 0);
			try
			{
				rECT = NativeMethods.GetWindowRect(hwndSource.Handle);
			}
			catch (Win32Exception)
			{
			}
			result = new Rect(rECT.Left, rECT.Top, rECT.Width, rECT.Height);
		}
		return result;
	}
}
