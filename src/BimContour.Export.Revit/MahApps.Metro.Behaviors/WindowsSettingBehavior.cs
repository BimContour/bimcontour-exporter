#define TRACE
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using ControlzEx.Native;
using ControlzEx.Standard;
using MahApps.Metro.Controls;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class WindowsSettingBehavior : Behavior<MetroWindow>
{
	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.SourceInitialized += AssociatedObject_SourceInitialized;
	}

	protected override void OnDetaching()
	{
		CleanUp("from OnDetaching");
		base.OnDetaching();
	}

	private void AssociatedObject_SourceInitialized(object sender, EventArgs e)
	{
		LoadWindowState();
		MetroWindow metroWindow = AssociatedObject;
		if (metroWindow == null)
		{
			Trace.TraceError($"{this}: Can not attach to nested events, cause the AssociatedObject is null.");
			return;
		}
		metroWindow.StateChanged += AssociatedObject_StateChanged;
		metroWindow.Closing += AssociatedObject_Closing;
		metroWindow.Closed += AssociatedObject_Closed;
		Application.Current?.BeginInvoke((Application app) =>
		{
			if (app != null)
			{
				app.SessionEnding += CurrentApplicationSessionEnding;
			}
		});
	}

	private void AssociatedObject_Closing(object sender, CancelEventArgs e)
	{
		SaveWindowState();
	}

	private void AssociatedObject_Closed(object sender, EventArgs e)
	{
		CleanUp("from AssociatedObject closed event");
	}

	private void CurrentApplicationSessionEnding(object sender, SessionEndingCancelEventArgs e)
	{
		SaveWindowState();
	}

	private void AssociatedObject_StateChanged(object sender, EventArgs e)
	{
		MetroWindow metroWindow = AssociatedObject;
		if (metroWindow != null && metroWindow.WindowState == WindowState.Minimized)
		{
			SaveWindowState();
		}
	}

	private void CleanUp(string fromWhere)
	{
		MetroWindow metroWindow = AssociatedObject;
		if (metroWindow == null)
		{
			Trace.TraceWarning($"{this}: Can not clean up {fromWhere}, cause the AssociatedObject is null. This can maybe happen if this Behavior was already detached.");
			return;
		}
		metroWindow.StateChanged -= AssociatedObject_StateChanged;
		metroWindow.Closing -= AssociatedObject_Closing;
		metroWindow.Closed -= AssociatedObject_Closed;
		metroWindow.SourceInitialized -= AssociatedObject_SourceInitialized;
		Application.Current?.BeginInvoke((Application app) =>
		{
			if (app != null)
			{
				app.SessionEnding -= CurrentApplicationSessionEnding;
			}
		});
	}

	private void LoadWindowState()
	{
		MetroWindow metroWindow = AssociatedObject;
		if (metroWindow == null)
		{
			return;
		}
		IWindowPlacementSettings windowPlacementSettings = metroWindow.GetWindowPlacementSettings();
		if (windowPlacementSettings == null || !metroWindow.SaveWindowPosition)
		{
			return;
		}
		try
		{
			windowPlacementSettings.Reload();
		}
		catch (Exception arg)
		{
			Trace.TraceError($"{this}: The settings could not be reloaded! {arg}");
			return;
		}
		if (windowPlacementSettings.Placement == null || windowPlacementSettings.Placement.normalPosition.IsEmpty)
		{
			return;
		}
		try
		{
			WINDOWPLACEMENT placement = windowPlacementSettings.Placement;
			placement.flags = 0;
			placement.showCmd = ((placement.showCmd == SW.SHOWMINIMIZED) ? SW.SHOWNORMAL : placement.showCmd);
			metroWindow.Left = placement.normalPosition.Left;
			metroWindow.Top = placement.normalPosition.Top;
			IntPtr handle = new WindowInteropHelper(metroWindow).Handle;
			if (!NativeMethods.SetWindowPlacement(handle, placement))
			{
				Trace.TraceWarning($"{this}: The WINDOWPLACEMENT {placement} could not be set by SetWindowPlacement.");
			}
		}
		catch (Exception innerException)
		{
			throw new MahAppsException("Failed to set the window state from the settings file", innerException);
		}
	}

	private void SaveWindowState()
	{
		MetroWindow metroWindow = AssociatedObject;
		if (metroWindow == null)
		{
			return;
		}
		IWindowPlacementSettings windowPlacementSettings = metroWindow.GetWindowPlacementSettings();
		if (windowPlacementSettings == null || !metroWindow.SaveWindowPosition)
		{
			return;
		}
		IntPtr handle = new WindowInteropHelper(metroWindow).Handle;
		WINDOWPLACEMENT windowPlacement = NativeMethods.GetWindowPlacement(handle);
		if (windowPlacement.showCmd != SW.HIDE && windowPlacement.length > 0)
		{
			if (windowPlacement.showCmd == SW.SHOWNORMAL && UnsafeNativeMethods.GetWindowRect(handle, out var lpRect))
			{
				IntPtr intPtr = NativeMethods.MonitorFromWindow(handle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
				if (intPtr != IntPtr.Zero)
				{
					MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
					lpRect.Offset(monitorInfo.rcMonitor.Left - monitorInfo.rcWork.Left, monitorInfo.rcMonitor.Top - monitorInfo.rcWork.Top);
				}
				windowPlacement.normalPosition = lpRect;
			}
			if (!windowPlacement.normalPosition.IsEmpty)
			{
				windowPlacementSettings.Placement = windowPlacement;
			}
		}
		try
		{
			windowPlacementSettings.Save();
		}
		catch (Exception arg)
		{
			Trace.TraceError($"{this}: The settings could not be saved! {arg}");
		}
	}
}
