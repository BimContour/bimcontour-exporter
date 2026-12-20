using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

namespace MaterialDesignThemes.Wpf;

internal class Screen
{
	private static class NativeMethods
	{
		public delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lParam);

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 4)]
		public class MONITORINFOEX
		{
			internal int cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));

			internal RECT rcMonitor;

			internal RECT rcWork;

			internal int dwFlags;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			internal char[] szDevice = new char[32];
		}

		public struct RECT(Rect r)
		{
			public int left = (int)r.Left;

			public int top = (int)r.Top;

			public int right = (int)r.Right;

			public int bottom = (int)r.Bottom;
		}

		[StructLayout(LayoutKind.Sequential)]
		public class COMRECT
		{
			public int left;

			public int top;

			public int right;

			public int bottom;
		}

		public struct POINTSTRUCT(int x, int y)
		{
			public int x = x;

			public int y = y;
		}

		private const string User32 = "user32.dll";

		public static readonly HandleRef NullHandleRef = new HandleRef(null, IntPtr.Zero);

		public const int SM_CMONITORS = 80;

		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int GetSystemMetrics(int nIndex);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern bool GetMonitorInfo(HandleRef hmonitor, [In][Out] MONITORINFOEX info);

		[DllImport("user32.dll", ExactSpelling = true)]
		public static extern bool EnumDisplayMonitors(HandleRef hdc, COMRECT? rcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

		[DllImport("user32.dll", ExactSpelling = true)]
		public static extern IntPtr MonitorFromPoint(POINTSTRUCT pt, int flags);

		[DllImport("user32.dll", ExactSpelling = true)]
		public static extern IntPtr MonitorFromRect(ref RECT rect, int flags);
	}

	private class MonitorEnumCallback
	{
		public List<Screen> Screens { get; } = new List<Screen>();

		public virtual bool Callback(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lparam)
		{
			Screens.Add(new Screen(monitor));
			return true;
		}
	}

	private readonly IntPtr _hmonitor;

	private Rect _workingArea = Rect.Empty;

	private static readonly object _syncLock = new object();

	private static int _desktopChangedCount = -1;

	private int _currentDesktopChangedCount = -1;

	private const int PRIMARY_MONITOR = -1163005939;

	private const int MONITOR_DEFAULTTONEAREST = 2;

	private const int MONITORINFOF_PRIMARY = 1;

	private static readonly bool _multiMonitorSupport = NativeMethods.GetSystemMetrics(80) != 0;

	private static Screen[]? _screens;

	public static Screen[]? AllScreens
	{
		get
		{
			if (_screens == null)
			{
				if (_multiMonitorSupport)
				{
					MonitorEnumCallback monitorEnumCallback = new MonitorEnumCallback();
					NativeMethods.MonitorEnumProc lpfnEnum = monitorEnumCallback.Callback;
					NativeMethods.EnumDisplayMonitors(NativeMethods.NullHandleRef, null, lpfnEnum, IntPtr.Zero);
					if (monitorEnumCallback.Screens.Count > 0)
					{
						Screen[] array = new Screen[monitorEnumCallback.Screens.Count];
						monitorEnumCallback.Screens.CopyTo(array, 0);
						_screens = array;
					}
					else
					{
						_screens = new Screen[1]
						{
							new Screen((IntPtr)(-1163005939))
						};
					}
				}
				else
				{
					Screen primaryScreen = PrimaryScreen;
					if (primaryScreen != null)
					{
						_screens = new Screen[1] { primaryScreen };
					}
					else
					{
						_screens = null;
					}
				}
				SystemEvents.DisplaySettingsChanging += OnDisplaySettingsChanging;
			}
			return _screens;
		}
	}

	public Rect Bounds { get; }

	public string DeviceName { get; }

	public bool Primary { get; }

	public static Screen? PrimaryScreen
	{
		get
		{
			if (_multiMonitorSupport)
			{
				IEnumerable<Screen> allScreens = AllScreens;
				foreach (Screen item in allScreens ?? Enumerable.Empty<Screen>())
				{
					if (item.Primary)
					{
						return item;
					}
				}
				return null;
			}
			return new Screen((IntPtr)(-1163005939));
		}
	}

	public Rect WorkingArea
	{
		get
		{
			if (_currentDesktopChangedCount != DesktopChangedCount)
			{
				Interlocked.Exchange(ref _currentDesktopChangedCount, DesktopChangedCount);
				if (!_multiMonitorSupport || _hmonitor == (IntPtr)(-1163005939))
				{
					_workingArea = SystemParameters.WorkArea;
				}
				else
				{
					NativeMethods.MONITORINFOEX mONITORINFOEX = new NativeMethods.MONITORINFOEX();
					NativeMethods.GetMonitorInfo(new HandleRef(null, _hmonitor), mONITORINFOEX);
					_workingArea = new Rect(mONITORINFOEX.rcWork.left, mONITORINFOEX.rcWork.top, mONITORINFOEX.rcWork.right - mONITORINFOEX.rcWork.left, mONITORINFOEX.rcWork.bottom - mONITORINFOEX.rcWork.top);
				}
			}
			return _workingArea;
		}
	}

	private static int DesktopChangedCount
	{
		get
		{
			if (_desktopChangedCount == -1)
			{
				lock (_syncLock)
				{
					if (_desktopChangedCount == -1)
					{
						SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
						_desktopChangedCount = 0;
					}
				}
			}
			return _desktopChangedCount;
		}
	}

	private Screen(IntPtr monitor)
	{
		if (!_multiMonitorSupport || monitor == (IntPtr)(-1163005939))
		{
			Bounds = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
			Primary = true;
			DeviceName = "DISPLAY";
		}
		else
		{
			NativeMethods.MONITORINFOEX mONITORINFOEX = new NativeMethods.MONITORINFOEX();
			NativeMethods.GetMonitorInfo(new HandleRef(null, monitor), mONITORINFOEX);
			Bounds = new Rect(mONITORINFOEX.rcMonitor.left, mONITORINFOEX.rcMonitor.top, mONITORINFOEX.rcMonitor.right - mONITORINFOEX.rcMonitor.left, mONITORINFOEX.rcMonitor.bottom - mONITORINFOEX.rcMonitor.top);
			Primary = (mONITORINFOEX.dwFlags & 1) != 0;
			DeviceName = new string(mONITORINFOEX.szDevice);
			DeviceName = DeviceName.TrimEnd(default(char));
		}
		_hmonitor = monitor;
	}

	public override bool Equals(object? obj)
	{
		if (obj is Screen screen)
		{
			return _hmonitor == screen._hmonitor;
		}
		return false;
	}

	public static Screen FromPoint(Point point)
	{
		if (_multiMonitorSupport)
		{
			return new Screen(NativeMethods.MonitorFromPoint(new NativeMethods.POINTSTRUCT((int)point.X, (int)point.Y), 2));
		}
		return new Screen((IntPtr)(-1163005939));
	}

	public static Screen FromRect(Rect rect)
	{
		if (_multiMonitorSupport)
		{
			NativeMethods.RECT rect2 = new NativeMethods.RECT(rect);
			return new Screen(NativeMethods.MonitorFromRect(ref rect2, 2));
		}
		return new Screen((IntPtr)(-1163005939));
	}

	public static Rect GetWorkingArea(Point pt)
	{
		return FromPoint(pt).WorkingArea;
	}

	public static Rect GetWorkingArea(Rect rect)
	{
		return FromRect(rect).WorkingArea;
	}

	public static Rect GetBounds(Point pt)
	{
		return FromPoint(pt).Bounds;
	}

	public static Rect GetBounds(Rect rect)
	{
		return FromRect(rect).Bounds;
	}

	public override int GetHashCode()
	{
		return (int)_hmonitor;
	}

	private static void OnDisplaySettingsChanging(object? sender, EventArgs e)
	{
		SystemEvents.DisplaySettingsChanging -= OnDisplaySettingsChanging;
		_screens = null;
	}

	private static void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
	{
		if (e.Category == UserPreferenceCategory.Desktop)
		{
			Interlocked.Increment(ref _desktopChangedCount);
		}
	}

	public override string ToString()
	{
		return GetType().Name + "[Bounds=" + Bounds.ToString() + " WorkingArea=" + WorkingArea.ToString() + " Primary=" + Primary + " DeviceName=" + DeviceName;
	}
}
