using System;
using System.Security;
using System.Security.Permissions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using ControlzEx.Internal;
using ControlzEx.Standard;

namespace ControlzEx.Windows.Shell;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal static class SystemCommands
{
	public static RoutedCommand CloseWindowCommand { get; private set; }

	public static RoutedCommand MaximizeWindowCommand { get; private set; }

	public static RoutedCommand MinimizeWindowCommand { get; private set; }

	public static RoutedCommand RestoreWindowCommand { get; private set; }

	public static RoutedCommand ShowSystemMenuCommand { get; private set; }

	static SystemCommands()
	{
		CloseWindowCommand = new RoutedCommand("CloseWindow", typeof(SystemCommands));
		MaximizeWindowCommand = new RoutedCommand("MaximizeWindow", typeof(SystemCommands));
		MinimizeWindowCommand = new RoutedCommand("MinimizeWindow", typeof(SystemCommands));
		RestoreWindowCommand = new RoutedCommand("RestoreWindow", typeof(SystemCommands));
		ShowSystemMenuCommand = new RoutedCommand("ShowSystemMenu", typeof(SystemCommands));
	}

	[SecurityCritical]
	private static void _PostSystemCommand(Window window, SC command)
	{
		IntPtr handle = new WindowInteropHelper(window).Handle;
		if (WindowHelper.IsWindowHandleValid(handle))
		{
			NativeMethods.PostMessage(handle, WM.SYSCOMMAND, new IntPtr((int)command), IntPtr.Zero);
		}
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void CloseWindow(Window window)
	{
		Verify.IsNotNull(window, "window");
		_PostSystemCommand(window, SC.CLOSE);
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void MaximizeWindow(Window window)
	{
		Verify.IsNotNull(window, "window");
		_PostSystemCommand(window, SC.MAXIMIZE);
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void MinimizeWindow(Window window)
	{
		Verify.IsNotNull(window, "window");
		_PostSystemCommand(window, SC.MINIMIZE);
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void RestoreWindow(Window window)
	{
		Verify.IsNotNull(window, "window");
		_PostSystemCommand(window, SC.RESTORE);
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void ShowSystemMenu(Window window, MouseButtonEventArgs e)
	{
		Point position = e.GetPosition(window);
		Point physicalScreenLocation = window.PointToScreen(position);
		e.Handled = true;
		ShowSystemMenuPhysicalCoordinates(window, physicalScreenLocation);
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static void ShowSystemMenu(Visual visual, Point elementPoint)
	{
		Verify.IsNotNull(visual, "visual");
		Point physicalScreenLocation = visual.PointToScreen(elementPoint);
		ShowSystemMenuPhysicalCoordinates(visual, physicalScreenLocation);
	}

	[SecuritySafeCritical]
	public static void ShowSystemMenuPhysicalCoordinates(Visual visual, Point physicalScreenLocation)
	{
		HwndSource source = (HwndSource)PresentationSource.FromVisual(visual);
		ShowSystemMenuPhysicalCoordinates(source, physicalScreenLocation);
	}

	[SecuritySafeCritical]
	public static void ShowSystemMenuPhysicalCoordinates(HwndSource source, Point physicalScreenLocation)
	{
		Verify.IsNotNull(source, "source");
		IntPtr handle = source.Handle;
		if (WindowHelper.IsWindowHandleValid(handle))
		{
			IntPtr systemMenu = NativeMethods.GetSystemMenu(handle, bRevert: false);
			int systemMetrics = NativeMethods.GetSystemMetrics(SM.MENUDROPALIGNMENT);
			uint num = NativeMethods.TrackPopupMenuEx(systemMenu, (uint)(0x100 | systemMetrics), (int)physicalScreenLocation.X, (int)physicalScreenLocation.Y, handle, IntPtr.Zero);
			if (num != 0)
			{
				NativeMethods.PostMessage(handle, WM.SYSCOMMAND, new IntPtr(num), IntPtr.Zero);
			}
		}
	}
}
