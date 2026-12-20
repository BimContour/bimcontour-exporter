using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using ControlzEx.Native;
using ControlzEx.Standard;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class CustomValidationPopup : Popup
{
	private Window hostWindow;

	private ScrollViewer scrollViewer;

	private MetroContentControl metroContentControl;

	private TransitioningContentControl transitioningContentControl;

	private Flyout flyout;

	public static readonly DependencyProperty CloseOnMouseLeftButtonDownProperty = DependencyProperty.Register("CloseOnMouseLeftButtonDown", typeof(bool), typeof(CustomValidationPopup), new PropertyMetadata(BooleanBoxes.TrueBox));

	public static readonly DependencyProperty ShowValidationErrorOnMouseOverProperty = DependencyProperty.RegisterAttached("ShowValidationErrorOnMouseOver", typeof(bool), typeof(CustomValidationPopup), new PropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty AdornedElementProperty = DependencyProperty.Register("AdornedElement", typeof(UIElement), typeof(CustomValidationPopup), new PropertyMetadata((object)null));

	private static readonly DependencyPropertyKey CanShowPropertyKey = DependencyProperty.RegisterReadOnly("CanShow", typeof(bool), typeof(CustomValidationPopup), new PropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty CanShowProperty = CanShowPropertyKey.DependencyProperty;

	private bool? appliedTopMost;

	public bool CloseOnMouseLeftButtonDown
	{
		get
		{
			return (bool)GetValue(CloseOnMouseLeftButtonDownProperty);
		}
		set
		{
			SetValue(CloseOnMouseLeftButtonDownProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowValidationErrorOnMouseOver
	{
		get
		{
			return (bool)GetValue(ShowValidationErrorOnMouseOverProperty);
		}
		set
		{
			SetValue(ShowValidationErrorOnMouseOverProperty, BooleanBoxes.Box(value));
		}
	}

	public UIElement AdornedElement
	{
		get
		{
			return (UIElement)GetValue(AdornedElementProperty);
		}
		set
		{
			SetValue(AdornedElementProperty, value);
		}
	}

	public bool CanShow
	{
		get
		{
			return (bool)GetValue(CanShowProperty);
		}
		protected set
		{
			SetValue(CanShowPropertyKey, BooleanBoxes.Box(value));
		}
	}

	public CustomValidationPopup()
	{
		Loaded += CustomValidationPopup_Loaded;
		Opened += CustomValidationPopup_Opened;
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (CloseOnMouseLeftButtonDown)
		{
			SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.FalseBox);
			return;
		}
		UIElement adornedElement = AdornedElement;
		if (adornedElement != null && ValidationHelper.GetCloseOnMouseLeftButtonDown(adornedElement))
		{
			SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.FalseBox);
		}
		else
		{
			e.Handled = true;
		}
	}

	private void CustomValidationPopup_Loaded(object sender, RoutedEventArgs e)
	{
		UIElement adornedElement = AdornedElement;
		if (adornedElement == null)
		{
			return;
		}
		hostWindow = Window.GetWindow(adornedElement);
		if (hostWindow != null)
		{
			SetValue(CanShowPropertyKey, BooleanBoxes.FalseBox);
			bool flag = true;
			if (scrollViewer != null)
			{
				scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
			}
			scrollViewer = adornedElement.GetVisualAncestor<ScrollViewer>();
			if (scrollViewer != null)
			{
				scrollViewer.ScrollChanged += ScrollViewer_ScrollChanged;
			}
			if (metroContentControl != null)
			{
				metroContentControl.TransitionStarted -= OnTransitionStarted;
				metroContentControl.TransitionCompleted -= OnTransitionCompleted;
			}
			metroContentControl = adornedElement.TryFindParent<MetroContentControl>();
			if (metroContentControl != null)
			{
				flag = !metroContentControl.TransitionsEnabled || !metroContentControl.IsTransitioning;
				metroContentControl.TransitionStarted += OnTransitionStarted;
				metroContentControl.TransitionCompleted += OnTransitionCompleted;
			}
			if (transitioningContentControl != null)
			{
				transitioningContentControl.TransitionCompleted -= OnTransitionCompleted;
			}
			transitioningContentControl = adornedElement.TryFindParent<TransitioningContentControl>();
			if (transitioningContentControl != null)
			{
				flag = flag && (transitioningContentControl.CurrentTransition == null || !transitioningContentControl.IsTransitioning);
				transitioningContentControl.TransitionCompleted += OnTransitionCompleted;
			}
			if (flyout != null)
			{
				flyout.OpeningFinished -= Flyout_OpeningFinished;
				flyout.IsOpenChanged -= Flyout_IsOpenChanged;
				flyout.ClosingFinished -= Flyout_ClosingFinished;
			}
			flyout = adornedElement.TryFindParent<Flyout>();
			if (flyout != null)
			{
				flag = flag && (!flyout.AreAnimationsEnabled || flyout.IsShown);
				flyout.OpeningFinished += Flyout_OpeningFinished;
				flyout.IsOpenChanged += Flyout_IsOpenChanged;
				flyout.ClosingFinished += Flyout_ClosingFinished;
			}
			hostWindow.LocationChanged -= OnSizeOrLocationChanged;
			hostWindow.LocationChanged += OnSizeOrLocationChanged;
			hostWindow.SizeChanged -= OnSizeOrLocationChanged;
			hostWindow.SizeChanged += OnSizeOrLocationChanged;
			hostWindow.StateChanged -= OnHostWindowStateChanged;
			hostWindow.StateChanged += OnHostWindowStateChanged;
			hostWindow.Activated -= OnHostWindowActivated;
			hostWindow.Activated += OnHostWindowActivated;
			hostWindow.Deactivated -= OnHostWindowDeactivated;
			hostWindow.Deactivated += OnHostWindowDeactivated;
			if (PlacementTarget is FrameworkElement frameworkElement)
			{
				frameworkElement.SizeChanged -= OnSizeOrLocationChanged;
				frameworkElement.SizeChanged += OnSizeOrLocationChanged;
			}
			RefreshPosition();
			SetValue(CanShowPropertyKey, BooleanBoxes.Box(flag));
			OnLoaded();
			Unloaded -= CustomValidationPopup_Unloaded;
			Unloaded += CustomValidationPopup_Unloaded;
		}
	}

	private void Flyout_OpeningFinished(object sender, RoutedEventArgs e)
	{
		RefreshPosition();
		UIElement adornedElement = AdornedElement;
		bool value = Validation.GetHasError(adornedElement) && adornedElement.IsKeyboardFocusWithin;
		SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.Box(value));
		SetValue(CanShowPropertyKey, BooleanBoxes.TrueBox);
	}

	private void Flyout_IsOpenChanged(object sender, RoutedEventArgs e)
	{
		RefreshPosition();
		SetValue(CanShowPropertyKey, BooleanBoxes.FalseBox);
	}

	private void Flyout_ClosingFinished(object sender, RoutedEventArgs e)
	{
		RefreshPosition();
		SetValue(CanShowPropertyKey, BooleanBoxes.FalseBox);
	}

	private void OnTransitionStarted(object sender, RoutedEventArgs e)
	{
		RefreshPosition();
		SetValue(CanShowPropertyKey, BooleanBoxes.FalseBox);
	}

	private void OnTransitionCompleted(object sender, RoutedEventArgs e)
	{
		RefreshPosition();
		UIElement adornedElement = AdornedElement;
		bool value = Validation.GetHasError(adornedElement) && adornedElement.IsKeyboardFocusWithin;
		SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.Box(value));
		SetValue(CanShowPropertyKey, BooleanBoxes.TrueBox);
	}

	private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (e.VerticalChange > 0.0 || e.VerticalChange < 0.0 || e.HorizontalChange > 0.0 || e.HorizontalChange < 0.0)
		{
			RefreshPosition();
			if (IsElementVisible(AdornedElement as FrameworkElement, scrollViewer))
			{
				UIElement adornedElement = AdornedElement;
				bool value = Validation.GetHasError(adornedElement) && adornedElement.IsKeyboardFocusWithin;
				SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.Box(value));
			}
			else
			{
				SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.FalseBox);
			}
		}
	}

	private static bool IsElementVisible(FrameworkElement element, FrameworkElement container)
	{
		if (element == null || container == null || !element.IsVisible)
		{
			return false;
		}
		Rect rect = element.TransformToAncestor(container).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
		return new Rect(0.0, 0.0, container.ActualWidth, container.ActualHeight).IntersectsWith(rect);
	}

	private void CustomValidationPopup_Opened(object sender, EventArgs e)
	{
		SetTopmostState(isTop: true);
	}

	private void OnHostWindowActivated(object sender, EventArgs e)
	{
		SetTopmostState(isTop: true);
	}

	private void OnHostWindowDeactivated(object sender, EventArgs e)
	{
		SetTopmostState(isTop: false);
	}

	private void CustomValidationPopup_Unloaded(object sender, RoutedEventArgs e)
	{
		OnUnLoaded();
		if (PlacementTarget is FrameworkElement frameworkElement)
		{
			frameworkElement.SizeChanged -= OnSizeOrLocationChanged;
		}
		if (hostWindow != null)
		{
			hostWindow.LocationChanged -= OnSizeOrLocationChanged;
			hostWindow.SizeChanged -= OnSizeOrLocationChanged;
			hostWindow.StateChanged -= OnHostWindowStateChanged;
			hostWindow.Activated -= OnHostWindowActivated;
			hostWindow.Deactivated -= OnHostWindowDeactivated;
		}
		if (scrollViewer != null)
		{
			scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
		}
		if (metroContentControl != null)
		{
			metroContentControl.TransitionStarted -= OnTransitionStarted;
			metroContentControl.TransitionCompleted -= OnTransitionCompleted;
		}
		if (transitioningContentControl != null)
		{
			transitioningContentControl.TransitionCompleted -= OnTransitionCompleted;
		}
		if (flyout != null)
		{
			flyout.OpeningFinished -= Flyout_OpeningFinished;
			flyout.IsOpenChanged -= Flyout_IsOpenChanged;
			flyout.ClosingFinished -= Flyout_ClosingFinished;
		}
		Unloaded -= CustomValidationPopup_Unloaded;
		Opened -= CustomValidationPopup_Opened;
		hostWindow = null;
	}

	protected virtual void OnLoaded()
	{
	}

	protected virtual void OnUnLoaded()
	{
	}

	private void OnHostWindowStateChanged(object sender, EventArgs e)
	{
		if (hostWindow != null && hostWindow.WindowState != WindowState.Minimized)
		{
			UIElement adornedElement = AdornedElement;
			if (adornedElement != null)
			{
				PopupAnimation = PopupAnimation.None;
				SetCurrentValue(Popup.IsOpenProperty, BooleanBoxes.FalseBox);
				object value = adornedElement.GetValue(Validation.ErrorTemplateProperty);
				adornedElement.SetValue(Validation.ErrorTemplateProperty, null);
				adornedElement.SetValue(Validation.ErrorTemplateProperty, value);
			}
		}
	}

	private void OnSizeOrLocationChanged(object sender, EventArgs e)
	{
		RefreshPosition();
	}

	private void RefreshPosition()
	{
		double horizontalOffset = HorizontalOffset;
		SetCurrentValue(Popup.HorizontalOffsetProperty, horizontalOffset + 1.0);
		SetCurrentValue(Popup.HorizontalOffsetProperty, horizontalOffset);
	}

	private void SetTopmostState(bool isTop)
	{
		if ((!appliedTopMost.HasValue || appliedTopMost != isTop) && Child != null && PresentationSource.FromVisual(Child) is HwndSource { Handle: var handle } && UnsafeNativeMethods.GetWindowRect(handle, out var lpRect))
		{
			int left = lpRect.Left;
			int top = lpRect.Top;
			int width = lpRect.Width;
			int height = lpRect.Height;
			if (isTop)
			{
				NativeMethods.SetWindowPos(handle, Constants.HWND_TOPMOST, left, top, width, height, SWP.TOPMOST);
			}
			else
			{
				NativeMethods.SetWindowPos(handle, Constants.HWND_BOTTOM, left, top, width, height, SWP.TOPMOST);
				NativeMethods.SetWindowPos(handle, Constants.HWND_TOP, left, top, width, height, SWP.TOPMOST);
				NativeMethods.SetWindowPos(handle, Constants.HWND_NOTOPMOST, left, top, width, height, SWP.TOPMOST);
			}
			appliedTopMost = isTop;
		}
	}
}
