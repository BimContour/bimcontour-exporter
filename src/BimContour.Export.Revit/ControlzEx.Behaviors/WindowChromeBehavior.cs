using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using ControlzEx.Native;
using ControlzEx.Standard;
using ControlzEx.Windows.Shell;
using Microsoft.Xaml.Behaviors;

namespace ControlzEx.Behaviors;

internal class WindowChromeBehavior : Behavior<Window>
{
	private struct _SystemParameterBoundProperty
	{
		public string SystemParameterPropertyName { get; set; }

		public DependencyProperty DependencyProperty { get; set; }
	}

	[SecurityCritical]
	private IntPtr windowHandle;

	[SecurityCritical]
	private HwndSource hwndSource;

	private PropertyChangeNotifier topMostChangeNotifier;

	private PropertyChangeNotifier borderThicknessChangeNotifier;

	private PropertyChangeNotifier resizeBorderThicknessChangeNotifier;

	private Thickness? savedBorderThickness;

	private Thickness? savedResizeBorderThickness;

	private bool savedTopMost;

	private bool isCleanedUp;

	private bool dpiChanged;

	public static readonly DependencyProperty ResizeBorderThicknessProperty = DependencyProperty.Register("ResizeBorderThickness", typeof(Thickness), typeof(WindowChromeBehavior), new PropertyMetadata(GetDefaultResizeBorderThickness()), (object value) => ((Thickness)value).IsNonNegative());

	public static readonly DependencyProperty IgnoreTaskbarOnMaximizeProperty = DependencyProperty.Register("IgnoreTaskbarOnMaximize", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(false, OnIgnoreTaskbarOnMaximizeChanged));

	public static readonly DependencyProperty KeepBorderOnMaximizeProperty = DependencyProperty.Register("KeepBorderOnMaximize", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(true, OnKeepBorderOnMaximizeChanged));

	public static readonly DependencyProperty TryToBeFlickerFreeProperty = DependencyProperty.Register("TryToBeFlickerFree", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(false, OnTryToBeFlickerFreeChanged));

	private static readonly DependencyPropertyKey IsNCActivePropertyKey = DependencyProperty.RegisterReadOnly("IsNCActive", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(false));

	public static readonly DependencyProperty IsNCActiveProperty = IsNCActivePropertyKey.DependencyProperty;

	public static readonly DependencyProperty EnableMinimizeProperty = DependencyProperty.Register("EnableMinimize", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(true, OnEnableMinimizeChanged));

	public static readonly DependencyProperty EnableMaxRestoreProperty = DependencyProperty.Register("EnableMaxRestore", typeof(bool), typeof(WindowChromeBehavior), new PropertyMetadata(true, OnEnableMaxRestoreChanged));

	private static readonly List<_SystemParameterBoundProperty> _BoundProperties = new List<_SystemParameterBoundProperty>
	{
		new _SystemParameterBoundProperty
		{
			DependencyProperty = ResizeBorderThicknessProperty,
			SystemParameterPropertyName = "WindowResizeBorderThickness"
		}
	};

	private const SWP SwpFlags = SWP.DRAWFRAME | SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOOWNERZORDER | SWP.NOSIZE | SWP.NOZORDER;

	private readonly List<KeyValuePair<WM, MessageHandler>> messageTable;

	private WindowState _lastRegionWindowState;

	private WindowState lastMenuState;

	private WINDOWPOS previousWp;

	private static readonly HT[,] hitTestBorders = new HT[3, 3]
	{
		{
			HT.TOPLEFT,
			HT.TOP,
			HT.TOPRIGHT
		},
		{
			HT.LEFT,
			HT.CLIENT,
			HT.RIGHT
		},
		{
			HT.BOTTOMLEFT,
			HT.BOTTOM,
			HT.BOTTOMRIGHT
		}
	};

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

	public bool IgnoreTaskbarOnMaximize
	{
		get
		{
			return (bool)GetValue(IgnoreTaskbarOnMaximizeProperty);
		}
		set
		{
			SetValue(IgnoreTaskbarOnMaximizeProperty, value);
		}
	}

	public bool KeepBorderOnMaximize
	{
		get
		{
			return (bool)GetValue(KeepBorderOnMaximizeProperty);
		}
		set
		{
			SetValue(KeepBorderOnMaximizeProperty, value);
		}
	}

	public bool TryToBeFlickerFree
	{
		get
		{
			return (bool)GetValue(TryToBeFlickerFreeProperty);
		}
		set
		{
			SetValue(TryToBeFlickerFreeProperty, value);
		}
	}

	public bool IsNCActive
	{
		get
		{
			return (bool)GetValue(IsNCActiveProperty);
		}
		private set
		{
			SetValue(IsNCActivePropertyKey, value);
		}
	}

	public bool EnableMinimize
	{
		get
		{
			return (bool)GetValue(EnableMinimizeProperty);
		}
		set
		{
			SetValue(EnableMinimizeProperty, value);
		}
	}

	public bool EnableMaxRestore
	{
		get
		{
			return (bool)GetValue(EnableMaxRestoreProperty);
		}
		set
		{
			SetValue(EnableMaxRestoreProperty, value);
		}
	}

	private bool MinimizeAnimation
	{
		get
		{
			if (SystemParameters.MinimizeAnimation && !IgnoreTaskbarOnMaximize)
			{
				return NativeMethods.DwmIsCompositionEnabled();
			}
			return false;
		}
	}

	private static void OnEnableMinimizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && e.NewValue is bool isVisible)
		{
			WindowChromeBehavior windowChromeBehavior = (WindowChromeBehavior)d;
			windowChromeBehavior._UpdateMinimizeSystemMenu(isVisible);
		}
	}

	private void _UpdateMinimizeSystemMenu(bool isVisible)
	{
		if (!(windowHandle != IntPtr.Zero))
		{
			return;
		}
		HwndSource hwndSource = this.hwndSource;
		if ((hwndSource == null || !hwndSource.IsDisposed) && this.hwndSource?.RootVisual != null)
		{
			if (isVisible)
			{
				_ModifyStyle(WS.OVERLAPPED, WS.GROUP);
			}
			else
			{
				_ModifyStyle(WS.GROUP, WS.OVERLAPPED);
			}
			_UpdateSystemMenu(AssociatedObject?.WindowState);
		}
	}

	private static void OnEnableMaxRestoreChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && e.NewValue is bool isVisible)
		{
			WindowChromeBehavior windowChromeBehavior = (WindowChromeBehavior)d;
			windowChromeBehavior._UpdateMaxRestoreSystemMenu(isVisible);
		}
	}

	private void _UpdateMaxRestoreSystemMenu(bool isVisible)
	{
		if (!(windowHandle != IntPtr.Zero))
		{
			return;
		}
		HwndSource hwndSource = this.hwndSource;
		if ((hwndSource == null || !hwndSource.IsDisposed) && this.hwndSource?.RootVisual != null)
		{
			if (isVisible)
			{
				_ModifyStyle(WS.OVERLAPPED, WS.TABSTOP);
			}
			else
			{
				_ModifyStyle(WS.TABSTOP, WS.OVERLAPPED);
			}
			_UpdateSystemMenu(AssociatedObject?.WindowState);
		}
	}

	protected override void OnAttached()
	{
		if (AssociatedObject.AllowsTransparency && !AssociatedObject.IsLoaded && new WindowInteropHelper(AssociatedObject).Handle == IntPtr.Zero)
		{
			try
			{
				AssociatedObject.SetCurrentValue(Window.AllowsTransparencyProperty, false);
			}
			catch (Exception)
			{
			}
		}
		if (AssociatedObject.WindowStyle != WindowStyle.None)
		{
			AssociatedObject.SetCurrentValue(Window.WindowStyleProperty, WindowStyle.None);
		}
		savedBorderThickness = AssociatedObject.BorderThickness;
		borderThicknessChangeNotifier = new PropertyChangeNotifier(AssociatedObject, Control.BorderThicknessProperty);
		borderThicknessChangeNotifier.ValueChanged += BorderThicknessChangeNotifierOnValueChanged;
		savedResizeBorderThickness = ResizeBorderThickness;
		resizeBorderThicknessChangeNotifier = new PropertyChangeNotifier(this, ResizeBorderThicknessProperty);
		resizeBorderThicknessChangeNotifier.ValueChanged += ResizeBorderThicknessChangeNotifierOnValueChanged;
		savedTopMost = AssociatedObject.Topmost;
		topMostChangeNotifier = new PropertyChangeNotifier(AssociatedObject, Window.TopmostProperty);
		topMostChangeNotifier.ValueChanged += TopMostChangeNotifierOnValueChanged;
		AssociatedObject.SourceInitialized += AssociatedObject_SourceInitialized;
		AssociatedObject.Loaded += AssociatedObject_Loaded;
		AssociatedObject.Unloaded += AssociatedObject_Unloaded;
		AssociatedObject.Closed += AssociatedObject_Closed;
		AssociatedObject.StateChanged += AssociatedObject_StateChanged;
		AssociatedObject.LostFocus += AssociatedObject_LostFocus;
		AssociatedObject.Deactivated += AssociatedObject_Deactivated;
		base.OnAttached();
	}

	private void TopMostHack()
	{
		if (AssociatedObject.Topmost)
		{
			bool raiseValueChanged = topMostChangeNotifier.RaiseValueChanged;
			topMostChangeNotifier.RaiseValueChanged = false;
			AssociatedObject.SetCurrentValue(Window.TopmostProperty, false);
			AssociatedObject.SetCurrentValue(Window.TopmostProperty, true);
			topMostChangeNotifier.RaiseValueChanged = raiseValueChanged;
		}
	}

	public static Thickness GetDefaultResizeBorderThickness()
	{
		return SystemParameters.WindowResizeBorderThickness;
	}

	private void BorderThicknessChangeNotifierOnValueChanged(object sender, EventArgs e)
	{
		Window window = AssociatedObject;
		if (window != null)
		{
			savedBorderThickness = window.BorderThickness;
		}
	}

	private void ResizeBorderThicknessChangeNotifierOnValueChanged(object sender, EventArgs e)
	{
		savedResizeBorderThickness = ResizeBorderThickness;
	}

	private void TopMostChangeNotifierOnValueChanged(object sender, EventArgs e)
	{
		Window window = AssociatedObject;
		if (window != null)
		{
			savedTopMost = window.Topmost;
		}
	}

	private static void OnIgnoreTaskbarOnMaximizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WindowChromeBehavior windowChromeBehavior = (WindowChromeBehavior)d;
		windowChromeBehavior._OnChromePropertyChangedThatRequiresRepaint();
		Window window = windowChromeBehavior.AssociatedObject;
		if (window != null && window.WindowState == WindowState.Maximized)
		{
			windowChromeBehavior.AssociatedObject.SetCurrentValue(Window.WindowStateProperty, WindowState.Normal);
			windowChromeBehavior.AssociatedObject.SetCurrentValue(Window.WindowStateProperty, WindowState.Maximized);
		}
	}

	private static void OnKeepBorderOnMaximizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WindowChromeBehavior windowChromeBehavior = (WindowChromeBehavior)d;
		windowChromeBehavior.HandleMaximize();
	}

	private static void OnTryToBeFlickerFreeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WindowChromeBehavior windowChromeBehavior = (WindowChromeBehavior)d;
		windowChromeBehavior._OnChromePropertyChangedThatRequiresRepaint();
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	private void Cleanup(bool isClosing)
	{
		if (!isCleanedUp)
		{
			isCleanedUp = true;
			OnCleanup();
			AssociatedObject.SourceInitialized -= AssociatedObject_SourceInitialized;
			AssociatedObject.Loaded -= AssociatedObject_Loaded;
			AssociatedObject.Unloaded -= AssociatedObject_Unloaded;
			AssociatedObject.Closed -= AssociatedObject_Closed;
			AssociatedObject.StateChanged -= AssociatedObject_StateChanged;
			AssociatedObject.LostFocus -= AssociatedObject_LostFocus;
			AssociatedObject.Deactivated -= AssociatedObject_Deactivated;
			hwndSource?.RemoveHook(WindowProc);
			_RestoreStandardChromeState(isClosing);
		}
	}

	protected virtual void OnCleanup()
	{
	}

	protected override void OnDetaching()
	{
		Cleanup(isClosing: false);
		base.OnDetaching();
	}

	private void AssociatedObject_SourceInitialized(object sender, EventArgs e)
	{
		windowHandle = new WindowInteropHelper(AssociatedObject).Handle;
		if (IntPtr.Zero == windowHandle)
		{
			throw new Exception("Uups, at this point we really need the Handle from the associated object!");
		}
		if (AssociatedObject.SizeToContent != SizeToContent.Manual && AssociatedObject.WindowState == WindowState.Normal)
		{
			Invoke(AssociatedObject, () =>
			{
				AssociatedObject.InvalidateMeasure();
			});
		}
		hwndSource = HwndSource.FromHwnd(windowHandle);
		hwndSource?.AddHook(WindowProc);
		_ApplyNewCustomChrome();
		HandleMaximize();
	}

	protected virtual void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void AssociatedObject_Unloaded(object sender, RoutedEventArgs e)
	{
		Cleanup(isClosing: false);
	}

	private void AssociatedObject_Closed(object sender, EventArgs e)
	{
		Cleanup(isClosing: true);
	}

	private void AssociatedObject_StateChanged(object sender, EventArgs e)
	{
		HandleMaximize();
	}

	private void AssociatedObject_Deactivated(object sender, EventArgs e)
	{
		TopMostHack();
	}

	private void AssociatedObject_LostFocus(object sender, RoutedEventArgs e)
	{
		TopMostHack();
	}

	private void HandleMaximize()
	{
		bool raiseValueChanged = topMostChangeNotifier.RaiseValueChanged;
		topMostChangeNotifier.RaiseValueChanged = false;
		HandleBorderAndResizeBorderThicknessDuringMaximize();
		if (AssociatedObject.WindowState == WindowState.Maximized)
		{
			if (AssociatedObject.SizeToContent != SizeToContent.Manual)
			{
				AssociatedObject.SetCurrentValue(Window.SizeToContentProperty, SizeToContent.Manual);
			}
			if (windowHandle != IntPtr.Zero)
			{
				IntPtr intPtr = UnsafeNativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
				if (intPtr != IntPtr.Zero)
				{
					MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
					RECT rECT = (IgnoreTaskbarOnMaximize ? monitorInfo.rcMonitor : monitorInfo.rcWork);
					int left = rECT.Left;
					int top = rECT.Top;
					int width = rECT.Width;
					int height = rECT.Height;
					NativeMethods.SetWindowPos(windowHandle, Constants.HWND_NOTOPMOST, left, top, width, height, SWP.SHOWWINDOW);
				}
			}
		}
		AssociatedObject.SetCurrentValue(Window.TopmostProperty, false);
		AssociatedObject.SetCurrentValue(Window.TopmostProperty, AssociatedObject.WindowState == WindowState.Minimized || savedTopMost);
		topMostChangeNotifier.RaiseValueChanged = raiseValueChanged;
	}

	private void HandleBorderAndResizeBorderThicknessDuringMaximize()
	{
		borderThicknessChangeNotifier.RaiseValueChanged = false;
		resizeBorderThicknessChangeNotifier.RaiseValueChanged = false;
		if (AssociatedObject.WindowState == WindowState.Maximized)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (windowHandle != IntPtr.Zero)
			{
				intPtr = UnsafeNativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			}
			if (intPtr != IntPtr.Zero)
			{
				MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
				RECT rECT = (IgnoreTaskbarOnMaximize ? monitorInfo.rcMonitor : monitorInfo.rcWork);
				double right = 0.0;
				double bottom = 0.0;
				if (KeepBorderOnMaximize && savedBorderThickness.HasValue)
				{
					if (AssociatedObject.MaxWidth < (double)rECT.Width)
					{
						right = savedBorderThickness.Value.Right;
					}
					if (AssociatedObject.MaxHeight < (double)rECT.Height)
					{
						bottom = savedBorderThickness.Value.Bottom;
					}
				}
				AssociatedObject.SetCurrentValue(Control.BorderThicknessProperty, new Thickness(0.0, 0.0, right, bottom));
			}
			else
			{
				AssociatedObject.SetCurrentValue(Control.BorderThicknessProperty, new Thickness(0.0));
			}
			SetCurrentValue(ResizeBorderThicknessProperty, new Thickness(0.0));
		}
		else
		{
			AssociatedObject.SetCurrentValue(Control.BorderThicknessProperty, savedBorderThickness.GetValueOrDefault(new Thickness(0.0)));
			Thickness valueOrDefault = savedResizeBorderThickness.GetValueOrDefault(new Thickness(0.0));
			if (ResizeBorderThickness != valueOrDefault)
			{
				SetCurrentValue(ResizeBorderThicknessProperty, valueOrDefault);
			}
		}
		borderThicknessChangeNotifier.RaiseValueChanged = true;
		resizeBorderThicknessChangeNotifier.RaiseValueChanged = true;
	}

	private static void Invoke(DispatcherObject dispatcherObject, Action invokeAction)
	{
		if (dispatcherObject == null)
		{
			throw new ArgumentNullException("dispatcherObject");
		}
		if (invokeAction == null)
		{
			throw new ArgumentNullException("invokeAction");
		}
		if (dispatcherObject.Dispatcher.CheckAccess())
		{
			invokeAction();
		}
		else
		{
			dispatcherObject.Dispatcher.Invoke(invokeAction);
		}
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public WindowChromeBehavior()
	{
		foreach (_SystemParameterBoundProperty boundProperty in _BoundProperties)
		{
			BindingOperations.SetBinding(this, boundProperty.DependencyProperty, new Binding
			{
				Path = new PropertyPath("(SystemParameters." + boundProperty.SystemParameterPropertyName + ")"),
				Mode = BindingMode.OneWay,
				UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
			});
		}
		messageTable = new List<KeyValuePair<WM, MessageHandler>>
		{
			new KeyValuePair<WM, MessageHandler>(WM.NCUAHDRAWCAPTION, _HandleNCUAHDRAWCAPTION),
			new KeyValuePair<WM, MessageHandler>(WM.SETTEXT, _HandleSETICONOrSETTEXT),
			new KeyValuePair<WM, MessageHandler>(WM.SETICON, _HandleSETICONOrSETTEXT),
			new KeyValuePair<WM, MessageHandler>(WM.SYSCOMMAND, _HandleSYSCOMMAND),
			new KeyValuePair<WM, MessageHandler>(WM.NCACTIVATE, _HandleNCACTIVATE),
			new KeyValuePair<WM, MessageHandler>(WM.NCCALCSIZE, _HandleNCCALCSIZE),
			new KeyValuePair<WM, MessageHandler>(WM.NCHITTEST, _HandleNCHITTEST),
			new KeyValuePair<WM, MessageHandler>(WM.NCPAINT, _HandleNCPAINT),
			new KeyValuePair<WM, MessageHandler>(WM.NCRBUTTONUP, _HandleNCRBUTTONUP),
			new KeyValuePair<WM, MessageHandler>(WM.SIZE, _HandleSIZE),
			new KeyValuePair<WM, MessageHandler>(WM.WINDOWPOSCHANGING, _HandleWINDOWPOSCHANGING),
			new KeyValuePair<WM, MessageHandler>(WM.WINDOWPOSCHANGED, _HandleWINDOWPOSCHANGED),
			new KeyValuePair<WM, MessageHandler>(WM.GETMINMAXINFO, _HandleGETMINMAXINFO),
			new KeyValuePair<WM, MessageHandler>(WM.DWMCOMPOSITIONCHANGED, _HandleDWMCOMPOSITIONCHANGED),
			new KeyValuePair<WM, MessageHandler>(WM.ENTERSIZEMOVE, _HandleENTERSIZEMOVEForAnimation),
			new KeyValuePair<WM, MessageHandler>(WM.EXITSIZEMOVE, _HandleEXITSIZEMOVEForAnimation),
			new KeyValuePair<WM, MessageHandler>(WM.MOVE, _HandleMOVEForRealSize),
			new KeyValuePair<WM, MessageHandler>(WM.DPICHANGED, _HandleDPICHANGED)
		};
	}

	[SecuritySafeCritical]
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	private void _OnChromePropertyChangedThatRequiresRepaint()
	{
		_UpdateFrameState(force: true);
	}

	[SecurityCritical]
	private void _ApplyNewCustomChrome()
	{
		if (!(windowHandle == IntPtr.Zero) && !hwndSource.IsDisposed)
		{
			_UpdateSystemMenu(AssociatedObject.WindowState);
			_UpdateMinimizeSystemMenu(EnableMinimize);
			_UpdateMaxRestoreSystemMenu(EnableMaxRestore);
			_UpdateFrameState(force: true);
			if (hwndSource.IsDisposed)
			{
				Cleanup(isClosing: true);
			}
		}
	}

	[SecurityCritical]
	private IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (hwndSource?.RootVisual == null)
		{
			return IntPtr.Zero;
		}
		foreach (KeyValuePair<WM, MessageHandler> item in messageTable)
		{
			if (item.Key == (WM)msg)
			{
				return item.Value((WM)msg, wParam, lParam, out handled);
			}
		}
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleNCUAHDRAWCAPTION(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (!AssociatedObject.ShowInTaskbar && _GetHwndState() == WindowState.Minimized)
		{
			bool flag = _ModifyStyle(WS.VISIBLE, WS.OVERLAPPED);
			IntPtr result = NativeMethods.DefWindowProc(windowHandle, uMsg, wParam, lParam);
			if (flag)
			{
				_ModifyStyle(WS.OVERLAPPED, WS.VISIBLE);
			}
			handled = true;
			return result;
		}
		handled = false;
		return IntPtr.Zero;
	}

	private IntPtr _HandleSETICONOrSETTEXT(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		bool flag = _ModifyStyle(WS.VISIBLE, WS.OVERLAPPED);
		IntPtr result = NativeMethods.DefWindowProc(windowHandle, uMsg, wParam, lParam);
		if (flag)
		{
			_ModifyStyle(WS.OVERLAPPED, WS.VISIBLE);
		}
		handled = true;
		return result;
	}

	[SecurityCritical]
	private IntPtr _HandleSYSCOMMAND(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		WINDOWPLACEMENT windowPlacement = NativeMethods.GetWindowPlacement(windowHandle);
		SW showCmd = windowPlacement.showCmd;
		SC sC = (SC)(Environment.Is64BitProcess ? wParam.ToInt64() : wParam.ToInt32());
		if (MinimizeAnimation && sC == SC.RESTORE && showCmd == SW.SHOWMAXIMIZED)
		{
			bool flag = _ModifyStyle(WS.SYSMENU, WS.OVERLAPPED);
			IntPtr result = NativeMethods.DefWindowProc(windowHandle, uMsg, wParam, lParam);
			if (flag)
			{
				_ModifyStyle(WS.OVERLAPPED, WS.SYSMENU);
			}
			handled = true;
			return result;
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleNCACTIVATE(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		IntPtr result = NativeMethods.DefWindowProc(windowHandle, WM.NCACTIVATE, wParam, new IntPtr(-1));
		handled = true;
		IsNCActive = wParam.ToInt32() != 0;
		return result;
	}

	[SecurityCritical]
	private static RECT AdjustWorkingAreaForAutoHide(IntPtr monitorContainingApplication, RECT area)
	{
		IntPtr taskBarHandleForMonitor = NativeMethods.GetTaskBarHandleForMonitor(monitorContainingApplication);
		if (taskBarHandleForMonitor == IntPtr.Zero)
		{
			return area;
		}
		APPBARDATA pData = default;
		pData.cbSize = Marshal.SizeOf(pData);
		pData.hWnd = taskBarHandleForMonitor;
		NativeMethods.SHAppBarMessage(5, ref pData);
		if (!Convert.ToBoolean(NativeMethods.SHAppBarMessage(4, ref pData)))
		{
			return area;
		}
		switch (pData.uEdge)
		{
		case 0:
			area.Left += 2;
			break;
		case 2:
			area.Right -= 2;
			break;
		case 1:
			area.Top += 2;
			break;
		case 3:
			area.Bottom -= 2;
			break;
		default:
			return area;
		}
		return area;
	}

	[SecurityCritical]
	private IntPtr _HandleNCCALCSIZE(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (dpiChanged)
		{
			dpiChanged = false;
			handled = !IgnoreTaskbarOnMaximize;
			return IntPtr.Zero;
		}
		if (MinimizeAnimation && _GetHwndState() == WindowState.Maximized)
		{
			IntPtr intPtr = NativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
			RECT rECT = (IgnoreTaskbarOnMaximize ? monitorInfo.rcMonitor : monitorInfo.rcWork);
			RECT rECT2 = (RECT)Marshal.PtrToStructure(lParam, typeof(RECT));
			rECT2.Left = rECT.Left;
			rECT2.Top = rECT.Top;
			rECT2.Right = rECT.Right;
			rECT2.Bottom = rECT.Bottom;
			if (monitorInfo.rcMonitor.Height == monitorInfo.rcWork.Height && monitorInfo.rcMonitor.Width == monitorInfo.rcWork.Width)
			{
				rECT2 = AdjustWorkingAreaForAutoHide(intPtr, rECT2);
			}
			Marshal.StructureToPtr(rECT2, lParam, fDeleteOld: true);
		}
		else if (TryToBeFlickerFree && _GetHwndState() == WindowState.Normal && wParam.ToInt32() != 0)
		{
			RECT structure = (RECT)Marshal.PtrToStructure(lParam, typeof(RECT));
			structure.Bottom++;
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
		}
		handled = true;
		IntPtr result = IntPtr.Zero;
		if (wParam.ToInt32() != 0)
		{
			result = new IntPtr(1792);
		}
		return result;
	}

	private HT _GetHTFromResizeGripDirection(ResizeGripDirection direction)
	{
		bool flag = AssociatedObject.FlowDirection == FlowDirection.RightToLeft;
		switch (direction)
		{
		case ResizeGripDirection.Bottom:
			return HT.BOTTOM;
		case ResizeGripDirection.BottomLeft:
			if (!flag)
			{
				return HT.BOTTOMLEFT;
			}
			return HT.BOTTOMRIGHT;
		case ResizeGripDirection.BottomRight:
			if (!flag)
			{
				return HT.BOTTOMRIGHT;
			}
			return HT.BOTTOMLEFT;
		case ResizeGripDirection.Left:
			if (!flag)
			{
				return HT.LEFT;
			}
			return HT.RIGHT;
		case ResizeGripDirection.Right:
			if (!flag)
			{
				return HT.RIGHT;
			}
			return HT.LEFT;
		case ResizeGripDirection.Top:
			return HT.TOP;
		case ResizeGripDirection.TopLeft:
			if (!flag)
			{
				return HT.TOPLEFT;
			}
			return HT.TOPRIGHT;
		case ResizeGripDirection.TopRight:
			if (!flag)
			{
				return HT.TOPRIGHT;
			}
			return HT.TOPLEFT;
		case ResizeGripDirection.Caption:
			return HT.CAPTION;
		default:
			return HT.NOWHERE;
		}
	}

	[SecurityCritical]
	private IntPtr _HandleNCPAINT(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleNCHITTEST(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		handled = true;
		DpiScale dpi = AssociatedObject.GetDpi();
		Point point = Utility.GetPoint(lParam);
		Rect deviceRectangle = _GetWindowRect();
		Point devicePoint = point;
		devicePoint.Offset(0.0 - deviceRectangle.X, 0.0 - deviceRectangle.Y);
		devicePoint = DpiHelper.DevicePixelsToLogical(devicePoint, dpi.DpiScaleX, dpi.DpiScaleY);
		HT hT = _HitTestNca(DpiHelper.DeviceRectToLogical(deviceRectangle, dpi.DpiScaleX, dpi.DpiScaleY), DpiHelper.DevicePixelsToLogical(point, dpi.DpiScaleX, dpi.DpiScaleY));
		if (hT != HT.CLIENT || AssociatedObject.ResizeMode == ResizeMode.CanResizeWithGrip)
		{
			IInputElement inputElement = AssociatedObject.InputHitTest(devicePoint);
			if (inputElement != null)
			{
				if (WindowChrome.GetIsHitTestVisibleInChrome(inputElement))
				{
					return new IntPtr(1);
				}
				ResizeGripDirection resizeGripDirection = WindowChrome.GetResizeGripDirection(inputElement);
				if (resizeGripDirection != ResizeGripDirection.None)
				{
					return new IntPtr((int)_GetHTFromResizeGripDirection(resizeGripDirection));
				}
			}
		}
		return new IntPtr((int)hT);
	}

	[SecurityCritical]
	private IntPtr _HandleNCRBUTTONUP(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (2 == (int)(Environment.Is64BitProcess ? wParam.ToInt64() : wParam.ToInt32()))
		{
			ControlzEx.Windows.Shell.SystemCommands.ShowSystemMenuPhysicalCoordinates(AssociatedObject, Utility.GetPoint(lParam));
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleSIZE(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		WindowState? assumeState = null;
		if ((Environment.Is64BitProcess ? wParam.ToInt64() : wParam.ToInt32()) == 2)
		{
			assumeState = WindowState.Maximized;
		}
		_UpdateSystemMenu(assumeState);
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleWINDOWPOSCHANGING(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		WINDOWPOS structure = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
		if (IgnoreTaskbarOnMaximize && _GetHwndState() == WindowState.Maximized && structure.flags == SWP.DRAWFRAME)
		{
			structure.flags = (SWP)0u;
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
			handled = true;
			return IntPtr.Zero;
		}
		if ((structure.flags & SWP.NOMOVE) != 0)
		{
			handled = false;
			return IntPtr.Zero;
		}
		Window window = AssociatedObject;
		if (window == null || hwndSource?.CompositionTarget == null)
		{
			handled = false;
			return IntPtr.Zero;
		}
		bool flag = false;
		Matrix transformToDevice = hwndSource.CompositionTarget.TransformToDevice;
		double num = window.MinWidth * transformToDevice.M11;
		double num2 = window.MinHeight * transformToDevice.M22;
		if ((double)structure.cx < num)
		{
			structure.cx = (int)num;
			flag = true;
		}
		if ((double)structure.cy < num2)
		{
			structure.cy = (int)num2;
			flag = true;
		}
		double num3 = window.MaxWidth * transformToDevice.M11;
		double num4 = window.MaxHeight * transformToDevice.M22;
		if ((double)structure.cx > num3 && num3 > 0.0)
		{
			structure.cx = (int)Math.Round(num3);
			flag = true;
		}
		if ((double)structure.cy > num4 && num4 > 0.0)
		{
			structure.cy = (int)Math.Round(num4);
			flag = true;
		}
		if (!flag)
		{
			handled = false;
			return IntPtr.Zero;
		}
		Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleWINDOWPOSCHANGED(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		_UpdateSystemMenu(null);
		WINDOWPOS value = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
		if (!value.Equals(previousWp))
		{
			previousWp = value;
			_SetRegion(value);
		}
		previousWp = value;
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleGETMINMAXINFO(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (IgnoreTaskbarOnMaximize && NativeMethods.IsZoomed(windowHandle))
		{
			MINMAXINFO structure = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));
			IntPtr intPtr = NativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (intPtr != IntPtr.Zero)
			{
				MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
				RECT rcWork = monitorInfo.rcWork;
				RECT rcMonitor = monitorInfo.rcMonitor;
				structure.ptMaxPosition.X = Math.Abs(rcWork.Left - rcMonitor.Left);
				structure.ptMaxPosition.Y = Math.Abs(rcWork.Top - rcMonitor.Top);
				structure.ptMaxSize.X = Math.Abs(monitorInfo.rcMonitor.Width);
				structure.ptMaxSize.Y = Math.Abs(monitorInfo.rcMonitor.Height);
				structure.ptMaxTrackSize.X = structure.ptMaxSize.X;
				structure.ptMaxTrackSize.Y = structure.ptMaxSize.Y;
			}
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleDWMCOMPOSITIONCHANGED(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		_UpdateFrameState(force: false);
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleENTERSIZEMOVEForAnimation(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (MinimizeAnimation)
		{
			_ModifyStyle(WS.CAPTION, WS.OVERLAPPED);
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleEXITSIZEMOVEForAnimation(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		if (MinimizeAnimation)
		{
			_ModifyStyle(WS.OVERLAPPED, WS.CAPTION);
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleMOVEForRealSize(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		WindowState windowState = _GetHwndState();
		if (windowState == WindowState.Maximized)
		{
			IntPtr intPtr = NativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (intPtr != IntPtr.Zero)
			{
				bool ignoreTaskbarOnMaximize = IgnoreTaskbarOnMaximize;
				MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(intPtr);
				RECT rECT = (ignoreTaskbarOnMaximize ? monitorInfo.rcMonitor : monitorInfo.rcWork);
				NativeMethods.SetWindowPos(windowHandle, IntPtr.Zero, rECT.Left, rECT.Top, rECT.Width, rECT.Height, SWP.ASYNCWINDOWPOS | SWP.DRAWFRAME | SWP.NOCOPYBITS);
			}
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private IntPtr _HandleDPICHANGED(WM uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
	{
		dpiChanged = true;
		if (_GetHwndState() == WindowState.Normal)
		{
			RECT structure = (RECT)Marshal.PtrToStructure(lParam, typeof(RECT));
			structure.Bottom++;
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
		}
		handled = false;
		return IntPtr.Zero;
	}

	[SecurityCritical]
	private bool _ModifyStyle(WS removeStyle, WS addStyle)
	{
		WS windowStyle = NativeMethods.GetWindowStyle(windowHandle);
		WS wS = (windowStyle & ~removeStyle) | addStyle;
		if (windowStyle == wS)
		{
			return false;
		}
		NativeMethods.SetWindowStyle(windowHandle, wS);
		return true;
	}

	[SecurityCritical]
	private WindowState _GetHwndState()
	{
		WINDOWPLACEMENT windowPlacement = NativeMethods.GetWindowPlacement(windowHandle);
		return windowPlacement.showCmd switch
		{
			SW.SHOWMINIMIZED => WindowState.Minimized, 
			SW.SHOWMAXIMIZED => WindowState.Maximized, 
			_ => WindowState.Normal, 
		};
	}

	[SecurityCritical]
	private Rect _GetWindowRect()
	{
		RECT windowRect = NativeMethods.GetWindowRect(windowHandle);
		return new Rect(windowRect.Left, windowRect.Top, windowRect.Width, windowRect.Height);
	}

	[SecurityCritical]
	private void _UpdateSystemMenu(WindowState? assumeState)
	{
		WindowState windowState = assumeState ?? _GetHwndState();
		if (!assumeState.HasValue && lastMenuState == windowState)
		{
			return;
		}
		lastMenuState = windowState;
		IntPtr systemMenu = NativeMethods.GetSystemMenu(windowHandle, bRevert: false);
		if (IntPtr.Zero != systemMenu)
		{
			WS windowStyle = NativeMethods.GetWindowStyle(windowHandle);
			bool flag = Utility.IsFlagSet((int)windowStyle, 131072);
			bool flag2 = Utility.IsFlagSet((int)windowStyle, 65536);
			bool flag3 = Utility.IsFlagSet((int)windowStyle, 262144);
			switch (windowState)
			{
			case WindowState.Maximized:
				NativeMethods.EnableMenuItem(systemMenu, SC.RESTORE, MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MOVE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.SIZE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MINIMIZE, (!flag) ? (MF.GRAYED | MF.DISABLED) : MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MAXIMIZE, MF.GRAYED | MF.DISABLED);
				break;
			case WindowState.Minimized:
				NativeMethods.EnableMenuItem(systemMenu, SC.RESTORE, MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MOVE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.SIZE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MINIMIZE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MAXIMIZE, (!flag2) ? (MF.GRAYED | MF.DISABLED) : MF.ENABLED);
				break;
			default:
				NativeMethods.EnableMenuItem(systemMenu, SC.RESTORE, MF.GRAYED | MF.DISABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MOVE, MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.SIZE, (!flag3) ? (MF.GRAYED | MF.DISABLED) : MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MINIMIZE, (!flag) ? (MF.GRAYED | MF.DISABLED) : MF.ENABLED);
				NativeMethods.EnableMenuItem(systemMenu, SC.MAXIMIZE, (!flag2) ? (MF.GRAYED | MF.DISABLED) : MF.ENABLED);
				break;
			}
		}
	}

	[SecurityCritical]
	private void _UpdateFrameState(bool force)
	{
		if (!(IntPtr.Zero == windowHandle) && !hwndSource.IsDisposed && force && !hwndSource.IsDisposed)
		{
			if (MinimizeAnimation)
			{
				_ModifyStyle(WS.OVERLAPPED, WS.CAPTION);
			}
			else
			{
				_ModifyStyle(WS.CAPTION, WS.OVERLAPPED);
			}
			NativeMethods.SetWindowPos(windowHandle, IntPtr.Zero, 0, 0, 0, 0, SWP.DRAWFRAME | SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOOWNERZORDER | SWP.NOSIZE | SWP.NOZORDER);
		}
	}

	[SecurityCritical]
	private void _ClearRegion()
	{
		NativeMethods.SetWindowRgn(windowHandle, IntPtr.Zero, NativeMethods.IsWindowVisible(windowHandle));
	}

	[SecurityCritical]
	private RECT _GetClientRectRelativeToWindowRect(IntPtr hWnd)
	{
		RECT windowRect = NativeMethods.GetWindowRect(hWnd);
		RECT clientRect = NativeMethods.GetClientRect(hWnd);
		POINT point = new POINT
		{
			X = 0,
			Y = 0
		};
		NativeMethods.ClientToScreen(hWnd, ref point);
		if (AssociatedObject.FlowDirection == FlowDirection.RightToLeft)
		{
			clientRect.Offset(windowRect.Right - point.X, point.Y - windowRect.Top);
		}
		else
		{
			clientRect.Offset(point.X - windowRect.Left, point.Y - windowRect.Top);
		}
		return clientRect;
	}

	[SecurityCritical]
	private void _SetRegion(WINDOWPOS? wp)
	{
		WINDOWPLACEMENT windowPlacement = NativeMethods.GetWindowPlacement(windowHandle);
		if (windowPlacement.showCmd == SW.SHOWMAXIMIZED)
		{
			RECT lprc;
			if (MinimizeAnimation)
			{
				lprc = _GetClientRectRelativeToWindowRect(windowHandle);
			}
			else
			{
				int num;
				int num2;
				if (wp.HasValue)
				{
					num = wp.Value.x;
					num2 = wp.Value.y;
				}
				else
				{
					Rect rect = _GetWindowRect();
					num = (int)rect.Left;
					num2 = (int)rect.Top;
				}
				IntPtr hMonitor = NativeMethods.MonitorFromWindow(windowHandle, MonitorOptions.MONITOR_DEFAULTTONEAREST);
				MONITORINFO monitorInfo = NativeMethods.GetMonitorInfo(hMonitor);
				lprc = (IgnoreTaskbarOnMaximize ? monitorInfo.rcMonitor : monitorInfo.rcWork);
				lprc.Offset(-num, -num2);
			}
			IntPtr gdiObject = IntPtr.Zero;
			try
			{
				gdiObject = NativeMethods.CreateRectRgnIndirect(lprc);
				NativeMethods.SetWindowRgn(windowHandle, gdiObject, NativeMethods.IsWindowVisible(windowHandle));
				gdiObject = IntPtr.Zero;
				return;
			}
			finally
			{
				Utility.SafeDeleteObject(ref gdiObject);
			}
		}
		Size size;
		if (wp.HasValue && !Utility.IsFlagSet((int)wp.Value.flags, 1) && wp.Value.cx >= 0 && wp.Value.cy >= 0)
		{
			size = new Size(wp.Value.cx, wp.Value.cy);
		}
		else
		{
			if (wp.HasValue && _lastRegionWindowState == AssociatedObject.WindowState)
			{
				return;
			}
			size = _GetWindowRect().Size;
		}
		bool flag = _lastRegionWindowState != AssociatedObject.WindowState;
		_lastRegionWindowState = AssociatedObject.WindowState;
		IntPtr gdiObject2 = IntPtr.Zero;
		try
		{
			if (flag)
			{
				gdiObject2 = _CreateRectRgn(new Rect(size));
			}
			NativeMethods.SetWindowRgn(windowHandle, gdiObject2, NativeMethods.IsWindowVisible(windowHandle));
			gdiObject2 = IntPtr.Zero;
		}
		finally
		{
			Utility.SafeDeleteObject(ref gdiObject2);
		}
	}

	[SecurityCritical]
	private static IntPtr _CreateRectRgn(Rect region)
	{
		return NativeMethods.CreateRectRgn((int)Math.Floor(region.Left), (int)Math.Floor(region.Top), (int)Math.Ceiling(region.Right), (int)Math.Ceiling(region.Bottom));
	}

	private HT _HitTestNca(Rect windowPosition, Point mousePosition)
	{
		int num = 1;
		int num2 = 1;
		bool flag = false;
		Thickness resizeBorderThickness = ResizeBorderThickness;
		if (mousePosition.Y >= windowPosition.Top && mousePosition.Y < windowPosition.Top + resizeBorderThickness.Top)
		{
			flag = mousePosition.Y < windowPosition.Top + resizeBorderThickness.Top;
			num = 0;
		}
		else if (mousePosition.Y < windowPosition.Bottom && mousePosition.Y >= windowPosition.Bottom - (double)(int)resizeBorderThickness.Bottom)
		{
			num = 2;
		}
		if (mousePosition.X >= windowPosition.Left && mousePosition.X < windowPosition.Left + (double)(int)resizeBorderThickness.Left)
		{
			num2 = 0;
		}
		else if (mousePosition.X < windowPosition.Right && mousePosition.X >= windowPosition.Right - resizeBorderThickness.Right)
		{
			num2 = 2;
		}
		if (num == 0 && num2 != 1 && !flag)
		{
			num = 1;
		}
		HT hT = hitTestBorders[num, num2];
		if (hT == HT.TOP && !flag)
		{
			hT = HT.CAPTION;
		}
		return hT;
	}

	[SecurityCritical]
	private void _RestoreStandardChromeState(bool isClosing)
	{
		VerifyAccess();
		if (!isClosing && !hwndSource.IsDisposed && hwndSource.RootVisual != null)
		{
			_RestoreHrgn();
			AssociatedObject.InvalidateMeasure();
		}
	}

	[SecurityCritical]
	private void _RestoreHrgn()
	{
		_ClearRegion();
		NativeMethods.SetWindowPos(windowHandle, IntPtr.Zero, 0, 0, 0, 0, SWP.DRAWFRAME | SWP.NOACTIVATE | SWP.NOMOVE | SWP.NOOWNERZORDER | SWP.NOSIZE | SWP.NOZORDER);
	}
}
