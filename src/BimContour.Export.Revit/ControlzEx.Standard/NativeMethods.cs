using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Text;
using System.Windows;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal static class NativeMethods
{
	public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

	[CLSCompliant(false)]
	public enum MapType : uint
	{
		MAPVK_VK_TO_VSC,
		MAPVK_VSC_TO_VK,
		MAPVK_VK_TO_CHAR,
		MAPVK_VSC_TO_VK_EX
	}

	[CLSCompliant(false)]
	public struct FLASHWINFO
	{
		public uint cbSize;

		public IntPtr hwnd;

		public FlashWindowFlag dwFlags;

		public uint uCount;

		public uint dwTimeout;
	}

	[CLSCompliant(false)]
	public enum FlashWindowFlag : uint
	{
		FLASHW_STOP = 0u,
		FLASHW_CAPTION = 1u,
		FLASHW_TRAY = 2u,
		FLASHW_ALL = 3u,
		FLASHW_TIMER = 4u,
		FLASHW_TIMERNOFG = 12u
	}

	[DllImport("user32.dll", EntryPoint = "AdjustWindowRectEx", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _AdjustWindowRectEx(ref RECT lpRect, WS dwStyle, [MarshalAs(UnmanagedType.Bool)] bool bMenu, WS_EX dwExStyle);

	[CLSCompliant(false)]
	public static RECT AdjustWindowRectEx(RECT lpRect, WS dwStyle, bool bMenu, WS_EX dwExStyle)
	{
		if (!_AdjustWindowRectEx(ref lpRect, dwStyle, bMenu, dwExStyle))
		{
			HRESULT.ThrowLastError();
		}
		return lpRect;
	}

	[DllImport("user32.dll", EntryPoint = "AllowSetForegroundWindow", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _AllowSetForegroundWindow(int dwProcessId);

	public static void AllowSetForegroundWindow()
	{
		int dwProcessId = -1;
		AllowSetForegroundWindow(dwProcessId);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void AllowSetForegroundWindow(int dwProcessId)
	{
		if (!_AllowSetForegroundWindow(dwProcessId))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("user32.dll", EntryPoint = "ChangeWindowMessageFilter", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _ChangeWindowMessageFilter(WM message, MSGFLT dwFlag);

	[DllImport("user32.dll", EntryPoint = "ChangeWindowMessageFilterEx", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _ChangeWindowMessageFilterEx(IntPtr hwnd, WM message, MSGFLT action, [Optional][In][Out] ref CHANGEFILTERSTRUCT pChangeFilterStruct);

	public static HRESULT ChangeWindowMessageFilterEx(IntPtr hwnd, WM message, MSGFLT action, out MSGFLTINFO filterInfo)
	{
		filterInfo = MSGFLTINFO.NONE;
		if (!Utility.IsOSVistaOrNewer)
		{
			return HRESULT.S_FALSE;
		}
		if (!Utility.IsOSWindows7OrNewer)
		{
			if (!_ChangeWindowMessageFilter(message, action))
			{
				return (HRESULT)Win32Error.GetLastError();
			}
			return HRESULT.S_OK;
		}
		CHANGEFILTERSTRUCT pChangeFilterStruct = new CHANGEFILTERSTRUCT
		{
			cbSize = (uint)Marshal.SizeOf(typeof(CHANGEFILTERSTRUCT))
		};
		if (!_ChangeWindowMessageFilterEx(hwnd, message, action, ref pChangeFilterStruct))
		{
			return (HRESULT)Win32Error.GetLastError();
		}
		filterInfo = pChangeFilterStruct.ExtStatus;
		return HRESULT.S_OK;
	}

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool ScreenToClient(IntPtr hWnd, ref POINT point);

	[DllImport("gdi32.dll")]
	public static extern CombineRgnResult CombineRgn(IntPtr hrgnDest, IntPtr hrgnSrc1, IntPtr hrgnSrc2, RGN fnCombineMode);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "CommandLineToArgvW")]
	private static extern IntPtr _CommandLineToArgvW([MarshalAs(UnmanagedType.LPWStr)] string cmdLine, out int numArgs);

	public static string[] CommandLineToArgvW(string cmdLine)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			int numArgs = 0;
			intPtr = _CommandLineToArgvW(cmdLine, out numArgs);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			string[] array = new string[numArgs];
			for (int i = 0; i < numArgs; i++)
			{
				IntPtr ptr = Marshal.ReadIntPtr(intPtr, i * Marshal.SizeOf(typeof(IntPtr)));
				array[i] = Marshal.PtrToStringUni(ptr);
			}
			return array;
		}
		finally
		{
			IntPtr intPtr2 = _LocalFree(intPtr);
		}
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection", SetLastError = true)]
	private static extern SafeHBITMAP _CreateDIBSection(SafeDC hdc, [In] ref BITMAPINFO bitmapInfo, int iUsage, out IntPtr ppvBits, IntPtr hSection, int dwOffset);

	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection", SetLastError = true)]
	private static extern SafeHBITMAP _CreateDIBSectionIntPtr(IntPtr hdc, [In] ref BITMAPINFO bitmapInfo, int iUsage, out IntPtr ppvBits, IntPtr hSection, int dwOffset);

	public static SafeHBITMAP CreateDIBSection(SafeDC hdc, ref BITMAPINFO bitmapInfo, out IntPtr ppvBits, IntPtr hSection, int dwOffset)
	{
		SafeHBITMAP safeHBITMAP = null;
		safeHBITMAP = ((hdc != null) ? _CreateDIBSection(hdc, ref bitmapInfo, 0, out ppvBits, hSection, dwOffset) : _CreateDIBSectionIntPtr(IntPtr.Zero, ref bitmapInfo, 0, out ppvBits, hSection, dwOffset));
		if (safeHBITMAP.IsInvalid)
		{
			HRESULT.ThrowLastError();
		}
		return safeHBITMAP;
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn", SetLastError = true)]
	private static extern IntPtr _CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

	public static IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse)
	{
		IntPtr intPtr = _CreateRoundRectRgn(nLeftRect, nTopRect, nRightRect, nBottomRect, nWidthEllipse, nHeightEllipse);
		if (IntPtr.Zero == intPtr)
		{
			throw new Win32Exception();
		}
		return intPtr;
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateRectRgn", SetLastError = true)]
	private static extern IntPtr _CreateRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr CreateRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect)
	{
		IntPtr intPtr = _CreateRectRgn(nLeftRect, nTopRect, nRightRect, nBottomRect);
		if (IntPtr.Zero == intPtr)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateRectRgnIndirect", SetLastError = true)]
	private static extern IntPtr _CreateRectRgnIndirect([In] ref RECT lprc);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr CreateRectRgnIndirect(RECT lprc)
	{
		IntPtr intPtr = _CreateRectRgnIndirect(ref lprc);
		if (IntPtr.Zero == intPtr)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("gdi32.dll")]
	public static extern IntPtr CreateSolidBrush(int crColor);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateWindowExW", SetLastError = true)]
	private static extern IntPtr _CreateWindowEx(WS_EX dwExStyle, [MarshalAs(UnmanagedType.LPWStr)] string lpClassName, [MarshalAs(UnmanagedType.LPWStr)] string lpWindowName, WS dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CLSCompliant(false)]
	public static IntPtr CreateWindowEx(WS_EX dwExStyle, string lpClassName, string lpWindowName, WS dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam)
	{
		IntPtr intPtr = _CreateWindowEx(dwExStyle, lpClassName, lpWindowName, dwStyle, x, y, nWidth, nHeight, hWndParent, hMenu, hInstance, lpParam);
		if (IntPtr.Zero == intPtr)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "DefWindowProcW")]
	public static extern IntPtr DefWindowProc(IntPtr hWnd, WM Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeleteObject(IntPtr hObject);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyIcon(IntPtr handle);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyWindow(IntPtr hwnd);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsWindow(IntPtr hwnd);

	[DllImport("dwmapi.dll", PreserveSig = false)]
	public static extern void DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS pMarInset);

	[DllImport("dwmapi.dll", EntryPoint = "DwmGetColorizationColor")]
	private static extern HRESULT _DwmGetColorizationColor(out uint pcrColorization, [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);

	[CLSCompliant(false)]
	public static bool DwmGetColorizationColor(out uint pcrColorization, out bool pfOpaqueBlend)
	{
		if (Utility.IsOSVistaOrNewer && IsThemeActive() && _DwmGetColorizationColor(out pcrColorization, out pfOpaqueBlend).Succeeded)
		{
			return true;
		}
		pcrColorization = 4278190080u;
		pfOpaqueBlend = true;
		return false;
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmGetCompositionTimingInfo")]
	private static extern HRESULT _DwmGetCompositionTimingInfo(IntPtr hwnd, ref DWM_TIMING_INFO pTimingInfo);

	[CLSCompliant(false)]
	public static DWM_TIMING_INFO? DwmGetCompositionTimingInfo(IntPtr hwnd)
	{
		if (!Utility.IsOSVistaOrNewer)
		{
			return null;
		}
		DWM_TIMING_INFO pTimingInfo = new DWM_TIMING_INFO
		{
			cbSize = Marshal.SizeOf(typeof(DWM_TIMING_INFO))
		};
		HRESULT hRESULT = _DwmGetCompositionTimingInfo(hwnd, ref pTimingInfo);
		if (hRESULT == HRESULT.E_PENDING)
		{
			return null;
		}
		hRESULT.ThrowIfFailed();
		return pTimingInfo;
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmIsCompositionEnabled", PreserveSig = false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _DwmIsCompositionEnabled();

	public static bool DwmIsCompositionEnabled()
	{
		if (!Utility.IsOSVistaOrNewer)
		{
			return false;
		}
		return _DwmIsCompositionEnabled();
	}

	[DllImport("dwmapi.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DwmDefWindowProc(IntPtr hwnd, WM msg, IntPtr wParam, IntPtr lParam, out IntPtr plResult);

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	private static extern void _DwmSetWindowAttribute(IntPtr hwnd, DWMWA dwAttribute, ref int pvAttribute, int cbAttribute);

	public static void DwmSetWindowAttributeFlip3DPolicy(IntPtr hwnd, DWMFLIP3D flip3dPolicy)
	{
		int pvAttribute = (int)flip3dPolicy;
		_DwmSetWindowAttribute(hwnd, DWMWA.FLIP3D_POLICY, ref pvAttribute, 4);
	}

	public static void DwmSetWindowAttributeDisallowPeek(IntPtr hwnd, bool disallowPeek)
	{
		int pvAttribute = (disallowPeek ? 1 : 0);
		_DwmSetWindowAttribute(hwnd, DWMWA.DISALLOW_PEEK, ref pvAttribute, 4);
	}

	[DllImport("user32.dll", EntryPoint = "EnableMenuItem")]
	private static extern int _EnableMenuItem(IntPtr hMenu, SC uIDEnableItem, MF uEnable);

	[CLSCompliant(false)]
	public static MF EnableMenuItem(IntPtr hMenu, SC uIDEnableItem, MF uEnable)
	{
		return (MF)_EnableMenuItem(hMenu, uIDEnableItem, uEnable);
	}

	[DllImport("user32.dll", EntryPoint = "RemoveMenu", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

	[CLSCompliant(false)]
	public static void RemoveMenu(IntPtr hMenu, SC uPosition, MF uFlags)
	{
		if (!_RemoveMenu(hMenu, (uint)uPosition, (uint)uFlags))
		{
			throw new Win32Exception();
		}
	}

	[DllImport("user32.dll", EntryPoint = "DrawMenuBar", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _DrawMenuBar(IntPtr hWnd);

	public static void DrawMenuBar(IntPtr hWnd)
	{
		if (!_DrawMenuBar(hWnd))
		{
			throw new Win32Exception();
		}
	}

	[DllImport("kernel32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FindClose(IntPtr handle);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern SafeFindHandle FindFirstFileW(string lpFileName, [In][Out][MarshalAs(UnmanagedType.LPStruct)] WIN32_FIND_DATAW lpFindFileData);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FindNextFileW(SafeFindHandle hndFindFile, [In][Out][MarshalAs(UnmanagedType.LPStruct)] WIN32_FIND_DATAW lpFindFileData);

	[DllImport("user32.dll", EntryPoint = "GetClientRect", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetClientRect(IntPtr hwnd, out RECT lpRect);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RECT GetClientRect(IntPtr hwnd)
	{
		if (!_GetClientRect(hwnd, out var lpRect))
		{
			HRESULT.ThrowLastError();
		}
		return lpRect;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetCursorPos", ExactSpelling = true, SetLastError = true)]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetCursorPos(out POINT lpPoint);

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SecurityCritical]
	public static POINT GetCursorPos()
	{
		if (!_GetCursorPos(out var lpPoint))
		{
			HRESULT.ThrowLastError();
		}
		return lpPoint;
	}

	[SecurityCritical]
	public static bool TryGetCursorPos(out POINT pt)
	{
		bool flag = _GetCursorPos(out pt);
		if (!flag)
		{
			pt.X = 0;
			pt.Y = 0;
		}
		return flag;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetPhysicalCursorPos", ExactSpelling = true, SetLastError = true)]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetPhysicalCursorPos(out POINT lpPoint);

	[SecurityCritical]
	public static POINT GetPhysicalCursorPos()
	{
		if (!_GetPhysicalCursorPos(out var lpPoint))
		{
			HRESULT.ThrowLastError();
		}
		return lpPoint;
	}

	public static bool TryGetRelativeMousePosition(IntPtr hWnd, out Point point)
	{
		POINT pt = default;
		bool flag = hWnd != IntPtr.Zero && TryGetPhysicalCursorPos(out pt);
		if (flag)
		{
			ScreenToClient(hWnd, ref pt);
			point = new Point(pt.X, pt.Y);
		}
		else
		{
			point = default;
		}
		return flag;
	}

	[SecurityCritical]
	public static bool TryGetPhysicalCursorPos(out POINT pt)
	{
		bool flag = _GetPhysicalCursorPos(out pt);
		if (!flag)
		{
			pt.X = 0;
			pt.Y = 0;
		}
		return flag;
	}

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "GetCurrentThemeName")]
	private static extern HRESULT _GetCurrentThemeName(StringBuilder pszThemeFileName, int dwMaxNameChars, StringBuilder pszColorBuff, int cchMaxColorChars, StringBuilder pszSizeBuff, int cchMaxSizeChars);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void GetCurrentThemeName(out string themeFileName, out string color, out string size)
	{
		StringBuilder stringBuilder = new StringBuilder(260);
		StringBuilder stringBuilder2 = new StringBuilder(260);
		StringBuilder stringBuilder3 = new StringBuilder(260);
		_GetCurrentThemeName(stringBuilder, stringBuilder.Capacity, stringBuilder2, stringBuilder2.Capacity, stringBuilder3, stringBuilder3.Capacity).ThrowIfFailed();
		themeFileName = stringBuilder.ToString();
		color = stringBuilder2.ToString();
		size = stringBuilder3.ToString();
	}

	[DllImport("uxtheme.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsThemeActive();

	[Obsolete("Use SafeDC.GetDC instead.", true)]
	public static void GetDC()
	{
	}

	[DllImport("gdi32.dll")]
	public static extern int GetDeviceCaps(SafeDC hdc, DeviceCap nIndex);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleFileName", SetLastError = true)]
	private static extern int _GetModuleFileName(IntPtr hModule, StringBuilder lpFilename, int nSize);

	public static string GetModuleFileName(IntPtr hModule)
	{
		StringBuilder stringBuilder = new StringBuilder(260);
		while (true)
		{
			int num = _GetModuleFileName(hModule, stringBuilder, stringBuilder.Capacity);
			if (num == 0)
			{
				HRESULT.ThrowLastError();
			}
			if (num != stringBuilder.Capacity)
			{
				break;
			}
			stringBuilder.EnsureCapacity(stringBuilder.Capacity * 2);
		}
		return stringBuilder.ToString();
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandleW", SetLastError = true)]
	private static extern IntPtr _GetModuleHandle([MarshalAs(UnmanagedType.LPWStr)] string lpModuleName);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetModuleHandle(string lpModuleName)
	{
		IntPtr intPtr = _GetModuleHandle(lpModuleName);
		if (intPtr == IntPtr.Zero)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetMonitorInfo", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetMonitorInfo([In] IntPtr hMonitor, ref MONITORINFO lpmi);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MONITORINFO GetMonitorInfo([In] IntPtr hMonitor)
	{
		MONITORINFO lpmi = new MONITORINFO
		{
			cbSize = Marshal.SizeOf(typeof(MONITORINFO))
		};
		if (!_GetMonitorInfo(hMonitor, ref lpmi))
		{
			HRESULT.ThrowLastError();
		}
		return lpmi;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW", ExactSpelling = true, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetMonitorInfoW([In] IntPtr hMonitor, ref MONITORINFO lpmi);

	public static MONITORINFO GetMonitorInfoW([In] IntPtr hMonitor)
	{
		MONITORINFO lpmi = new MONITORINFO
		{
			cbSize = Marshal.SizeOf(typeof(MONITORINFO))
		};
		if (!_GetMonitorInfoW(hMonitor, ref lpmi))
		{
			HRESULT.ThrowLastError();
		}
		return lpmi;
	}

	public static IntPtr GetTaskBarHandleForMonitor(IntPtr monitor)
	{
		IntPtr intPtr = FindWindow("Shell_TrayWnd", null);
		IntPtr intPtr2 = MonitorFromWindow(intPtr, MonitorOptions.MONITOR_DEFAULTTONEAREST);
		if (!object.Equals(monitor, intPtr2))
		{
			intPtr = FindWindow("Shell_SecondaryTrayWnd", null);
			intPtr2 = MonitorFromWindow(intPtr, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (!object.Equals(monitor, intPtr2))
			{
				return IntPtr.Zero;
			}
		}
		return intPtr;
	}

	[DllImport("gdi32.dll", EntryPoint = "GetStockObject", SetLastError = true)]
	private static extern IntPtr _GetStockObject(StockObject fnObject);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetStockObject(StockObject fnObject)
	{
		IntPtr intPtr = _GetStockObject(fnObject);
		if (intPtr == IntPtr.Zero)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("user32.dll")]
	public static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);

	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(SM nIndex);

	[DllImport("kernel32.dll")]
	[CLSCompliant(false)]
	public static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool EnumThreadWindows(uint dwThreadId, EnumWindowsProc lpfn, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindow(IntPtr hwnd, GW nCmd);

	[DllImport("user32.dll", EntryPoint = "GetWindowInfo", SetLastError = true)]
	private static extern bool _GetWindowInfo(IntPtr hWnd, ref WINDOWINFO pwi);

	public static WINDOWINFO GetWindowInfo(IntPtr hWnd)
	{
		WINDOWINFO pwi = new WINDOWINFO
		{
			cbSize = Marshal.SizeOf(typeof(WINDOWINFO))
		};
		if (!_GetWindowInfo(hWnd, ref pwi))
		{
			HRESULT.ThrowLastError();
		}
		return pwi;
	}

	[CLSCompliant(false)]
	public static WS GetWindowStyle(IntPtr hWnd)
	{
		return (WS)(int)GetWindowLongPtr(hWnd, GWL.STYLE);
	}

	[CLSCompliant(false)]
	public static WS_EX GetWindowStyleEx(IntPtr hWnd)
	{
		return (WS_EX)(int)GetWindowLongPtr(hWnd, GWL.EXSTYLE);
	}

	[CLSCompliant(false)]
	public static WS SetWindowStyle(IntPtr hWnd, WS dwNewLong)
	{
		return (WS)(int)SetWindowLongPtr(hWnd, GWL.STYLE, (IntPtr)(int)dwNewLong);
	}

	[CLSCompliant(false)]
	public static WS_EX SetWindowStyleEx(IntPtr hWnd, WS_EX dwNewLong)
	{
		return (WS_EX)(int)SetWindowLongPtr(hWnd, GWL.EXSTYLE, (IntPtr)(int)dwNewLong);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetWindowLongPtr(IntPtr hwnd, GWL nIndex)
	{
		IntPtr intPtr = ((8 == IntPtr.Size) ? GetWindowLongPtr64(hwnd, nIndex) : GetWindowLongPtr32(hwnd, nIndex));
		if (IntPtr.Zero == intPtr)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	public static IntPtr GetClassLong(IntPtr hWnd, GCLP nIndex)
	{
		if (IntPtr.Size == 4)
		{
			return new IntPtr(GetClassLong32(hWnd, nIndex));
		}
		return GetClassLong64(hWnd, nIndex);
	}

	[DllImport("user32.dll", EntryPoint = "GetClassLong")]
	private static extern uint GetClassLong32(IntPtr hWnd, GCLP nIndex);

	[DllImport("user32.dll", EntryPoint = "GetClassLongPtr")]
	private static extern IntPtr GetClassLong64(IntPtr hWnd, GCLP nIndex);

	public static IntPtr SetClassLong(IntPtr hWnd, GCLP nIndex, IntPtr value)
	{
		if (IntPtr.Size == 4)
		{
			return new IntPtr(SetClassLong32(hWnd, nIndex, value));
		}
		return SetClassLong64(hWnd, nIndex, value);
	}

	[DllImport("user32.dll", EntryPoint = "SetClassLong")]
	private static extern uint SetClassLong32(IntPtr hWnd, GCLP nIndex, IntPtr value);

	[DllImport("user32.dll", EntryPoint = "SetClassLongPtr")]
	private static extern IntPtr SetClassLong64(IntPtr hWnd, GCLP nIndex, IntPtr value);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetProp", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SetProp(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] string lpString, IntPtr hData);

	public static void SetProp(IntPtr hwnd, string lpString, IntPtr hData)
	{
		if (!_SetProp(hwnd, lpString, hData))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	[DllImport("uxtheme.dll", PreserveSig = false)]
	[CLSCompliant(false)]
	public static extern void SetWindowThemeAttribute([In] IntPtr hwnd, [In] WINDOWTHEMEATTRIBUTETYPE eAttribute, [In] ref WTA_OPTIONS pvAttribute, [In] uint cbAttribute);

	[DllImport("user32.dll", EntryPoint = "GetWindowLong", SetLastError = true)]
	private static extern IntPtr GetWindowLongPtr32(IntPtr hWnd, GWL nIndex);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtr", SetLastError = true)]
	private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, GWL nIndex);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowPlacement(IntPtr hwnd, [In][Out] WINDOWPLACEMENT lpwndpl);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static WINDOWPLACEMENT GetWindowPlacement(IntPtr hwnd)
	{
		WINDOWPLACEMENT wINDOWPLACEMENT = new WINDOWPLACEMENT();
		if (GetWindowPlacement(hwnd, wINDOWPLACEMENT))
		{
			return wINDOWPLACEMENT;
		}
		throw new Win32Exception();
	}

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetWindowPlacement(IntPtr hWnd, [In] WINDOWPLACEMENT lpwndpl);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RECT GetWindowRect(IntPtr hwnd)
	{
		if (!_GetWindowRect(hwnd, out var lpRect))
		{
			HRESULT.ThrowLastError();
		}
		return lpRect;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern int GetWindowTextLength(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern int GetWindowText(IntPtr hWnd, StringBuilder strText, int maxCount);

	[DllImport("gdiplus.dll")]
	public static extern Status GdipCreateBitmapFromStream(IStream stream, out IntPtr bitmap);

	[DllImport("gdiplus.dll")]
	public static extern Status GdipCreateHBITMAPFromBitmap(IntPtr bitmap, out IntPtr hbmReturn, int background);

	[DllImport("gdiplus.dll")]
	public static extern Status GdipCreateHICONFromBitmap(IntPtr bitmap, out IntPtr hbmReturn);

	[DllImport("gdiplus.dll")]
	public static extern Status GdipDisposeImage(IntPtr image);

	[DllImport("gdiplus.dll")]
	public static extern Status GdipImageForceValidation(IntPtr image);

	[DllImport("gdiplus.dll")]
	public static extern Status GdiplusStartup(out IntPtr token, StartupInput input, out StartupOutput output);

	[DllImport("gdiplus.dll")]
	public static extern Status GdiplusShutdown(IntPtr token);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsIconic(IntPtr hwnd);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsZoomed(IntPtr hwnd);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsWindowVisible(IntPtr hwnd);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree", SetLastError = true)]
	private static extern IntPtr _LocalFree(IntPtr hMem);

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	public static extern IntPtr MonitorFromWindow(IntPtr hwnd, MonitorOptions dwFlags);

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	public static extern IntPtr MonitorFromPoint(POINT pt, MonitorOptions dwFlags);

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	public static extern IntPtr MonitorFromRect([In] ref RECT lprc, MonitorOptions dwFlags);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[CLSCompliant(false)]
	public static extern IntPtr LoadImage(IntPtr hinst, IntPtr lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);

	[DllImport("user32.dll")]
	public static extern IntPtr GetFocus();

	[DllImport("user32.dll")]
	public static extern IntPtr SetFocus(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	[CLSCompliant(false)]
	public static extern int ToUnicode(uint virtualKey, uint scanCode, byte[] keyStates, [Out][MarshalAs(UnmanagedType.LPArray)] char[] chars, int charMaxCount, uint flags);

	[DllImport("user32.dll")]
	public static extern bool GetKeyboardState(byte[] lpKeyState);

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	public static extern uint MapVirtualKey(uint uCode, MapType uMapType);

	[DllImport("user32.dll", EntryPoint = "PostMessage", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _PostMessage(IntPtr hWnd, WM Msg, IntPtr wParam, IntPtr lParam);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void PostMessage(IntPtr hWnd, WM Msg, IntPtr wParam, IntPtr lParam)
	{
		if (!_PostMessage(hWnd, Msg, wParam, lParam))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("user32.dll", EntryPoint = "RegisterClassExW", SetLastError = true)]
	private static extern short _RegisterClassEx([In] ref WNDCLASSEX lpwcx);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static short RegisterClassEx(ref WNDCLASSEX lpwcx)
	{
		short num = _RegisterClassEx(ref lpwcx);
		if (num == 0)
		{
			HRESULT.ThrowLastError();
		}
		return num;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessage", SetLastError = true)]
	private static extern uint _RegisterWindowMessage([MarshalAs(UnmanagedType.LPWStr)] string lpString);

	public static WM RegisterWindowMessage(string lpString)
	{
		uint num = _RegisterWindowMessage(lpString);
		if (num == 0)
		{
			HRESULT.ThrowLastError();
		}
		return (WM)num;
	}

	[DllImport("user32.dll", EntryPoint = "SetActiveWindow", SetLastError = true)]
	private static extern IntPtr _SetActiveWindow(IntPtr hWnd);

	public static IntPtr SetActiveWindow(IntPtr hwnd)
	{
		Verify.IsNotDefault(hwnd, "hwnd");
		IntPtr intPtr = _SetActiveWindow(hwnd);
		if (intPtr == IntPtr.Zero && (HRESULT)Win32Error.GetLastError() != HRESULT.S_OK)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	public static IntPtr SetClassLongPtr(IntPtr hwnd, GCLP nIndex, IntPtr dwNewLong)
	{
		if (8 == IntPtr.Size)
		{
			return SetClassLongPtr64(hwnd, nIndex, dwNewLong);
		}
		return new IntPtr(SetClassLongPtr32(hwnd, nIndex, dwNewLong.ToInt32()));
	}

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FlashWindowEx(ref FLASHWINFO flashInfo);

	[DllImport("user32.dll", EntryPoint = "SetClassLong", SetLastError = true)]
	private static extern int SetClassLongPtr32(IntPtr hWnd, GCLP nIndex, int dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetClassLongPtr", SetLastError = true)]
	private static extern IntPtr SetClassLongPtr64(IntPtr hWnd, GCLP nIndex, IntPtr dwNewLong);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern ErrorModes SetErrorMode(ErrorModes newMode);

	[DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimiumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

	public static void SetProcessWorkingSetSize(IntPtr hProcess, int dwMinimumWorkingSetSize, int dwMaximumWorkingSetSize)
	{
		if (!_SetProcessWorkingSetSize(hProcess, new IntPtr(dwMinimumWorkingSetSize), new IntPtr(dwMaximumWorkingSetSize)))
		{
			throw new Win32Exception();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr SetWindowLongPtr(IntPtr hwnd, GWL nIndex, IntPtr dwNewLong)
	{
		if (8 == IntPtr.Size)
		{
			return SetWindowLongPtr64(hwnd, nIndex, dwNewLong);
		}
		return new IntPtr(SetWindowLongPtr32(hwnd, nIndex, dwNewLong.ToInt32()));
	}

	[DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)]
	private static extern int SetWindowLongPtr32(IntPtr hWnd, GWL nIndex, int dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", SetLastError = true)]
	private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, GWL nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetWindowRgn", SetLastError = true)]
	private static extern int _SetWindowRgn(IntPtr hWnd, IntPtr hRgn, [MarshalAs(UnmanagedType.Bool)] bool bRedraw);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw)
	{
		if (_SetWindowRgn(hWnd, hRgn, bRedraw) == 0)
		{
			throw new Win32Exception();
		}
	}

	[DllImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, SWP uFlags);

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CLSCompliant(false)]
	public static void SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, SWP uFlags)
	{
		if (!_SetWindowPos(hWnd, hWndInsertAfter, X, Y, cx, cy, uFlags))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("shell32.dll")]
	public static extern Win32Error SHFileOperation(ref SHFILEOPSTRUCT lpFileOp);

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SystemParametersInfo_String(SPI uiAction, int uiParam, [MarshalAs(UnmanagedType.LPWStr)] string pvParam, SPIF fWinIni);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SystemParametersInfoW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SystemParametersInfo_NONCLIENTMETRICS(SPI uiAction, int uiParam, [In][Out] ref NONCLIENTMETRICS pvParam, SPIF fWinIni);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SystemParametersInfoW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SystemParametersInfo_HIGHCONTRAST(SPI uiAction, int uiParam, [In][Out] ref HIGHCONTRAST pvParam, SPIF fWinIni);

	public static void SystemParametersInfo(SPI uiAction, int uiParam, string pvParam, SPIF fWinIni)
	{
		if (!_SystemParametersInfo_String(uiAction, uiParam, pvParam, fWinIni))
		{
			HRESULT.ThrowLastError();
		}
	}

	public static NONCLIENTMETRICS SystemParameterInfo_GetNONCLIENTMETRICS()
	{
		NONCLIENTMETRICS pvParam = (Utility.IsOSVistaOrNewer ? NONCLIENTMETRICS.VistaMetricsStruct : NONCLIENTMETRICS.XPMetricsStruct);
		if (!_SystemParametersInfo_NONCLIENTMETRICS(SPI.GETNONCLIENTMETRICS, pvParam.cbSize, ref pvParam, SPIF.None))
		{
			HRESULT.ThrowLastError();
		}
		return pvParam;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HIGHCONTRAST SystemParameterInfo_GetHIGHCONTRAST()
	{
		HIGHCONTRAST pvParam = new HIGHCONTRAST
		{
			cbSize = Marshal.SizeOf(typeof(HIGHCONTRAST))
		};
		if (!_SystemParametersInfo_HIGHCONTRAST(SPI.GETHIGHCONTRAST, pvParam.cbSize, ref pvParam, SPIF.None))
		{
			HRESULT.ThrowLastError();
		}
		return pvParam;
	}

	[DllImport("user32.dll")]
	[CLSCompliant(false)]
	public static extern uint TrackPopupMenuEx(IntPtr hmenu, uint fuFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);

	[DllImport("gdi32.dll", EntryPoint = "SelectObject", SetLastError = true)]
	private static extern IntPtr _SelectObject(SafeDC hdc, IntPtr hgdiobj);

	public static IntPtr SelectObject(SafeDC hdc, IntPtr hgdiobj)
	{
		IntPtr intPtr = _SelectObject(hdc, hgdiobj);
		if (intPtr == IntPtr.Zero)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("gdi32.dll", EntryPoint = "SelectObject", SetLastError = true)]
	private static extern IntPtr _SelectObjectSafeHBITMAP(SafeDC hdc, SafeHBITMAP hgdiobj);

	public static IntPtr SelectObject(SafeDC hdc, SafeHBITMAP hgdiobj)
	{
		IntPtr intPtr = _SelectObjectSafeHBITMAP(hdc, hgdiobj);
		if (intPtr == IntPtr.Zero)
		{
			HRESULT.ThrowLastError();
		}
		return intPtr;
	}

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int SendInput(int nInputs, ref INPUT pInputs, int cbSize);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr SendMessage(IntPtr hWnd, WM Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ShowWindow(IntPtr hwnd, SW nCmdShow);

	[DllImport("user32.dll", EntryPoint = "UnregisterClass", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _UnregisterClassAtom(IntPtr lpClassName, IntPtr hInstance);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "UnregisterClass", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _UnregisterClassName(string lpClassName, IntPtr hInstance);

	public static void UnregisterClass(short atom, IntPtr hinstance)
	{
		if (!_UnregisterClassAtom(new IntPtr(atom), hinstance))
		{
			HRESULT.ThrowLastError();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void UnregisterClass(string lpClassName, IntPtr hInstance)
	{
		if (!_UnregisterClassName(lpClassName, hInstance))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("user32.dll", EntryPoint = "UpdateLayeredWindow", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _UpdateLayeredWindow(IntPtr hwnd, SafeDC hdcDst, [In] ref POINT pptDst, [In] ref SIZE psize, SafeDC hdcSrc, [In] ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, ULW dwFlags);

	[DllImport("user32.dll", EntryPoint = "UpdateLayeredWindow", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _UpdateLayeredWindowIntPtr(IntPtr hwnd, IntPtr hdcDst, IntPtr pptDst, IntPtr psize, IntPtr hdcSrc, IntPtr pptSrc, int crKey, ref BLENDFUNCTION pblend, ULW dwFlags);

	public static void UpdateLayeredWindow(IntPtr hwnd, SafeDC hdcDst, ref POINT pptDst, ref SIZE psize, SafeDC hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, ULW dwFlags)
	{
		if (!_UpdateLayeredWindow(hwnd, hdcDst, ref pptDst, ref psize, hdcSrc, ref pptSrc, crKey, ref pblend, dwFlags))
		{
			HRESULT.ThrowLastError();
		}
	}

	public static void UpdateLayeredWindow(IntPtr hwnd, int crKey, ref BLENDFUNCTION pblend, ULW dwFlags)
	{
		if (!_UpdateLayeredWindowIntPtr(hwnd, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, crKey, ref pblend, dwFlags))
		{
			HRESULT.ThrowLastError();
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("shell32.dll", CallingConvention = CallingConvention.StdCall)]
	[CLSCompliant(false)]
	public static extern uint SHAppBarMessage(int dwMessage, ref APPBARDATA pData);

	[DllImport("dwmapi.dll", PreserveSig = false)]
	public static extern void DwmInvalidateIconicBitmaps(IntPtr hwnd);

	[DllImport("dwmapi.dll", PreserveSig = false)]
	public static extern void DwmSetIconicThumbnail(IntPtr hwnd, IntPtr hbmp, DWM_SIT dwSITFlags);

	[DllImport("dwmapi.dll", PreserveSig = false)]
	public static extern void DwmSetIconicLivePreviewBitmap(IntPtr hwnd, IntPtr hbmp, RefPOINT pptClient, DWM_SIT dwSITFlags);

	[DllImport("shell32.dll")]
	[CLSCompliant(false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool Shell_NotifyIcon(NIM dwMessage, [In] NOTIFYICONDATA lpdata);
}
