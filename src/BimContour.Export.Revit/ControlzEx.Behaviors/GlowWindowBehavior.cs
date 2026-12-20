using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using ControlzEx.Controls;
using ControlzEx.Internal;
using ControlzEx.Native;
using ControlzEx.Standard;
using Microsoft.Xaml.Behaviors;

namespace ControlzEx.Behaviors;

internal class GlowWindowBehavior : Behavior<Window>
{
	private static readonly TimeSpan glowTimerDelay = TimeSpan.FromMilliseconds(200.0);

	private GlowWindow left;

	private GlowWindow right;

	private GlowWindow top;

	private GlowWindow bottom;

	private DispatcherTimer makeGlowVisibleTimer;

	private IntPtr windowHandle;

	private HwndSource hwndSource;

	public static readonly DependencyProperty GlowBrushProperty = DependencyProperty.Register("GlowBrush", typeof(Brush), typeof(GlowWindowBehavior), new PropertyMetadata(null, OnGlowBrushChanged));

	public static readonly DependencyProperty NonActiveGlowBrushProperty = DependencyProperty.Register("NonActiveGlowBrush", typeof(Brush), typeof(GlowWindowBehavior), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsGlowTransitionEnabledProperty = DependencyProperty.Register("IsGlowTransitionEnabled", typeof(bool), typeof(GlowWindowBehavior), new PropertyMetadata(false));

	public static readonly DependencyProperty ResizeBorderThicknessProperty = DependencyProperty.Register("ResizeBorderThickness", typeof(Thickness), typeof(GlowWindowBehavior), new PropertyMetadata(default(Thickness)));

	private WINDOWPOS prevWindowPos;

	private GlowWindow[] loadedGlowWindows = new GlowWindow[0];

	private bool updatingZOrder;

	public Brush GlowBrush
	{
		get
		{
			return (Brush)GetValue(GlowBrushProperty);
		}
		set
		{
			SetValue(GlowBrushProperty, value);
		}
	}

	public Brush NonActiveGlowBrush
	{
		get
		{
			return (Brush)GetValue(NonActiveGlowBrushProperty);
		}
		set
		{
			SetValue(NonActiveGlowBrushProperty, value);
		}
	}

	public bool IsGlowTransitionEnabled
	{
		get
		{
			return (bool)GetValue(IsGlowTransitionEnabledProperty);
		}
		set
		{
			SetValue(IsGlowTransitionEnabledProperty, value);
		}
	}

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

	private bool IsActiveGlowDisabled => GlowBrush == null;

	private bool IsNoneActiveGlowDisabled => NonActiveGlowBrush == null;

	private static void OnGlowBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue == null || e.NewValue == null)
		{
			((GlowWindowBehavior)d).Update();
		}
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.SourceInitialized += AssociatedObjectSourceInitialized;
		AssociatedObject.Loaded += AssociatedObjectOnLoaded;
		AssociatedObject.Unloaded += AssociatedObjectUnloaded;
		if (AssociatedObject.IsLoaded)
		{
			AssociatedObjectOnLoaded(AssociatedObject, new RoutedEventArgs());
			AssociatedObjectSourceInitialized(AssociatedObject, EventArgs.Empty);
		}
	}

	protected override void OnDetaching()
	{
		AssociatedObject.SourceInitialized -= AssociatedObjectSourceInitialized;
		AssociatedObject.Loaded -= AssociatedObjectOnLoaded;
		AssociatedObject.Unloaded -= AssociatedObjectUnloaded;
		hwndSource?.RemoveHook(AssociatedObjectWindowProc);
		AssociatedObject.Activated -= AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.Deactivated -= AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.StateChanged -= AssociatedObjectStateChanged;
		AssociatedObject.IsVisibleChanged -= AssociatedObjectIsVisibleChanged;
		AssociatedObject.Closing -= AssociatedObjectOnClosing;
		DestroyGlowVisibleTimer();
		Close();
		base.OnDetaching();
	}

	private void AssociatedObjectSourceInitialized(object sender, EventArgs e)
	{
		windowHandle = new WindowInteropHelper(AssociatedObject).Handle;
		hwndSource = HwndSource.FromHwnd(windowHandle);
		hwndSource?.AddHook(AssociatedObjectWindowProc);
	}

	private void AssociatedObjectStateChanged(object sender, EventArgs e)
	{
		makeGlowVisibleTimer?.Stop();
		if (AssociatedObject.WindowState == WindowState.Normal)
		{
			bool flag = Interaction.GetBehaviors(AssociatedObject).OfType<WindowChromeBehavior>().FirstOrDefault()?.IgnoreTaskbarOnMaximize ?? false;
			if (makeGlowVisibleTimer != null && SystemParameters.MinimizeAnimation && !flag)
			{
				makeGlowVisibleTimer.Start();
			}
			else
			{
				RestoreGlow();
			}
		}
		else
		{
			HideGlow();
		}
	}

	private void AssociatedObjectUnloaded(object sender, RoutedEventArgs e)
	{
		DestroyGlowVisibleTimer();
	}

	private void DestroyGlowVisibleTimer()
	{
		if (makeGlowVisibleTimer != null)
		{
			makeGlowVisibleTimer.Stop();
			makeGlowVisibleTimer.Tick -= GlowVisibleTimerOnTick;
			makeGlowVisibleTimer = null;
		}
	}

	private void GlowVisibleTimerOnTick(object sender, EventArgs e)
	{
		makeGlowVisibleTimer?.Stop();
		RestoreGlow();
	}

	private void RestoreGlow()
	{
		if (left != null)
		{
			left.IsGlowing = true;
		}
		if (top != null)
		{
			top.IsGlowing = true;
		}
		if (right != null)
		{
			right.IsGlowing = true;
		}
		if (bottom != null)
		{
			bottom.IsGlowing = true;
		}
		Update();
	}

	private void HideGlow()
	{
		if (left != null)
		{
			left.IsGlowing = false;
		}
		if (top != null)
		{
			top.IsGlowing = false;
		}
		if (right != null)
		{
			right.IsGlowing = false;
		}
		if (bottom != null)
		{
			bottom.IsGlowing = false;
		}
		Update();
	}

	private void AssociatedObjectOnLoaded(object sender, RoutedEventArgs routedEventArgs)
	{
		if (IsActiveGlowDisabled)
		{
			return;
		}
		AssociatedObject.Activated -= AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.Activated += AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.Deactivated -= AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.Deactivated += AssociatedObjectActivatedOrDeactivated;
		AssociatedObject.StateChanged -= AssociatedObjectStateChanged;
		AssociatedObject.StateChanged += AssociatedObjectStateChanged;
		if (makeGlowVisibleTimer == null)
		{
			makeGlowVisibleTimer = new DispatcherTimer
			{
				Interval = glowTimerDelay
			};
			makeGlowVisibleTimer.Tick += GlowVisibleTimerOnTick;
		}
		left = new GlowWindow(AssociatedObject, this, GlowDirection.Left);
		right = new GlowWindow(AssociatedObject, this, GlowDirection.Right);
		top = new GlowWindow(AssociatedObject, this, GlowDirection.Top);
		bottom = new GlowWindow(AssociatedObject, this, GlowDirection.Bottom);
		loadedGlowWindows = new GlowWindow[4] { left, top, right, bottom };
		Show();
		Update();
		if (!IsGlowTransitionEnabled)
		{
			AssociatedObject.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
			{
				SetOpacityTo(1.0);
			}));
		}
		else
		{
			StartOpacityStoryboard();
			AssociatedObject.IsVisibleChanged += AssociatedObjectIsVisibleChanged;
			AssociatedObject.Closing += AssociatedObjectOnClosing;
		}
	}

	private void AssociatedObjectOnClosing(object o, CancelEventArgs args)
	{
		if (!args.Cancel)
		{
			AssociatedObject.IsVisibleChanged -= AssociatedObjectIsVisibleChanged;
		}
	}

	private IntPtr AssociatedObjectWindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (hwndSource?.RootVisual == null)
		{
			return IntPtr.Zero;
		}
		switch ((WM)msg)
		{
		case WM.WINDOWPOSCHANGING:
		{
			WINDOWPOS wINDOWPOS2 = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
			if (!wINDOWPOS2.SizeAndPositionEquals(prevWindowPos))
			{
				UpdateCore();
				prevWindowPos = wINDOWPOS2;
			}
			break;
		}
		case WM.WINDOWPOSCHANGED:
		{
			WINDOWPOS wINDOWPOS = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
			if (!wINDOWPOS.SizeAndPositionEquals(prevWindowPos))
			{
				UpdateCore();
				prevWindowPos = wINDOWPOS;
			}
			UpdateZOrderOfThisAndOwner();
			break;
		}
		case WM.SIZE:
		case WM.SIZING:
			UpdateCore();
			break;
		}
		return IntPtr.Zero;
	}

	private void UpdateZOrderOfThisAndOwner()
	{
		if (updatingZOrder)
		{
			return;
		}
		try
		{
			updatingZOrder = true;
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(AssociatedObject);
			IntPtr intPtr = windowInteropHelper.Handle;
			if (intPtr != windowHandle || !WindowHelper.IsWindowHandleValid(intPtr))
			{
				return;
			}
			GlowWindow[] array = loadedGlowWindows;
			foreach (GlowWindow window in array)
			{
				IntPtr handle = new WindowInteropHelper(window).Handle;
				IntPtr window2 = NativeMethods.GetWindow(handle, GW.HWNDPREV);
				if (window2 != intPtr && WindowHelper.IsWindowHandleValid(handle) && WindowHelper.IsWindowHandleValid(intPtr))
				{
					NativeMethods.SetWindowPos(handle, intPtr, 0, 0, 0, 0, SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOSIZE);
				}
				intPtr = handle;
			}
			UpdateZOrderOfOwner(intPtr, windowInteropHelper.Owner);
		}
		finally
		{
			updatingZOrder = false;
		}
	}

	private void UpdateZOrderOfOwner(IntPtr hwndWindow, IntPtr hwndOwner)
	{
		if (!WindowHelper.IsWindowHandleValid(hwndWindow) || !WindowHelper.IsWindowHandleValid(hwndOwner))
		{
			return;
		}
		IntPtr lastOwnedWindow = IntPtr.Zero;
		NativeMethods.EnumThreadWindows(NativeMethods.GetCurrentThreadId(), (IntPtr hwnd, IntPtr lParam) =>
		{
			if (NativeMethods.GetWindow(hwnd, GW.OWNER) == hwndOwner)
			{
				lastOwnedWindow = hwnd;
			}
			return true;
		}, IntPtr.Zero);
		if (WindowHelper.IsWindowHandleValid(hwndOwner) && WindowHelper.IsWindowHandleValid(lastOwnedWindow) && NativeMethods.GetWindow(hwndOwner, GW.HWNDPREV) != lastOwnedWindow)
		{
			NativeMethods.SetWindowPos(hwndOwner, lastOwnedWindow, 0, 0, 0, 0, SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOSIZE);
		}
	}

	private void AssociatedObjectActivatedOrDeactivated(object sender, EventArgs e)
	{
		UpdateCore();
	}

	private void AssociatedObjectIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!AssociatedObject.IsVisible)
		{
			SetOpacityTo(0.0);
		}
		else
		{
			StartOpacityStoryboard();
		}
	}

	private void Update()
	{
		left?.Update();
		right?.Update();
		top?.Update();
		bottom?.Update();
	}

	private void UpdateCore()
	{
		if ((!IsActiveGlowDisabled || !AssociatedObject.IsActive) && (!IsNoneActiveGlowDisabled || AssociatedObject.IsActive) && WindowHelper.IsWindowHandleValid(windowHandle) && NativeMethods.IsWindowVisible(windowHandle) && UnsafeNativeMethods.GetWindowRect(windowHandle, out var lpRect))
		{
			left?.UpdateCore(lpRect);
			right?.UpdateCore(lpRect);
			top?.UpdateCore(lpRect);
			bottom?.UpdateCore(lpRect);
		}
	}

	private void SetOpacityTo(double newOpacity)
	{
		if (left != null && right != null && top != null && bottom != null)
		{
			left.Opacity = newOpacity;
			right.Opacity = newOpacity;
			top.Opacity = newOpacity;
			bottom.Opacity = newOpacity;
		}
	}

	private void StartOpacityStoryboard()
	{
		if (left?.OpacityStoryboard != null && right?.OpacityStoryboard != null && top?.OpacityStoryboard != null && bottom?.OpacityStoryboard != null)
		{
			left.BeginStoryboard(left.OpacityStoryboard);
			right.BeginStoryboard(right.OpacityStoryboard);
			top.BeginStoryboard(top.OpacityStoryboard);
			bottom.BeginStoryboard(bottom.OpacityStoryboard);
		}
	}

	private void Show()
	{
		left?.Show();
		right?.Show();
		top?.Show();
		bottom?.Show();
	}

	private void Close()
	{
		left?.InternalClose();
		right?.InternalClose();
		top?.InternalClose();
		bottom?.InternalClose();
	}
}
