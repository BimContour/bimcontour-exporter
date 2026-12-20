#define TRACE
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using ControlzEx.Behaviors;
using ControlzEx.Internal;
using ControlzEx.Native;
using ControlzEx.Standard;

namespace ControlzEx.Controls;

[DebuggerDisplay("{Title}")]
internal partial class GlowWindow : Window
{
	private enum IDC_SIZE_CURSORS
	{
		SIZENWSE = 32642,
		SIZENESW,
		SIZEWE,
		SIZENS
	}

	private readonly Func<Point, RECT, HT> getHitTestValue;

	private readonly Func<RECT, double> getLeft;

	private readonly Func<RECT, double> getTop;

	private readonly Func<RECT, double> getWidth;

	private readonly Func<RECT, double> getHeight;

	private IntPtr windowHandle;

	private IntPtr ownerWindowHandle;

	private bool closing;

	private HwndSource hwndSource;

	private PropertyChangeNotifier resizeModeChangeNotifier;

	private readonly Window owner;

	private RECT lastUpdateCoreRect;

	public static readonly DependencyProperty ResizeBorderThicknessProperty;

	public bool IsGlowing { get; set; }

	public Storyboard OpacityStoryboard { get; set; }

	public Thickness ResizeBorderThickness
	{
		get
		{
			return (Thickness)GetValue(ResizeBorderThicknessProperty);
		}
		set
		{
			SetValue(ResizeBorderThicknessProperty, value);
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr LoadCursor(IntPtr hInstance, IDC_SIZE_CURSORS cursor);

	[DllImport("user32.dll")]
	private static extern IntPtr SetCursor(IntPtr cursor);

	static GlowWindow()
	{
		ResizeBorderThicknessProperty = DependencyProperty.Register("ResizeBorderThickness", typeof(Thickness), typeof(GlowWindow), new PropertyMetadata(WindowChromeBehavior.GetDefaultResizeBorderThickness(), OnResizeBorderThicknessChanged));
		Window.AllowsTransparencyProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(true));
		Control.BackgroundProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(Brushes.Transparent));
		Window.ResizeModeProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(ResizeMode.NoResize));
		Window.ShowActivatedProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(false));
		Window.ShowInTaskbarProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(false));
		UIElement.SnapsToDevicePixelsProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(true));
		Window.WindowStyleProperty.OverrideMetadata(typeof(GlowWindow), new FrameworkPropertyMetadata(WindowStyle.None));
	}

	public GlowWindow(Window owner, GlowWindowBehavior behavior, GlowDirection direction)
	{
		InitializeComponent();
		Title = $"GlowWindow_{direction}";
		Name = Title;
		Owner = owner;
		this.owner = owner;
		IsGlowing = true;
		Closing += (object sender, CancelEventArgs e) =>
		{
			e.Cancel = !closing;
		};
		glow.Direction = direction;
		Binding binding = new Binding
		{
			Path = new PropertyPath("ActualWidth"),
			Source = this,
			Mode = BindingMode.OneWay
		};
		glow.SetBinding(FrameworkElement.WidthProperty, binding);
		Binding binding2 = new Binding
		{
			Path = new PropertyPath("ActualHeight"),
			Source = this,
			Mode = BindingMode.OneWay
		};
		glow.SetBinding(FrameworkElement.HeightProperty, binding2);
		Binding binding3 = new Binding
		{
			Path = new PropertyPath(GlowWindowBehavior.GlowBrushProperty),
			Source = behavior,
			Mode = BindingMode.OneWay
		};
		glow.SetBinding(Glow.GlowBrushProperty, binding3);
		Binding binding4 = new Binding
		{
			Path = new PropertyPath(GlowWindowBehavior.NonActiveGlowBrushProperty),
			Source = behavior,
			Mode = BindingMode.OneWay
		};
		glow.SetBinding(Glow.NonActiveGlowBrushProperty, binding4);
		Binding binding5 = new Binding
		{
			Path = new PropertyPath(Control.BorderThicknessProperty),
			Source = owner,
			Mode = BindingMode.OneWay
		};
		glow.SetBinding(Control.BorderThicknessProperty, binding5);
		Binding binding6 = new Binding
		{
			Path = new PropertyPath(GlowWindowBehavior.ResizeBorderThicknessProperty),
			Source = behavior
		};
		SetBinding(ResizeBorderThicknessProperty, binding6);
		switch (direction)
		{
		case GlowDirection.Left:
			glow.HorizontalAlignment = HorizontalAlignment.Right;
			getLeft = (RECT rect) => (double)rect.Left - ResizeBorderThickness.Left + 1.0;
			getTop = (RECT rect) => (double)rect.Top - ResizeBorderThickness.Top / 2.0;
			getWidth = (RECT rect) => ResizeBorderThickness.Left;
			getHeight = (RECT rect) => (double)rect.Height + ResizeBorderThickness.Top;
			getHitTestValue = (Point p, RECT rect) => (!new Rect(0.0, 0.0, rect.Width, ResizeBorderThickness.Top * 2.0).Contains(p)) ? ((!new Rect(0.0, (double)rect.Height - ResizeBorderThickness.Bottom, rect.Width, ResizeBorderThickness.Bottom * 2.0).Contains(p)) ? HT.LEFT : HT.BOTTOMLEFT) : HT.TOPLEFT;
			break;
		case GlowDirection.Right:
			glow.HorizontalAlignment = HorizontalAlignment.Left;
			getLeft = (RECT rect) => rect.Right - 1;
			getTop = (RECT rect) => (double)rect.Top - ResizeBorderThickness.Top / 2.0;
			getWidth = (RECT rect) => ResizeBorderThickness.Right;
			getHeight = (RECT rect) => (double)rect.Height + ResizeBorderThickness.Top;
			getHitTestValue = (Point p, RECT rect) => (!new Rect(0.0, 0.0, rect.Width, ResizeBorderThickness.Top * 2.0).Contains(p)) ? ((!new Rect(0.0, (double)rect.Height - ResizeBorderThickness.Bottom, rect.Width, ResizeBorderThickness.Bottom * 2.0).Contains(p)) ? HT.RIGHT : HT.BOTTOMRIGHT) : HT.TOPRIGHT;
			break;
		case GlowDirection.Top:
			glow.VerticalAlignment = VerticalAlignment.Bottom;
			getLeft = (RECT rect) => (double)rect.Left - ResizeBorderThickness.Left / 2.0;
			getTop = (RECT rect) => (double)rect.Top - ResizeBorderThickness.Top + 1.0;
			getWidth = (RECT rect) => (double)rect.Width + ResizeBorderThickness.Left;
			getHeight = (RECT rect) => ResizeBorderThickness.Top;
			getHitTestValue = (Point p, RECT rect) => (!new Rect(0.0, 0.0, ResizeBorderThickness.Left * 2.0, rect.Height).Contains(p)) ? ((!new Rect((double)rect.Width - ResizeBorderThickness.Right, 0.0, ResizeBorderThickness.Right * 2.0, rect.Height).Contains(p)) ? HT.TOP : HT.TOPRIGHT) : HT.TOPLEFT;
			break;
		case GlowDirection.Bottom:
			glow.VerticalAlignment = VerticalAlignment.Top;
			getLeft = (RECT rect) => (double)rect.Left - ResizeBorderThickness.Left / 2.0;
			getTop = (RECT rect) => rect.Bottom - 1;
			getWidth = (RECT rect) => (double)rect.Width + ResizeBorderThickness.Left;
			getHeight = (RECT rect) => ResizeBorderThickness.Bottom;
			getHitTestValue = (Point p, RECT rect) => (!new Rect(0.0, 0.0, ResizeBorderThickness.Left * 2.0, rect.Height).Contains(p)) ? ((!new Rect((double)rect.Width - ResizeBorderThickness.Right, 0.0, ResizeBorderThickness.Right * 2.0, rect.Height).Contains(p)) ? HT.BOTTOM : HT.BOTTOMRIGHT) : HT.BOTTOMLEFT;
			break;
		}
		owner.Activated += OnOwnerActivated;
		owner.Deactivated += OnOwnerDeactivated;
		owner.IsVisibleChanged += OnOwnerIsVisibleChanged;
		owner.Closed += (object sender, EventArgs e) =>
		{
			InternalClose();
		};
	}

	private static void OnResizeBorderThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GlowWindow glowWindow = (GlowWindow)d;
		switch (glowWindow.glow.Direction)
		{
		case GlowDirection.Left:
		case GlowDirection.Right:
			glowWindow.glow.Padding = new Thickness(0.0, glowWindow.ResizeBorderThickness.Top / 4.0, 0.0, glowWindow.ResizeBorderThickness.Bottom / 4.0);
			break;
		case GlowDirection.Top:
		case GlowDirection.Bottom:
			glowWindow.glow.Padding = new Thickness(glowWindow.ResizeBorderThickness.Left / 4.0, 0.0, glowWindow.ResizeBorderThickness.Right / 4.0, 0.0);
			break;
		}
		glowWindow.Update();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		OpacityStoryboard = TryFindResource("ControlzEx.GlowWindow.OpacityStoryboard") as Storyboard;
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		hwndSource = (HwndSource)PresentationSource.FromVisual(this);
		if (hwndSource != null)
		{
			windowHandle = hwndSource.Handle;
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(owner);
			ownerWindowHandle = windowInteropHelper.Handle;
			if (windowInteropHelper.Owner != IntPtr.Zero)
			{
				NativeMethods.SetWindowLongPtr(windowHandle, GWL.HWNDPARENT, windowInteropHelper.Owner);
			}
			WS windowStyle = NativeMethods.GetWindowStyle(windowHandle);
			WS_EX windowStyleEx = NativeMethods.GetWindowStyleEx(windowHandle);
			windowStyle &= ~WS.CAPTION;
			windowStyle &= ~WS.SYSMENU;
			windowStyle |= WS.POPUP;
			windowStyleEx &= ~WS_EX.APPWINDOW;
			windowStyleEx |= WS_EX.TOOLWINDOW;
			windowStyleEx |= WS_EX.NOACTIVATE;
			if (owner.ResizeMode == ResizeMode.NoResize || owner.ResizeMode == ResizeMode.CanMinimize)
			{
				windowStyleEx |= WS_EX.TRANSPARENT;
			}
			NativeMethods.SetWindowStyle(windowHandle, windowStyle);
			NativeMethods.SetWindowStyleEx(windowHandle, windowStyleEx);
			hwndSource.AddHook(WndProc);
			resizeModeChangeNotifier = new PropertyChangeNotifier(owner, Window.ResizeModeProperty);
			resizeModeChangeNotifier.ValueChanged += ResizeModeChanged;
		}
	}

	private void ResizeModeChanged(object sender, EventArgs e)
	{
		WS_EX windowStyleEx = NativeMethods.GetWindowStyleEx(windowHandle);
		NativeMethods.SetWindowStyleEx(dwNewLong: (owner.ResizeMode != ResizeMode.NoResize && owner.ResizeMode != ResizeMode.CanMinimize) ? (windowStyleEx & ~WS_EX.TRANSPARENT) : (windowStyleEx | WS_EX.TRANSPARENT), hWnd: windowHandle);
	}

	public void Update()
	{
		if (!CanUpdateCore())
		{
			return;
		}
		RECT lpRect;
		if (owner.Visibility == Visibility.Hidden)
		{
			InvokeIfCanUpdateCore(() =>
			{
				SetVisibilityIfPossible(Visibility.Collapsed);
			});
			if (IsGlowing && UnsafeNativeMethods.GetWindowRect(ownerWindowHandle, out lpRect))
			{
				UpdateCore(lpRect);
			}
		}
		else if (owner.WindowState == WindowState.Normal)
		{
			Visibility newVisibility = ((!IsGlowing) ? Visibility.Collapsed : Visibility.Visible);
			InvokeIfCanUpdateCore(() =>
			{
				SetVisibilityIfPossible(newVisibility);
			});
			if (IsGlowing && UnsafeNativeMethods.GetWindowRect(ownerWindowHandle, out lpRect))
			{
				UpdateCore(lpRect);
			}
		}
		else
		{
			InvokeIfCanUpdateCore(() =>
			{
				SetVisibilityIfPossible(Visibility.Collapsed);
			});
		}
	}

	private void SetVisibilityIfPossible(Visibility newVisibility)
	{
		if (!CanUpdateCore())
		{
			return;
		}
		try
		{
			glow.Visibility = newVisibility;
			Visibility = newVisibility;
		}
		catch (Exception arg)
		{
			Trace.TraceWarning($"Could not set Visibility: {arg}");
		}
	}

	private bool IsWindowHandleValid()
	{
		return WindowHelper.IsWindowHandleValid(windowHandle);
	}

	private bool IsOwnerHandleValid()
	{
		return WindowHelper.IsWindowHandleValid(ownerWindowHandle);
	}

	internal bool CanUpdateCore()
	{
		if (!closing && IsWindowHandleValid())
		{
			return IsOwnerHandleValid();
		}
		return false;
	}

	internal void UpdateCore(RECT rect)
	{
		if (!lastUpdateCoreRect.Equals(rect))
		{
			lastUpdateCoreRect = rect;
			if (CanUpdateCore())
			{
				NativeMethods.SetWindowPos(windowHandle, ownerWindowHandle, (int)getLeft(rect), (int)getTop(rect), (int)getWidth(rect), (int)getHeight(rect), SWP.NOACTIVATE | SWP.NOZORDER);
			}
		}
	}

	private void OnOwnerActivated(object sender, EventArgs e)
	{
		Update();
		glow.IsGlow = true;
	}

	private void OnOwnerDeactivated(object sender, EventArgs e)
	{
		glow.IsGlow = false;
	}

	private void OnOwnerIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		Update();
	}

	internal void InternalClose()
	{
		closing = true;
		owner.Activated -= OnOwnerActivated;
		owner.Deactivated -= OnOwnerDeactivated;
		owner.IsVisibleChanged -= OnOwnerIsVisibleChanged;
		if (resizeModeChangeNotifier != null)
		{
			resizeModeChangeNotifier.ValueChanged -= ResizeModeChanged;
			resizeModeChangeNotifier.Dispose();
		}
		if (hwndSource != null)
		{
			hwndSource.RemoveHook(WndProc);
			hwndSource.Dispose();
		}
		Close();
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		switch ((WM)msg)
		{
		case WM.SHOWWINDOW:
			if ((int)lParam == 3 && Visibility != Visibility.Visible)
			{
				handled = true;
			}
			else if (CanUpdateCore())
			{
				InvokeAsyncIfCanUpdateCore(DispatcherPriority.Send, FixWindowZOrder);
			}
			break;
		case WM.WINDOWPOSCHANGING:
		case WM.WINDOWPOSCHANGED:
		{
			WINDOWPOS structure = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
			structure.flags |= SWP.NOACTIVATE;
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
			break;
		}
		case WM.NCACTIVATE:
			handled = true;
			if (IsOwnerHandleValid())
			{
				NativeMethods.SendMessage(ownerWindowHandle, WM.NCACTIVATE, wParam, lParam);
			}
			return new IntPtr(1);
		case WM.ACTIVATE:
			handled = true;
			return IntPtr.Zero;
		case WM.MOUSEACTIVATE:
			handled = true;
			if (IsOwnerHandleValid())
			{
				NativeMethods.SendMessage(ownerWindowHandle, WM.ACTIVATE, wParam, lParam);
			}
			return new IntPtr(3);
		case WM.NCLBUTTONDOWN:
		case WM.NCLBUTTONDBLCLK:
		case WM.NCRBUTTONDOWN:
		case WM.NCRBUTTONDBLCLK:
		case WM.NCMBUTTONDOWN:
		case WM.NCMBUTTONDBLCLK:
		case WM.NCXBUTTONDOWN:
		case WM.NCXBUTTONDBLCLK:
			handled = true;
			if (IsOwnerHandleValid())
			{
				NativeMethods.SendMessage(ownerWindowHandle, WM.ACTIVATE, new IntPtr(2), IntPtr.Zero);
				NativeMethods.PostMessage(ownerWindowHandle, (WM)msg, wParam, IntPtr.Zero);
			}
			break;
		case WM.NCHITTEST:
		{
			if ((owner.ResizeMode == ResizeMode.CanResize || owner.ResizeMode == ResizeMode.CanResizeWithGrip) && IsOwnerHandleValid() && UnsafeNativeMethods.GetWindowRect(ownerWindowHandle, out var lpRect) && NativeMethods.TryGetRelativeMousePosition(windowHandle, out var point))
			{
				HT value = getHitTestValue(point, lpRect);
				handled = true;
				return new IntPtr((int)value);
			}
			break;
		}
		case WM.SETCURSOR:
			switch ((HT)Utility.LOWORD((int)lParam))
			{
			case HT.LEFT:
			case HT.RIGHT:
				handled = true;
				SetCursor(LoadCursor(IntPtr.Zero, IDC_SIZE_CURSORS.SIZEWE));
				break;
			case HT.TOP:
			case HT.BOTTOM:
				handled = true;
				SetCursor(LoadCursor(IntPtr.Zero, IDC_SIZE_CURSORS.SIZENS));
				break;
			case HT.TOPLEFT:
			case HT.BOTTOMRIGHT:
				handled = true;
				SetCursor(LoadCursor(IntPtr.Zero, IDC_SIZE_CURSORS.SIZENWSE));
				break;
			case HT.TOPRIGHT:
			case HT.BOTTOMLEFT:
				handled = true;
				SetCursor(LoadCursor(IntPtr.Zero, IDC_SIZE_CURSORS.SIZENESW));
				break;
			}
			break;
		}
		return IntPtr.Zero;
		void FixWindowZOrder()
		{
			NativeMethods.SetWindowPos(windowHandle, ownerWindowHandle, 0, 0, 0, 0, SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOSIZE);
		}
	}

	private void InvokeIfCanUpdateCore(Action invokeAction)
	{
		if (CanUpdateCore())
		{
			if (Dispatcher.CheckAccess())
			{
				invokeAction();
			}
			else
			{
				Dispatcher.Invoke(invokeAction);
			}
		}
	}

	private void InvokeAsyncIfCanUpdateCore(DispatcherPriority dispatcherPriority, Action invokeAction)
	{
		Dispatcher.BeginInvoke(dispatcherPriority, (Action)(() =>
		{
			if (CanUpdateCore())
			{
				invokeAction();
			}
		}));
	}
}
