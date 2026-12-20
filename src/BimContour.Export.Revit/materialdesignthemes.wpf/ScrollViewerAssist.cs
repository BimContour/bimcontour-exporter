using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace MaterialDesignThemes.Wpf;

internal static class ScrollViewerAssist
{
	internal static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.RegisterAttached("SyncHorizontalOffset", typeof(double), typeof(ScrollViewerAssist), new PropertyMetadata(0.0, OnSyncHorizontalOffsetChanged));

	public static readonly DependencyProperty IsAutoHideEnabledProperty = DependencyProperty.RegisterAttached("IsAutoHideEnabled", typeof(bool), typeof(ScrollViewerAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty CornerRectangleVisibilityProperty = DependencyProperty.RegisterAttached("CornerRectangleVisibility", typeof(Visibility), typeof(ScrollViewerAssist), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty ShowSeparatorsProperty = DependencyProperty.RegisterAttached("ShowSeparators", typeof(bool), typeof(ScrollViewerAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty IgnorePaddingProperty = DependencyProperty.RegisterAttached("IgnorePadding", typeof(bool), typeof(ScrollViewerAssist), new PropertyMetadata(true));

	private static readonly DependencyProperty HorizontalScrollHookProperty = DependencyProperty.RegisterAttached("HorizontalScrollHook", typeof(HwndSourceHook), typeof(ScrollViewerAssist), new PropertyMetadata(null));

	private static readonly DependencyProperty HorizontalScrollSourceProperty = DependencyProperty.RegisterAttached("HorizontalScrollSource", typeof(HwndSource), typeof(ScrollViewerAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty SupportHorizontalScrollProperty = DependencyProperty.RegisterAttached("SupportHorizontalScroll", typeof(bool), typeof(ScrollViewerAssist), new PropertyMetadata(false, OnSupportHorizontalScrollChanged));

	public static readonly DependencyProperty BubbleVerticalScrollProperty = DependencyProperty.RegisterAttached("BubbleVerticalScroll", typeof(bool), typeof(ScrollViewerAssist), new PropertyMetadata(false, OnBubbleVerticalScrollChanged));

	private static void OnSyncHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ScrollViewer)?.ScrollToHorizontalOffset((double)e.NewValue);
	}

	internal static void SetSyncHorizontalOffset(DependencyObject element, double value)
	{
		element.SetValue(HorizontalOffsetProperty, value);
	}

	internal static double GetSyncHorizontalOffset(DependencyObject element)
	{
		return (double)element.GetValue(HorizontalOffsetProperty);
	}

	public static void SetIsAutoHideEnabled(DependencyObject element, bool value)
	{
		element.SetValue(IsAutoHideEnabledProperty, value);
	}

	public static bool GetIsAutoHideEnabled(DependencyObject element)
	{
		return (bool)element.GetValue(IsAutoHideEnabledProperty);
	}

	public static void SetCornerRectangleVisibility(DependencyObject element, Visibility value)
	{
		element.SetValue(CornerRectangleVisibilityProperty, value);
	}

	public static Visibility GetCornerRectangleVisibility(DependencyObject element)
	{
		return (Visibility)element.GetValue(CornerRectangleVisibilityProperty);
	}

	public static void SetShowSeparators(DependencyObject element, bool value)
	{
		element.SetValue(ShowSeparatorsProperty, value);
	}

	public static bool GetShowSeparators(DependencyObject element)
	{
		return (bool)element.GetValue(ShowSeparatorsProperty);
	}

	public static void SetIgnorePadding(DependencyObject element, bool value)
	{
		element.SetValue(IgnorePaddingProperty, value);
	}

	public static bool GetIgnorePadding(DependencyObject element)
	{
		return (bool)element.GetValue(IgnorePaddingProperty);
	}

	private static void OnSupportHorizontalScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer scrollViewer)
		{
			if (scrollViewer.IsLoaded)
			{
				DoOnLoaded(scrollViewer);
				return;
			}
			WeakEventManager<ScrollViewer, RoutedEventArgs>.AddHandler(scrollViewer, "Loaded", OnLoaded);
			WeakEventManager<ScrollViewer, RoutedEventArgs>.AddHandler(scrollViewer, "Unloaded", OnUnloaded);
		}
		static void DoOnLoaded(ScrollViewer sv)
		{
			if (GetSupportHorizontalScroll(sv))
			{
				RegisterHook(sv);
			}
			else
			{
				RemoveHook(sv);
			}
		}
		static void OnLoaded(object? sender, RoutedEventArgs e2)
		{
			if (sender is ScrollViewer sv)
			{
				DoOnLoaded(sv);
			}
		}
		static void OnUnloaded(object? sender, RoutedEventArgs e2)
		{
			if (sender is ScrollViewer scrollViewer2)
			{
				RemoveHook(scrollViewer2);
			}
		}
		static void RegisterHook(ScrollViewer scrollViewer2)
		{
			RemoveHook(scrollViewer2);
			if (PresentationSource.FromVisual(scrollViewer2) is HwndSource hwndSource)
			{
				HwndSourceHook hwndSourceHook = Hook;
				scrollViewer2.SetValue(HorizontalScrollSourceProperty, hwndSource);
				scrollViewer2.SetValue(HorizontalScrollHookProperty, hwndSourceHook);
				hwndSource.AddHook(hwndSourceHook);
			}
			IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
			{
				if (msg == 526)
				{
					int tilt = (short)((wParam.ToInt64() >> 16) & 0xFFFF);
					OnMouseTilt(tilt);
					return (IntPtr)1;
				}
				return IntPtr.Zero;
			}
			void OnMouseTilt(int tilt)
			{
				scrollViewer2.ScrollToHorizontalOffset(scrollViewer2.HorizontalOffset + (double)tilt);
			}
		}
		static void RemoveHook(ScrollViewer scrollViewer2)
		{
			if (scrollViewer2.GetValue(HorizontalScrollHookProperty) is HwndSourceHook hook && scrollViewer2.GetValue(HorizontalScrollSourceProperty) is HwndSource hwndSource)
			{
				hwndSource.RemoveHook(hook);
				scrollViewer2.SetValue(HorizontalScrollHookProperty, null);
			}
		}
	}

	private static void OnBubbleVerticalScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer scrollViewer)
		{
			if (scrollViewer.IsLoaded)
			{
				DoOnLoaded(scrollViewer);
				return;
			}
			WeakEventManager<ScrollViewer, RoutedEventArgs>.AddHandler(scrollViewer, "Loaded", OnLoaded);
			WeakEventManager<ScrollViewer, RoutedEventArgs>.AddHandler(scrollViewer, "Unloaded", OnUnloaded);
		}
		static void DoOnLoaded(ScrollViewer sv)
		{
			if (GetBubbleVerticalScroll(sv))
			{
				RegisterHook(sv);
			}
			else
			{
				RemoveHook(sv);
			}
		}
		static void HandleMouseWheel(object sender, MouseWheelEventArgs e2)
		{
			if (((ScrollViewer)sender).GetVisualAncestry().Skip(1).FirstOrDefault() is UIElement uIElement)
			{
				e2.Handled = true;
				MouseWheelEventArgs e3 = new MouseWheelEventArgs(e2.MouseDevice, e2.Timestamp, e2.Delta)
				{
					RoutedEvent = UIElement.MouseWheelEvent,
					Source = sender
				};
				uIElement.RaiseEvent(e3);
			}
		}
		static void OnLoaded(object? sender, RoutedEventArgs e2)
		{
			if (sender is ScrollViewer sv)
			{
				DoOnLoaded(sv);
			}
		}
		static void OnUnloaded(object? sender, RoutedEventArgs e2)
		{
			if (sender is ScrollViewer scrollViewer2)
			{
				RemoveHook(scrollViewer2);
			}
		}
		static void RegisterHook(ScrollViewer scrollViewer2)
		{
			RemoveHook(scrollViewer2);
			scrollViewer2.AddHandler(UIElement.MouseWheelEvent, new RoutedEventHandler(ScrollViewerOnMouseWheel), handledEventsToo: true);
		}
		static void RemoveHook(ScrollViewer scrollViewer2)
		{
			scrollViewer2.RemoveHandler(UIElement.MouseWheelEvent, new RoutedEventHandler(ScrollViewerOnMouseWheel));
		}
		static void ScrollViewerOnMouseWheel(object sender, RoutedEventArgs e2)
		{
			HandleMouseWheel(sender, (MouseWheelEventArgs)e2);
		}
	}

	public static void SetSupportHorizontalScroll(DependencyObject element, bool value)
	{
		element.SetValue(SupportHorizontalScrollProperty, value);
	}

	public static bool GetSupportHorizontalScroll(DependencyObject element)
	{
		return (bool)element.GetValue(SupportHorizontalScrollProperty);
	}

	public static void SetBubbleVerticalScroll(DependencyObject element, bool value)
	{
		element.SetValue(BubbleVerticalScrollProperty, value);
	}

	public static bool GetBubbleVerticalScroll(DependencyObject element)
	{
		return (bool)element.GetValue(BubbleVerticalScrollProperty);
	}
}
