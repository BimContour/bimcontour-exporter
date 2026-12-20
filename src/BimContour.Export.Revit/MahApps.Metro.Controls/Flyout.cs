using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using ControlzEx;
using ControlzEx.Theming;
using MahApps.Metro.Automation.Peers;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Root", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_Header", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_Content", Type = typeof(FrameworkElement))]
internal class Flyout : HeaderedContentControl
{
	public static readonly RoutedEvent IsOpenChangedEvent;

	public static readonly RoutedEvent OpeningFinishedEvent;

	public static readonly RoutedEvent ClosingFinishedEvent;

	public static readonly DependencyProperty PositionProperty;

	public static readonly DependencyProperty IsPinnedProperty;

	public static readonly DependencyProperty IsOpenProperty;

	private static readonly DependencyPropertyKey IsShownPropertyKey;

	public static readonly DependencyProperty IsShownProperty;

	public static readonly DependencyProperty AnimateOnPositionChangeProperty;

	public static readonly DependencyProperty AnimateOpacityProperty;

	public static readonly DependencyProperty IsModalProperty;

	public static readonly DependencyProperty CloseCommandProperty;

	public static readonly DependencyProperty CloseCommandParameterProperty;

	public static readonly DependencyProperty ThemeProperty;

	public static readonly DependencyProperty ExternalCloseButtonProperty;

	public static readonly DependencyProperty CloseButtonVisibilityProperty;

	public static readonly DependencyProperty CloseButtonIsCancelProperty;

	public static readonly DependencyProperty TitleVisibilityProperty;

	public static readonly DependencyProperty AreAnimationsEnabledProperty;

	public static readonly DependencyProperty FocusedElementProperty;

	public static readonly DependencyProperty AllowFocusElementProperty;

	public static readonly DependencyProperty IsAutoCloseEnabledProperty;

	public static readonly DependencyProperty AutoCloseIntervalProperty;

	private static readonly DependencyPropertyKey OwnerPropertyKey;

	public static readonly DependencyProperty OwnerProperty;

	private DispatcherTimer autoCloseTimer;

	private FrameworkElement flyoutRoot;

	private Storyboard showStoryboard;

	private Storyboard hideStoryboard;

	private SplineDoubleKeyFrame hideFrame;

	private SplineDoubleKeyFrame hideFrameY;

	private SplineDoubleKeyFrame showFrame;

	private SplineDoubleKeyFrame showFrameY;

	private SplineDoubleKeyFrame fadeOutFrame;

	private FrameworkElement flyoutHeader;

	private FrameworkElement flyoutContent;

	private MetroWindow parentWindow;

	public Position Position
	{
		get
		{
			return (Position)GetValue(PositionProperty);
		}
		set
		{
			SetValue(PositionProperty, value);
		}
	}

	public bool IsPinned
	{
		get
		{
			return (bool)GetValue(IsPinnedProperty);
		}
		set
		{
			SetValue(IsPinnedProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsOpen
	{
		get
		{
			return (bool)GetValue(IsOpenProperty);
		}
		set
		{
			SetValue(IsOpenProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsShown
	{
		get
		{
			return (bool)GetValue(IsShownProperty);
		}
		protected set
		{
			SetValue(IsShownPropertyKey, BooleanBoxes.Box(value));
		}
	}

	public bool AnimateOnPositionChange
	{
		get
		{
			return (bool)GetValue(AnimateOnPositionChangeProperty);
		}
		set
		{
			SetValue(AnimateOnPositionChangeProperty, BooleanBoxes.Box(value));
		}
	}

	public bool AnimateOpacity
	{
		get
		{
			return (bool)GetValue(AnimateOpacityProperty);
		}
		set
		{
			SetValue(AnimateOpacityProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsModal
	{
		get
		{
			return (bool)GetValue(IsModalProperty);
		}
		set
		{
			SetValue(IsModalProperty, BooleanBoxes.Box(value));
		}
	}

	public ICommand CloseCommand
	{
		get
		{
			return (ICommand)GetValue(CloseCommandProperty);
		}
		set
		{
			SetValue(CloseCommandProperty, value);
		}
	}

	public object CloseCommandParameter
	{
		get
		{
			return GetValue(CloseCommandParameterProperty);
		}
		set
		{
			SetValue(CloseCommandParameterProperty, value);
		}
	}

	public FlyoutTheme Theme
	{
		get
		{
			return (FlyoutTheme)GetValue(ThemeProperty);
		}
		set
		{
			SetValue(ThemeProperty, value);
		}
	}

	public MouseButton ExternalCloseButton
	{
		get
		{
			return (MouseButton)GetValue(ExternalCloseButtonProperty);
		}
		set
		{
			SetValue(ExternalCloseButtonProperty, value);
		}
	}

	public Visibility CloseButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(CloseButtonVisibilityProperty);
		}
		set
		{
			SetValue(CloseButtonVisibilityProperty, value);
		}
	}

	public bool CloseButtonIsCancel
	{
		get
		{
			return (bool)GetValue(CloseButtonIsCancelProperty);
		}
		set
		{
			SetValue(CloseButtonIsCancelProperty, BooleanBoxes.Box(value));
		}
	}

	public Visibility TitleVisibility
	{
		get
		{
			return (Visibility)GetValue(TitleVisibilityProperty);
		}
		set
		{
			SetValue(TitleVisibilityProperty, value);
		}
	}

	public bool AreAnimationsEnabled
	{
		get
		{
			return (bool)GetValue(AreAnimationsEnabledProperty);
		}
		set
		{
			SetValue(AreAnimationsEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public FrameworkElement FocusedElement
	{
		get
		{
			return (FrameworkElement)GetValue(FocusedElementProperty);
		}
		set
		{
			SetValue(FocusedElementProperty, value);
		}
	}

	public bool AllowFocusElement
	{
		get
		{
			return (bool)GetValue(AllowFocusElementProperty);
		}
		set
		{
			SetValue(AllowFocusElementProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsAutoCloseEnabled
	{
		get
		{
			return (bool)GetValue(IsAutoCloseEnabledProperty);
		}
		set
		{
			SetValue(IsAutoCloseEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public long AutoCloseInterval
	{
		get
		{
			return (long)GetValue(AutoCloseIntervalProperty);
		}
		set
		{
			SetValue(AutoCloseIntervalProperty, value);
		}
	}

	public FlyoutsControl Owner
	{
		get
		{
			return (FlyoutsControl)GetValue(OwnerProperty);
		}
		protected set
		{
			SetValue(OwnerPropertyKey, value);
		}
	}

	private MetroWindow ParentWindow => parentWindow ?? (parentWindow = this.TryFindParent<MetroWindow>());

	internal PropertyChangeNotifier IsOpenPropertyChangeNotifier { get; set; }

	internal PropertyChangeNotifier ThemePropertyChangeNotifier { get; set; }

	public event RoutedEventHandler IsOpenChanged
	{
		add
		{
			AddHandler(IsOpenChangedEvent, value);
		}
		remove
		{
			RemoveHandler(IsOpenChangedEvent, value);
		}
	}

	public event RoutedEventHandler OpeningFinished
	{
		add
		{
			AddHandler(OpeningFinishedEvent, value);
		}
		remove
		{
			RemoveHandler(OpeningFinishedEvent, value);
		}
	}

	public event RoutedEventHandler ClosingFinished
	{
		add
		{
			AddHandler(ClosingFinishedEvent, value);
		}
		remove
		{
			RemoveHandler(ClosingFinishedEvent, value);
		}
	}

	private static void OnPositionPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		Flyout flyout = (Flyout)dependencyObject;
		bool isOpen = flyout.IsOpen;
		if (isOpen && flyout.AnimateOnPositionChange)
		{
			flyout.ApplyAnimation((Position)e.NewValue, flyout.AnimateOpacity);
			VisualStateManager.GoToState(flyout, "Hide", useTransitions: true);
		}
		else
		{
			flyout.ApplyAnimation((Position)e.NewValue, flyout.AnimateOpacity, resetShowFrame: false);
		}
		if (isOpen && flyout.AnimateOnPositionChange)
		{
			flyout.ApplyAnimation((Position)e.NewValue, flyout.AnimateOpacity);
			VisualStateManager.GoToState(flyout, "Show", useTransitions: true);
		}
	}

	private static void OnIsOpenPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		Flyout flyout = (Flyout)dependencyObject;
		Action method = () =>
		{
			if (e.NewValue != e.OldValue)
			{
				if (flyout.AreAnimationsEnabled)
				{
					if ((bool)e.NewValue)
					{
						if (flyout.hideStoryboard != null)
						{
							flyout.hideStoryboard.Completed -= flyout.HideStoryboardCompleted;
						}
						flyout.Visibility = Visibility.Visible;
						flyout.ApplyAnimation(flyout.Position, flyout.AnimateOpacity);
						flyout.TryFocusElement();
						if (flyout.showStoryboard != null)
						{
							flyout.showStoryboard.Completed += flyout.ShowStoryboardCompleted;
						}
						else
						{
							flyout.Shown();
						}
						if (flyout.IsAutoCloseEnabled)
						{
							flyout.StartAutoCloseTimer();
						}
					}
					else
					{
						if (flyout.showStoryboard != null)
						{
							flyout.showStoryboard.Completed -= flyout.ShowStoryboardCompleted;
						}
						flyout.StopAutoCloseTimer();
						flyout.SetValue(IsShownPropertyKey, BooleanBoxes.FalseBox);
						if (flyout.hideStoryboard != null)
						{
							flyout.hideStoryboard.Completed += flyout.HideStoryboardCompleted;
						}
						else
						{
							flyout.Hide();
						}
					}
					VisualStateManager.GoToState(flyout, (!(bool)e.NewValue) ? "Hide" : "Show", useTransitions: true);
				}
				else
				{
					if ((bool)e.NewValue)
					{
						flyout.Visibility = Visibility.Visible;
						flyout.TryFocusElement();
						flyout.Shown();
						if (flyout.IsAutoCloseEnabled)
						{
							flyout.StartAutoCloseTimer();
						}
					}
					else
					{
						flyout.StopAutoCloseTimer();
						flyout.SetValue(IsShownPropertyKey, BooleanBoxes.FalseBox);
						flyout.Hide();
					}
					VisualStateManager.GoToState(flyout, (!(bool)e.NewValue) ? "HideDirect" : "ShowDirect", useTransitions: true);
				}
			}
			flyout.RaiseEvent(new RoutedEventArgs(IsOpenChangedEvent));
		};
		flyout.Dispatcher.BeginInvoke(DispatcherPriority.Background, method);
	}

	private static void OnIsAutoCloseEnabledPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		Flyout flyout = (Flyout)dependencyObject;
		Action method = () =>
		{
			if (e.NewValue != e.OldValue)
			{
				if ((bool)e.NewValue)
				{
					if (flyout.IsOpen)
					{
						flyout.StartAutoCloseTimer();
					}
				}
				else
				{
					flyout.StopAutoCloseTimer();
				}
			}
		};
		flyout.Dispatcher.BeginInvoke(DispatcherPriority.Background, method);
	}

	private static void AutoCloseIntervalChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		Flyout flyout = (Flyout)dependencyObject;
		Action method = () =>
		{
			if (e.NewValue != e.OldValue)
			{
				flyout.InitializeAutoCloseTimer();
				if (flyout.IsAutoCloseEnabled && flyout.IsOpen)
				{
					flyout.StartAutoCloseTimer();
				}
			}
		};
		flyout.Dispatcher.BeginInvoke(DispatcherPriority.Background, method);
	}

	static Flyout()
	{
		IsOpenChangedEvent = EventManager.RegisterRoutedEvent("IsOpenChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Flyout));
		OpeningFinishedEvent = EventManager.RegisterRoutedEvent("OpeningFinished", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Flyout));
		ClosingFinishedEvent = EventManager.RegisterRoutedEvent("ClosingFinished", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Flyout));
		PositionProperty = DependencyProperty.Register("Position", typeof(Position), typeof(Flyout), new PropertyMetadata(Position.Left, OnPositionPropertyChanged));
		IsPinnedProperty = DependencyProperty.Register("IsPinned", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsOpenProperty = DependencyProperty.Register("IsOpen", typeof(bool), typeof(Flyout), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOpenPropertyChanged));
		IsShownPropertyKey = DependencyProperty.RegisterReadOnly("IsShown", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.FalseBox));
		IsShownProperty = IsShownPropertyKey.DependencyProperty;
		AnimateOnPositionChangeProperty = DependencyProperty.Register("AnimateOnPositionChange", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.TrueBox));
		AnimateOpacityProperty = DependencyProperty.Register("AnimateOpacity", typeof(bool), typeof(Flyout), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
		{
			(d as Flyout)?.UpdateOpacityChange();
		}));
		IsModalProperty = DependencyProperty.Register("IsModal", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.FalseBox));
		CloseCommandProperty = DependencyProperty.RegisterAttached("CloseCommand", typeof(ICommand), typeof(Flyout), new UIPropertyMetadata(null));
		CloseCommandParameterProperty = DependencyProperty.Register("CloseCommandParameter", typeof(object), typeof(Flyout), new PropertyMetadata(null));
		ThemeProperty = DependencyProperty.Register("Theme", typeof(FlyoutTheme), typeof(Flyout), new FrameworkPropertyMetadata(FlyoutTheme.Dark, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
		{
			(d as Flyout)?.UpdateFlyoutTheme();
		}));
		ExternalCloseButtonProperty = DependencyProperty.Register("ExternalCloseButton", typeof(MouseButton), typeof(Flyout), new PropertyMetadata(MouseButton.Left));
		CloseButtonVisibilityProperty = DependencyProperty.Register("CloseButtonVisibility", typeof(Visibility), typeof(Flyout), new FrameworkPropertyMetadata(Visibility.Visible));
		CloseButtonIsCancelProperty = DependencyProperty.Register("CloseButtonIsCancel", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.FalseBox));
		TitleVisibilityProperty = DependencyProperty.Register("TitleVisibility", typeof(Visibility), typeof(Flyout), new FrameworkPropertyMetadata(Visibility.Visible));
		AreAnimationsEnabledProperty = DependencyProperty.Register("AreAnimationsEnabled", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.TrueBox));
		FocusedElementProperty = DependencyProperty.Register("FocusedElement", typeof(FrameworkElement), typeof(Flyout), new UIPropertyMetadata(null));
		AllowFocusElementProperty = DependencyProperty.Register("AllowFocusElement", typeof(bool), typeof(Flyout), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsAutoCloseEnabledProperty = DependencyProperty.Register("IsAutoCloseEnabled", typeof(bool), typeof(Flyout), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnIsAutoCloseEnabledPropertyChanged));
		AutoCloseIntervalProperty = DependencyProperty.Register("AutoCloseInterval", typeof(long), typeof(Flyout), new FrameworkPropertyMetadata(5000L, AutoCloseIntervalChanged));
		OwnerPropertyKey = DependencyProperty.RegisterReadOnly("Owner", typeof(FlyoutsControl), typeof(Flyout), new PropertyMetadata(null));
		OwnerProperty = OwnerPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Flyout), new FrameworkPropertyMetadata(typeof(Flyout)));
	}

	public Flyout()
	{
		Loaded += (object sender, RoutedEventArgs args) =>
		{
			UpdateFlyoutTheme();
		};
		InitializeAutoCloseTimer();
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new FlyoutAutomationPeer(this);
	}

	private void InitializeAutoCloseTimer()
	{
		StopAutoCloseTimer();
		autoCloseTimer = new DispatcherTimer();
		autoCloseTimer.Tick += AutoCloseTimerCallback;
		autoCloseTimer.Interval = TimeSpan.FromMilliseconds(AutoCloseInterval);
	}

	private void StartAutoCloseTimer()
	{
		StopAutoCloseTimer();
		if (!DesignerProperties.GetIsInDesignMode(this))
		{
			autoCloseTimer.Start();
		}
	}

	private void StopAutoCloseTimer()
	{
		if (autoCloseTimer != null && autoCloseTimer.IsEnabled)
		{
			autoCloseTimer.Stop();
		}
	}

	private void AutoCloseTimerCallback(object sender, EventArgs e)
	{
		StopAutoCloseTimer();
		if (IsOpen && IsAutoCloseEnabled)
		{
			SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
		}
	}

	private void UpdateFlyoutTheme()
	{
		FlyoutsControl flyoutsControl = Owner ?? this.TryFindParent<FlyoutsControl>();
		if (DesignerProperties.GetIsInDesignMode(this))
		{
			SetCurrentValue(UIElement.VisibilityProperty, (flyoutsControl != null) ? Visibility.Collapsed : Visibility.Visible);
		}
		MetroWindow metroWindow = ParentWindow;
		if (metroWindow != null)
		{
			Theme theme = DetectTheme(this);
			if (theme != null)
			{
				ChangeFlyoutTheme(theme);
			}
			if (flyoutsControl != null && IsOpen)
			{
				flyoutsControl.HandleFlyoutStatusChange(this, metroWindow);
			}
		}
	}

	private static Theme DetectTheme(Flyout flyout)
	{
		if (flyout == null)
		{
			return null;
		}
		MetroWindow metroWindow = flyout.ParentWindow;
		Theme theme = ((metroWindow != null) ? ThemeManager.Current.DetectTheme(metroWindow) : null);
		if (theme != null)
		{
			return theme;
		}
		if (Application.Current != null)
		{
			theme = ((Application.Current.MainWindow == null) ? ThemeManager.Current.DetectTheme(Application.Current) : ThemeManager.Current.DetectTheme(Application.Current.MainWindow));
			if (theme != null)
			{
				return theme;
			}
		}
		return null;
	}

	internal void ChangeFlyoutTheme(Theme windowTheme)
	{
		switch (Theme)
		{
		case FlyoutTheme.Accent:
			ThemeManager.Current.ApplyThemeResourcesFromTheme(Resources, windowTheme);
			OverrideFlyoutResources(Resources, accent: true);
			break;
		case FlyoutTheme.Adapt:
			ThemeManager.Current.ApplyThemeResourcesFromTheme(Resources, windowTheme);
			OverrideFlyoutResources(Resources);
			break;
		case FlyoutTheme.Inverse:
		{
			Theme inverseTheme = ThemeManager.Current.GetInverseTheme(windowTheme);
			if (inverseTheme == null)
			{
				throw new InvalidOperationException("The inverse Flyout theme only works if the window theme abides the naming convention. See ThemeManager.GetInverseAppTheme for more infos");
			}
			ThemeManager.Current.ApplyThemeResourcesFromTheme(Resources, inverseTheme);
			OverrideFlyoutResources(Resources);
			break;
		}
		case FlyoutTheme.Dark:
		{
			Theme theme2 = ((windowTheme.BaseColorScheme == ThemeManager.BaseColorDark) ? windowTheme : ThemeManager.Current.GetInverseTheme(windowTheme));
			if (theme2 == null)
			{
				throw new InvalidOperationException("The Dark Flyout theme only works if the window theme abides the naming convention. See ThemeManager.GetInverseAppTheme for more infos");
			}
			ThemeManager.Current.ApplyThemeResourcesFromTheme(Resources, theme2);
			OverrideFlyoutResources(Resources);
			break;
		}
		case FlyoutTheme.Light:
		{
			Theme theme = ((windowTheme.BaseColorScheme == ThemeManager.BaseColorLight) ? windowTheme : ThemeManager.Current.GetInverseTheme(windowTheme));
			if (theme == null)
			{
				throw new InvalidOperationException("The Light Flyout theme only works if the window theme abides the naming convention. See ThemeManager.GetInverseAppTheme for more infos");
			}
			ThemeManager.Current.ApplyThemeResourcesFromTheme(Resources, theme);
			OverrideFlyoutResources(Resources);
			break;
		}
		}
	}

	protected virtual void OverrideFlyoutResources(ResourceDictionary resources, bool accent = false)
	{
		string key = (accent ? "MahApps.Colors.Highlight" : "MahApps.Colors.Flyout");
		resources.BeginInit();
		Color color = (Color)resources[key];
		resources["MahApps.Colors.ThemeBackground"] = color;
		resources["MahApps.Colors.Flyout"] = color;
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		solidColorBrush.Freeze();
		resources["MahApps.Brushes.Flyout.Background"] = solidColorBrush;
		resources["MahApps.Brushes.Control.Background"] = solidColorBrush;
		resources["MahApps.Brushes.ThemeBackground"] = solidColorBrush;
		resources["MahApps.Brushes.Window.Background"] = solidColorBrush;
		resources[SystemColors.WindowBrushKey] = solidColorBrush;
		if (accent)
		{
			color = (Color)resources["MahApps.Colors.IdealForeground"];
			solidColorBrush = new SolidColorBrush(color);
			solidColorBrush.Freeze();
			resources["MahApps.Brushes.Flyout.Foreground"] = solidColorBrush;
			resources["MahApps.Brushes.Text"] = solidColorBrush;
			if (resources.Contains("MahApps.Colors.AccentBase"))
			{
				color = (Color)resources["MahApps.Colors.AccentBase"];
			}
			else
			{
				Color color2 = (Color)resources["MahApps.Colors.Accent"];
				color = Color.FromArgb(byte.MaxValue, color2.R, color2.G, color2.B);
			}
			solidColorBrush = new SolidColorBrush(color);
			solidColorBrush.Freeze();
			resources["MahApps.Colors.Highlight"] = color;
			resources["MahApps.Brushes.Highlight"] = solidColorBrush;
		}
		resources.EndInit();
	}

	private void UpdateOpacityChange()
	{
		if (flyoutRoot == null || fadeOutFrame == null || DesignerProperties.GetIsInDesignMode(this))
		{
			return;
		}
		if (!AnimateOpacity)
		{
			fadeOutFrame.Value = 1.0;
			flyoutRoot.Opacity = 1.0;
			return;
		}
		fadeOutFrame.Value = 0.0;
		if (!IsOpen)
		{
			flyoutRoot.Opacity = 0.0;
		}
	}

	private void HideStoryboardCompleted(object sender, EventArgs e)
	{
		hideStoryboard.Completed -= HideStoryboardCompleted;
		Hide();
	}

	private void Hide()
	{
		Visibility = Visibility.Hidden;
		RaiseEvent(new RoutedEventArgs(ClosingFinishedEvent));
	}

	private void ShowStoryboardCompleted(object sender, EventArgs e)
	{
		showStoryboard.Completed -= ShowStoryboardCompleted;
		Shown();
	}

	private void Shown()
	{
		SetValue(IsShownPropertyKey, BooleanBoxes.TrueBox);
		RaiseEvent(new RoutedEventArgs(OpeningFinishedEvent));
	}

	private void TryFocusElement()
	{
		if (AllowFocusElement)
		{
			Focus();
			if (FocusedElement != null)
			{
				FocusedElement.Focus();
			}
			else if (flyoutContent == null || !flyoutContent.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
			{
				flyoutHeader?.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		FlyoutsControl value = (ItemsControl.ItemsControlFromItemContainer(this) as FlyoutsControl) ?? this.TryFindParent<FlyoutsControl>();
		SetValue(OwnerPropertyKey, value);
		flyoutRoot = GetTemplateChild("PART_Root") as FrameworkElement;
		if (flyoutRoot != null)
		{
			flyoutHeader = GetTemplateChild("PART_Header") as FrameworkElement;
			flyoutHeader?.ApplyTemplate();
			flyoutContent = GetTemplateChild("PART_Content") as FrameworkElement;
			if (flyoutHeader is IMetroThumb metroThumb)
			{
				metroThumb.PreviewMouseLeftButtonUp -= HeaderThumbOnPreviewMouseLeftButtonUp;
				metroThumb.DragDelta -= HeaderThumbMoveOnDragDelta;
				metroThumb.MouseDoubleClick -= HeaderThumbChangeWindowStateOnMouseDoubleClick;
				metroThumb.MouseRightButtonUp -= HeaderThumbSystemMenuOnMouseRightButtonUp;
				metroThumb.PreviewMouseLeftButtonUp += HeaderThumbOnPreviewMouseLeftButtonUp;
				metroThumb.DragDelta += HeaderThumbMoveOnDragDelta;
				metroThumb.MouseDoubleClick += HeaderThumbChangeWindowStateOnMouseDoubleClick;
				metroThumb.MouseRightButtonUp += HeaderThumbSystemMenuOnMouseRightButtonUp;
			}
			showStoryboard = GetTemplateChild("ShowStoryboard") as Storyboard;
			hideStoryboard = GetTemplateChild("HideStoryboard") as Storyboard;
			hideFrame = GetTemplateChild("hideFrame") as SplineDoubleKeyFrame;
			hideFrameY = GetTemplateChild("hideFrameY") as SplineDoubleKeyFrame;
			showFrame = GetTemplateChild("showFrame") as SplineDoubleKeyFrame;
			showFrameY = GetTemplateChild("showFrameY") as SplineDoubleKeyFrame;
			fadeOutFrame = GetTemplateChild("fadeOutFrame") as SplineDoubleKeyFrame;
			if (hideFrame != null && showFrame != null && hideFrameY != null && showFrameY != null && fadeOutFrame != null)
			{
				ApplyAnimation(Position, AnimateOpacity);
			}
		}
	}

	internal void CleanUp()
	{
		if (flyoutHeader is IMetroThumb metroThumb)
		{
			metroThumb.PreviewMouseLeftButtonUp -= HeaderThumbOnPreviewMouseLeftButtonUp;
			metroThumb.DragDelta -= HeaderThumbMoveOnDragDelta;
			metroThumb.MouseDoubleClick -= HeaderThumbChangeWindowStateOnMouseDoubleClick;
			metroThumb.MouseRightButtonUp -= HeaderThumbSystemMenuOnMouseRightButtonUp;
		}
		parentWindow = null;
	}

	private void HeaderThumbOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		MetroWindow metroWindow = ParentWindow;
		if (metroWindow != null && Position != Position.Bottom)
		{
			MetroWindow.DoWindowTitleThumbOnPreviewMouseLeftButtonUp(metroWindow, e);
		}
	}

	private void HeaderThumbMoveOnDragDelta(object sender, DragDeltaEventArgs dragDeltaEventArgs)
	{
		MetroWindow metroWindow = ParentWindow;
		if (metroWindow != null && Position != Position.Bottom)
		{
			MetroWindow.DoWindowTitleThumbMoveOnDragDelta(sender as IMetroThumb, metroWindow, dragDeltaEventArgs);
		}
	}

	private void HeaderThumbChangeWindowStateOnMouseDoubleClick(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		MetroWindow metroWindow = ParentWindow;
		if (metroWindow != null && Position != Position.Bottom && Mouse.GetPosition((IInputElement)sender).Y <= (double)metroWindow.TitleBarHeight && metroWindow.TitleBarHeight > 0)
		{
			MetroWindow.DoWindowTitleThumbChangeWindowStateOnMouseDoubleClick(metroWindow, mouseButtonEventArgs);
		}
	}

	private void HeaderThumbSystemMenuOnMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		MetroWindow metroWindow = ParentWindow;
		if (metroWindow != null && Position != Position.Bottom && Mouse.GetPosition((IInputElement)sender).Y <= (double)metroWindow.TitleBarHeight && metroWindow.TitleBarHeight > 0)
		{
			MetroWindow.DoWindowTitleThumbSystemMenuOnMouseRightButtonUp(metroWindow, e);
		}
	}

	internal void ApplyAnimation(Position position, bool animateOpacity, bool resetShowFrame = true)
	{
		if (flyoutRoot == null || hideFrame == null || showFrame == null || hideFrameY == null || showFrameY == null || fadeOutFrame == null)
		{
			return;
		}
		if (Position == Position.Left || Position == Position.Right)
		{
			showFrame.Value = 0.0;
		}
		if (Position == Position.Top || Position == Position.Bottom)
		{
			showFrameY.Value = 0.0;
		}
		if (!animateOpacity)
		{
			fadeOutFrame.Value = 1.0;
			flyoutRoot.Opacity = 1.0;
		}
		else
		{
			fadeOutFrame.Value = 0.0;
			if (!IsOpen)
			{
				flyoutRoot.Opacity = 0.0;
			}
		}
		switch (position)
		{
		default:
			HorizontalAlignment = ((!(Margin.Right <= 0.0)) ? HorizontalAlignment.Stretch : ((HorizontalContentAlignment == HorizontalAlignment.Stretch) ? HorizontalContentAlignment : HorizontalAlignment.Left));
			VerticalAlignment = VerticalAlignment.Stretch;
			hideFrame.Value = 0.0 - flyoutRoot.ActualWidth - Margin.Left;
			if (resetShowFrame)
			{
				flyoutRoot.RenderTransform = new TranslateTransform(0.0 - flyoutRoot.ActualWidth, 0.0);
			}
			break;
		case Position.Right:
		{
			Flyout flyout2 = this;
			HorizontalAlignment horizontalAlignment;
			if (Margin.Left <= 0.0)
			{
				horizontalAlignment = ((HorizontalContentAlignment != HorizontalAlignment.Stretch) ? HorizontalAlignment.Right : HorizontalContentAlignment);
			}
			else
			{
				horizontalAlignment = HorizontalAlignment.Stretch;
			}
			flyout2.HorizontalAlignment = horizontalAlignment;
			VerticalAlignment = VerticalAlignment.Stretch;
			hideFrame.Value = flyoutRoot.ActualWidth + Margin.Right;
			if (resetShowFrame)
			{
				flyoutRoot.RenderTransform = new TranslateTransform(flyoutRoot.ActualWidth, 0.0);
			}
			break;
		}
		case Position.Top:
			HorizontalAlignment = HorizontalAlignment.Stretch;
			VerticalAlignment = ((!(Margin.Bottom <= 0.0)) ? VerticalAlignment.Stretch : ((VerticalContentAlignment == VerticalAlignment.Stretch) ? VerticalContentAlignment : VerticalAlignment.Top));
			hideFrameY.Value = 0.0 - flyoutRoot.ActualHeight - 1.0 - Margin.Top;
			if (resetShowFrame)
			{
				flyoutRoot.RenderTransform = new TranslateTransform(0.0, 0.0 - flyoutRoot.ActualHeight - 1.0);
			}
			break;
		case Position.Bottom:
		{
			HorizontalAlignment = HorizontalAlignment.Stretch;
			Flyout flyout = this;
			VerticalAlignment verticalAlignment;
			if (Margin.Top <= 0.0)
			{
				verticalAlignment = ((VerticalContentAlignment != VerticalAlignment.Stretch) ? VerticalAlignment.Bottom : VerticalContentAlignment);
			}
			else
			{
				verticalAlignment = VerticalAlignment.Stretch;
			}
			flyout.VerticalAlignment = verticalAlignment;
			hideFrameY.Value = flyoutRoot.ActualHeight + Margin.Bottom;
			if (resetShowFrame)
			{
				flyoutRoot.RenderTransform = new TranslateTransform(0.0, flyoutRoot.ActualHeight);
			}
			break;
		}
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		if (IsOpen && (sizeInfo.WidthChanged || sizeInfo.HeightChanged) && flyoutRoot != null && hideFrame != null && showFrame != null && hideFrameY != null && showFrameY != null)
		{
			if (Position == Position.Left || Position == Position.Right)
			{
				showFrame.Value = 0.0;
			}
			if (Position == Position.Top || Position == Position.Bottom)
			{
				showFrameY.Value = 0.0;
			}
			switch (Position)
			{
			default:
				hideFrame.Value = 0.0 - flyoutRoot.ActualWidth - Margin.Left;
				break;
			case Position.Right:
				hideFrame.Value = flyoutRoot.ActualWidth + Margin.Right;
				break;
			case Position.Top:
				hideFrameY.Value = 0.0 - flyoutRoot.ActualHeight - 1.0 - Margin.Top;
				break;
			case Position.Bottom:
				hideFrameY.Value = flyoutRoot.ActualHeight + Margin.Bottom;
				break;
			}
		}
	}
}
