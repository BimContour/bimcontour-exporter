using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;

namespace MaterialDesignThemes.Wpf;

internal class PopupEx : Popup
{
	[Flags]
	internal enum SWP
	{
		ASYNCWINDOWPOS = 0x4000,
		DEFERERASE = 0x2000,
		DRAWFRAME = 0x20,
		FRAMECHANGED = DRAWFRAME,
		HIDEWINDOW = 0x80,
		NOACTIVATE = 0x10,
		NOCOPYBITS = 0x100,
		NOMOVE = 2,
		NOOWNERZORDER = 0x200,
		NOREDRAW = 8,
		NOREPOSITION = NOOWNERZORDER,
		NOSENDCHANGING = 0x400,
		NOSIZE = 1,
		NOZORDER = 4,
		SHOWWINDOW = 0x40,
		TOPMOST = NOACTIVATE | NOMOVE | NOOWNERZORDER | NOREDRAW | NOSENDCHANGING | NOSIZE
	}

	internal struct POINT
	{
		public int x;

		public int y;
	}

	internal struct SIZE
	{
		public int cx;

		public int cy;
	}

	internal struct RECT
	{
		private int _left;

		private int _top;

		private int _right;

		private int _bottom;

		public int Left
		{
			get
			{
				return _left;
			}
			set
			{
				_left = value;
			}
		}

		public int Right
		{
			get
			{
				return _right;
			}
			set
			{
				_right = value;
			}
		}

		public int Top
		{
			get
			{
				return _top;
			}
			set
			{
				_top = value;
			}
		}

		public int Bottom
		{
			get
			{
				return _bottom;
			}
			set
			{
				_bottom = value;
			}
		}

		public int Width => _right - _left;

		public int Height => _bottom - _top;

		public POINT Position => new POINT
		{
			x = _left,
			y = _top
		};

		public SIZE Size => new SIZE
		{
			cx = Width,
			cy = Height
		};

		public void Offset(int dx, int dy)
		{
			_left += dx;
			_top += dy;
			_right += dx;
			_bottom += dy;
		}

		public static RECT Union(RECT rect1, RECT rect2)
		{
			return new RECT
			{
				Left = Math.Min(rect1.Left, rect2.Left),
				Top = Math.Min(rect1.Top, rect2.Top),
				Right = Math.Max(rect1.Right, rect2.Right),
				Bottom = Math.Max(rect1.Bottom, rect2.Bottom)
			};
		}

		public override bool Equals(object? obj)
		{
			try
			{
				RECT rECT = (RECT)obj;
				return rECT._bottom == _bottom && rECT._left == _left && rECT._right == _right && rECT._top == _top;
			}
			catch (InvalidCastException)
			{
				return false;
			}
		}

		public override int GetHashCode()
		{
			return ((_left << 16) | LOWORD(_right)) ^ ((_top << 16) | LOWORD(_bottom));
		}
	}

	public static readonly DependencyProperty CloseOnMouseLeftButtonDownProperty = DependencyProperty.Register("CloseOnMouseLeftButtonDown", typeof(bool), typeof(PopupEx), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowTopMostProperty = DependencyProperty.Register("AllowTopMost", typeof(bool), typeof(PopupEx), new PropertyMetadata(true));

	private Window? _hostWindow;

	private bool? appliedTopMost;

	private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

	private static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

	private static readonly IntPtr HWND_TOP = new IntPtr(0);

	private static readonly IntPtr HWND_BOTTOM = new IntPtr(1);

	public bool CloseOnMouseLeftButtonDown
	{
		get
		{
			return (bool)GetValue(CloseOnMouseLeftButtonDownProperty);
		}
		set
		{
			SetValue(CloseOnMouseLeftButtonDownProperty, value);
		}
	}

	public bool AllowTopMost
	{
		get
		{
			return (bool)GetValue(AllowTopMostProperty);
		}
		set
		{
			SetValue(AllowTopMostProperty, value);
		}
	}

	public PopupEx()
	{
		Loaded += PopupEx_Loaded;
		Opened += PopupEx_Opened;
	}

	public void RefreshPosition()
	{
		double horizontalOffset = HorizontalOffset;
		SetCurrentValue(Popup.HorizontalOffsetProperty, horizontalOffset + 1.0);
		SetCurrentValue(Popup.HorizontalOffsetProperty, horizontalOffset);
	}

	private void PopupEx_Loaded(object? sender, RoutedEventArgs e)
	{
		if (PlacementTarget is FrameworkElement frameworkElement)
		{
			_hostWindow = Window.GetWindow(frameworkElement);
			if (_hostWindow != null)
			{
				_hostWindow.LocationChanged -= HostWindow_SizeOrLocationChanged;
				_hostWindow.LocationChanged += HostWindow_SizeOrLocationChanged;
				_hostWindow.SizeChanged -= HostWindow_SizeOrLocationChanged;
				_hostWindow.SizeChanged += HostWindow_SizeOrLocationChanged;
				frameworkElement.SizeChanged -= HostWindow_SizeOrLocationChanged;
				frameworkElement.SizeChanged += HostWindow_SizeOrLocationChanged;
				_hostWindow.StateChanged -= HostWindow_StateChanged;
				_hostWindow.StateChanged += HostWindow_StateChanged;
				_hostWindow.Activated -= HostWindow_Activated;
				_hostWindow.Activated += HostWindow_Activated;
				_hostWindow.Deactivated -= HostWindow_Deactivated;
				_hostWindow.Deactivated += HostWindow_Deactivated;
				Unloaded -= PopupEx_Unloaded;
				Unloaded += PopupEx_Unloaded;
			}
		}
	}

	private void PopupEx_Opened(object? sender, EventArgs e)
	{
		int topmostState;
		if (_hostWindow != null)
		{
			Window hostWindow = _hostWindow;
			if (hostWindow == null || !hostWindow.IsActive)
			{
				topmostState = ((_hostWindow?.Topmost ?? false) ? 1 : 0);
				goto IL_0031;
			}
		}
		topmostState = 1;
		goto IL_0031;
		IL_0031:
		SetTopmostState((byte)topmostState != 0);
	}

	private void HostWindow_Activated(object? sender, EventArgs e)
	{
		SetTopmostState(isTop: true);
	}

	private void HostWindow_Deactivated(object? sender, EventArgs e)
	{
		SetTopmostState(_hostWindow?.Topmost ?? false);
	}

	private void PopupEx_Unloaded(object? sender, RoutedEventArgs e)
	{
		if (PlacementTarget is FrameworkElement frameworkElement)
		{
			frameworkElement.SizeChanged -= HostWindow_SizeOrLocationChanged;
		}
		if (_hostWindow != null)
		{
			_hostWindow.LocationChanged -= HostWindow_SizeOrLocationChanged;
			_hostWindow.SizeChanged -= HostWindow_SizeOrLocationChanged;
			_hostWindow.StateChanged -= HostWindow_StateChanged;
			_hostWindow.Activated -= HostWindow_Activated;
			_hostWindow.Deactivated -= HostWindow_Deactivated;
		}
		Unloaded -= PopupEx_Unloaded;
		Opened -= PopupEx_Opened;
		_hostWindow = null;
	}

	private void HostWindow_StateChanged(object? sender, EventArgs e)
	{
		if (_hostWindow != null && _hostWindow.WindowState != WindowState.Minimized)
		{
			AdornedElementPlaceholder adornedElementPlaceholder = ((PlacementTarget is FrameworkElement frameworkElement) ? (frameworkElement.DataContext as AdornedElementPlaceholder) : null);
			if (adornedElementPlaceholder != null && adornedElementPlaceholder.AdornedElement != null)
			{
				PopupAnimation = PopupAnimation.None;
				IsOpen = false;
				object value = adornedElementPlaceholder.AdornedElement.GetValue(Validation.ErrorTemplateProperty);
				adornedElementPlaceholder.AdornedElement.SetValue(Validation.ErrorTemplateProperty, null);
				adornedElementPlaceholder.AdornedElement.SetValue(Validation.ErrorTemplateProperty, value);
			}
		}
	}

	private void HostWindow_SizeOrLocationChanged(object? sender, EventArgs e)
	{
		RefreshPosition();
	}

	private void SetTopmostState(bool isTop)
	{
		isTop &= AllowTopMost;
		if ((!appliedTopMost.HasValue || appliedTopMost != isTop) && Child != null && PresentationSource.FromVisual(Child) is HwndSource { Handle: var handle } && GetWindowRect(handle, out var lpRect))
		{
			int left = lpRect.Left;
			int top = lpRect.Top;
			int width = lpRect.Width;
			int height = lpRect.Height;
			if (isTop)
			{
				SetWindowPos(handle, HWND_TOPMOST, left, top, width, height, SWP.TOPMOST);
			}
			else
			{
				SetWindowPos(handle, HWND_BOTTOM, left, top, width, height, SWP.TOPMOST);
				SetWindowPos(handle, HWND_TOP, left, top, width, height, SWP.TOPMOST);
				SetWindowPos(handle, HWND_NOTOPMOST, left, top, width, height, SWP.TOPMOST);
			}
			appliedTopMost = isTop;
		}
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (CloseOnMouseLeftButtonDown)
		{
			IsOpen = false;
		}
	}

	internal static int LOWORD(int i)
	{
		return (short)(i & 0xFFFF);
	}

	[DllImport("user32.dll", SetLastError = true)]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, SWP uFlags);

	[SecurityCritical]
	private static bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, SWP uFlags)
	{
		if (!_SetWindowPos(hWnd, hWndInsertAfter, x, y, cx, cy, uFlags))
		{
			return false;
		}
		return true;
	}
}
