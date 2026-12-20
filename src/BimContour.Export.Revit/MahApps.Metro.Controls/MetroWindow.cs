using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using ControlzEx.Behaviors;
using ControlzEx.Native;
using ControlzEx.Standard;
using ControlzEx.Theming;
using ControlzEx.Windows.Shell;
using MahApps.Metro.Automation.Peers;
using MahApps.Metro.Behaviors;
using MahApps.Metro.Controls.Dialogs;
using MahApps.Metro.ValueBoxes;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Icon", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_TitleBar", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_WindowTitleBackground", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_WindowTitleThumb", Type = typeof(Thumb))]
[TemplatePart(Name = "PART_FlyoutModalDragMoveThumb", Type = typeof(Thumb))]
[TemplatePart(Name = "PART_LeftWindowCommands", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "PART_RightWindowCommands", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "PART_WindowButtonCommands", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "PART_OverlayBox", Type = typeof(Grid))]
[TemplatePart(Name = "PART_MetroActiveDialogContainer", Type = typeof(Grid))]
[TemplatePart(Name = "PART_MetroInactiveDialogsContainer", Type = typeof(Grid))]
[TemplatePart(Name = "PART_FlyoutModal", Type = typeof(Rectangle))]
internal class MetroWindow : Window
{
	public class FlyoutStatusChangedRoutedEventArgs : RoutedEventArgs
	{
		public Flyout ChangedFlyout { get; internal set; }

		internal FlyoutStatusChangedRoutedEventArgs(RoutedEvent rEvent, object source)
			: base(rEvent, source)
		{
		}
	}

	private const string PART_Icon = "PART_Icon";

	private const string PART_TitleBar = "PART_TitleBar";

	private const string PART_WindowTitleBackground = "PART_WindowTitleBackground";

	private const string PART_WindowTitleThumb = "PART_WindowTitleThumb";

	private const string PART_FlyoutModalDragMoveThumb = "PART_FlyoutModalDragMoveThumb";

	private const string PART_LeftWindowCommands = "PART_LeftWindowCommands";

	private const string PART_RightWindowCommands = "PART_RightWindowCommands";

	private const string PART_WindowButtonCommands = "PART_WindowButtonCommands";

	private const string PART_OverlayBox = "PART_OverlayBox";

	private const string PART_MetroActiveDialogContainer = "PART_MetroActiveDialogContainer";

	private const string PART_MetroInactiveDialogsContainer = "PART_MetroInactiveDialogsContainer";

	private const string PART_FlyoutModal = "PART_FlyoutModal";

	private const string PART_Content = "PART_Content";

	public static readonly DependencyProperty ShowIconOnTitleBarProperty;

	public static readonly DependencyProperty IconEdgeModeProperty;

	public static readonly DependencyProperty IconBitmapScalingModeProperty;

	public static readonly DependencyProperty IconScalingModeProperty;

	public static readonly DependencyProperty ShowTitleBarProperty;

	public static readonly DependencyProperty ShowDialogsOverTitleBarProperty;

	internal static readonly DependencyPropertyKey IsAnyDialogOpenPropertyKey;

	public static readonly DependencyProperty IsAnyDialogOpenProperty;

	public static readonly DependencyProperty ShowMinButtonProperty;

	public static readonly DependencyProperty ShowMaxRestoreButtonProperty;

	public static readonly DependencyProperty ShowCloseButtonProperty;

	public static readonly DependencyProperty IsMinButtonEnabledProperty;

	public static readonly DependencyProperty IsMaxRestoreButtonEnabledProperty;

	public static readonly DependencyProperty IsCloseButtonEnabledProperty;

	internal static readonly DependencyPropertyKey IsCloseButtonEnabledWithDialogPropertyKey;

	public static readonly DependencyProperty IsCloseButtonEnabledWithDialogProperty;

	public static readonly DependencyProperty ShowSystemMenuProperty;

	public static readonly DependencyProperty ShowSystemMenuOnRightClickProperty;

	public static readonly DependencyProperty TitleBarHeightProperty;

	public static readonly DependencyProperty TitleCharacterCasingProperty;

	public static readonly DependencyProperty TitleAlignmentProperty;

	public static readonly DependencyProperty SaveWindowPositionProperty;

	public static readonly DependencyProperty WindowPlacementSettingsProperty;

	public static readonly DependencyProperty TitleForegroundProperty;

	public static readonly DependencyProperty FlyoutsProperty;

	public static readonly DependencyProperty WindowTransitionsEnabledProperty;

	public static readonly DependencyProperty MetroDialogOptionsProperty;

	public static readonly DependencyProperty WindowTitleBrushProperty;

	public static readonly DependencyProperty NonActiveWindowTitleBrushProperty;

	public static readonly DependencyProperty NonActiveBorderBrushProperty;

	public static readonly DependencyProperty GlowBrushProperty;

	public static readonly DependencyProperty NonActiveGlowBrushProperty;

	public static readonly DependencyProperty OverlayBrushProperty;

	public static readonly DependencyProperty OverlayOpacityProperty;

	public static readonly DependencyProperty FlyoutOverlayBrushProperty;

	public static readonly DependencyProperty OverlayFadeInProperty;

	public static readonly DependencyProperty OverlayFadeOutProperty;

	public static readonly DependencyProperty IconTemplateProperty;

	public static readonly DependencyProperty TitleTemplateProperty;

	public static readonly DependencyProperty LeftWindowCommandsProperty;

	public static readonly DependencyProperty RightWindowCommandsProperty;

	public static readonly DependencyProperty WindowButtonCommandsProperty;

	public static readonly DependencyProperty LeftWindowCommandsOverlayBehaviorProperty;

	public static readonly DependencyProperty RightWindowCommandsOverlayBehaviorProperty;

	public static readonly DependencyProperty WindowButtonCommandsOverlayBehaviorProperty;

	public static readonly DependencyProperty IconOverlayBehaviorProperty;

	public static readonly DependencyProperty UseNoneWindowStyleProperty;

	public static readonly DependencyProperty OverrideDefaultWindowCommandsBrushProperty;

	public static readonly DependencyProperty IsWindowDraggableProperty;

	private FrameworkElement icon;

	private UIElement titleBar;

	private UIElement titleBarBackground;

	private Thumb windowTitleThumb;

	private Thumb flyoutModalDragMoveThumb;

	private IInputElement restoreFocus;

	internal ContentPresenter LeftWindowCommandsPresenter;

	internal ContentPresenter RightWindowCommandsPresenter;

	internal ContentPresenter WindowButtonCommandsPresenter;

	internal Grid overlayBox;

	internal Grid metroActiveDialogContainer;

	internal Grid metroInactiveDialogContainer;

	private Storyboard overlayStoryboard;

	private Rectangle flyoutModal;

	public static readonly RoutedEvent FlyoutsStatusChangedEvent;

	public static readonly RoutedEvent WindowTransitionCompletedEvent;

	public static readonly DependencyProperty IgnoreTaskbarOnMaximizeProperty;

	public static readonly DependencyProperty ResizeBorderThicknessProperty;

	public static readonly DependencyProperty KeepBorderOnMaximizeProperty;

	public static readonly DependencyProperty TryToBeFlickerFreeProperty;

	public Brush OverrideDefaultWindowCommandsBrush
	{
		get
		{
			return (Brush)GetValue(OverrideDefaultWindowCommandsBrushProperty);
		}
		set
		{
			SetValue(OverrideDefaultWindowCommandsBrushProperty, value);
		}
	}

	public MetroDialogSettings MetroDialogOptions
	{
		get
		{
			return (MetroDialogSettings)GetValue(MetroDialogOptionsProperty);
		}
		set
		{
			SetValue(MetroDialogOptionsProperty, value);
		}
	}

	public bool IsWindowDraggable
	{
		get
		{
			return (bool)GetValue(IsWindowDraggableProperty);
		}
		set
		{
			SetValue(IsWindowDraggableProperty, BooleanBoxes.Box(value));
		}
	}

	public WindowCommandsOverlayBehavior LeftWindowCommandsOverlayBehavior
	{
		get
		{
			return (WindowCommandsOverlayBehavior)GetValue(LeftWindowCommandsOverlayBehaviorProperty);
		}
		set
		{
			SetValue(LeftWindowCommandsOverlayBehaviorProperty, value);
		}
	}

	public WindowCommandsOverlayBehavior RightWindowCommandsOverlayBehavior
	{
		get
		{
			return (WindowCommandsOverlayBehavior)GetValue(RightWindowCommandsOverlayBehaviorProperty);
		}
		set
		{
			SetValue(RightWindowCommandsOverlayBehaviorProperty, value);
		}
	}

	public OverlayBehavior WindowButtonCommandsOverlayBehavior
	{
		get
		{
			return (OverlayBehavior)GetValue(WindowButtonCommandsOverlayBehaviorProperty);
		}
		set
		{
			SetValue(WindowButtonCommandsOverlayBehaviorProperty, value);
		}
	}

	public OverlayBehavior IconOverlayBehavior
	{
		get
		{
			return (OverlayBehavior)GetValue(IconOverlayBehaviorProperty);
		}
		set
		{
			SetValue(IconOverlayBehaviorProperty, value);
		}
	}

	public bool WindowTransitionsEnabled
	{
		get
		{
			return (bool)GetValue(WindowTransitionsEnabledProperty);
		}
		set
		{
			SetValue(WindowTransitionsEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public FlyoutsControl Flyouts
	{
		get
		{
			return (FlyoutsControl)GetValue(FlyoutsProperty);
		}
		set
		{
			SetValue(FlyoutsProperty, value);
		}
	}

	public DataTemplate IconTemplate
	{
		get
		{
			return (DataTemplate)GetValue(IconTemplateProperty);
		}
		set
		{
			SetValue(IconTemplateProperty, value);
		}
	}

	public DataTemplate TitleTemplate
	{
		get
		{
			return (DataTemplate)GetValue(TitleTemplateProperty);
		}
		set
		{
			SetValue(TitleTemplateProperty, value);
		}
	}

	public WindowCommands LeftWindowCommands
	{
		get
		{
			return (WindowCommands)GetValue(LeftWindowCommandsProperty);
		}
		set
		{
			SetValue(LeftWindowCommandsProperty, value);
		}
	}

	public WindowCommands RightWindowCommands
	{
		get
		{
			return (WindowCommands)GetValue(RightWindowCommandsProperty);
		}
		set
		{
			SetValue(RightWindowCommandsProperty, value);
		}
	}

	public WindowButtonCommands WindowButtonCommands
	{
		get
		{
			return (WindowButtonCommands)GetValue(WindowButtonCommandsProperty);
		}
		set
		{
			SetValue(WindowButtonCommandsProperty, value);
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
			SetValue(IgnoreTaskbarOnMaximizeProperty, BooleanBoxes.Box(value));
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

	public bool KeepBorderOnMaximize
	{
		get
		{
			return (bool)GetValue(KeepBorderOnMaximizeProperty);
		}
		set
		{
			SetValue(KeepBorderOnMaximizeProperty, BooleanBoxes.Box(value));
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
			SetValue(TryToBeFlickerFreeProperty, BooleanBoxes.Box(value));
		}
	}

	public Brush TitleForeground
	{
		get
		{
			return (Brush)GetValue(TitleForegroundProperty);
		}
		set
		{
			SetValue(TitleForegroundProperty, value);
		}
	}

	public bool SaveWindowPosition
	{
		get
		{
			return (bool)GetValue(SaveWindowPositionProperty);
		}
		set
		{
			SetValue(SaveWindowPositionProperty, BooleanBoxes.Box(value));
		}
	}

	public IWindowPlacementSettings WindowPlacementSettings
	{
		get
		{
			return (IWindowPlacementSettings)GetValue(WindowPlacementSettingsProperty);
		}
		set
		{
			SetValue(WindowPlacementSettingsProperty, value);
		}
	}

	public bool ShowIconOnTitleBar
	{
		get
		{
			return (bool)GetValue(ShowIconOnTitleBarProperty);
		}
		set
		{
			SetValue(ShowIconOnTitleBarProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowDialogsOverTitleBar
	{
		get
		{
			return (bool)GetValue(ShowDialogsOverTitleBarProperty);
		}
		set
		{
			SetValue(ShowDialogsOverTitleBarProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsAnyDialogOpen
	{
		get
		{
			return (bool)GetValue(IsAnyDialogOpenProperty);
		}
		protected set
		{
			SetValue(IsAnyDialogOpenPropertyKey, BooleanBoxes.Box(value));
		}
	}

	public EdgeMode IconEdgeMode
	{
		get
		{
			return (EdgeMode)GetValue(IconEdgeModeProperty);
		}
		set
		{
			SetValue(IconEdgeModeProperty, value);
		}
	}

	public BitmapScalingMode IconBitmapScalingMode
	{
		get
		{
			return (BitmapScalingMode)GetValue(IconBitmapScalingModeProperty);
		}
		set
		{
			SetValue(IconBitmapScalingModeProperty, value);
		}
	}

	public MultiFrameImageMode IconScalingMode
	{
		get
		{
			return (MultiFrameImageMode)GetValue(IconScalingModeProperty);
		}
		set
		{
			SetValue(IconScalingModeProperty, value);
		}
	}

	public bool ShowTitleBar
	{
		get
		{
			return (bool)GetValue(ShowTitleBarProperty);
		}
		set
		{
			SetValue(ShowTitleBarProperty, BooleanBoxes.Box(value));
		}
	}

	public bool UseNoneWindowStyle
	{
		get
		{
			return (bool)GetValue(UseNoneWindowStyleProperty);
		}
		set
		{
			SetValue(UseNoneWindowStyleProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowMinButton
	{
		get
		{
			return (bool)GetValue(ShowMinButtonProperty);
		}
		set
		{
			SetValue(ShowMinButtonProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowMaxRestoreButton
	{
		get
		{
			return (bool)GetValue(ShowMaxRestoreButtonProperty);
		}
		set
		{
			SetValue(ShowMaxRestoreButtonProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowCloseButton
	{
		get
		{
			return (bool)GetValue(ShowCloseButtonProperty);
		}
		set
		{
			SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsMinButtonEnabled
	{
		get
		{
			return (bool)GetValue(IsMinButtonEnabledProperty);
		}
		set
		{
			SetValue(IsMinButtonEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsMaxRestoreButtonEnabled
	{
		get
		{
			return (bool)GetValue(IsMaxRestoreButtonEnabledProperty);
		}
		set
		{
			SetValue(IsMaxRestoreButtonEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsCloseButtonEnabled
	{
		get
		{
			return (bool)GetValue(IsCloseButtonEnabledProperty);
		}
		set
		{
			SetValue(IsCloseButtonEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsCloseButtonEnabledWithDialog
	{
		get
		{
			return (bool)GetValue(IsCloseButtonEnabledWithDialogProperty);
		}
		protected set
		{
			SetValue(IsCloseButtonEnabledWithDialogPropertyKey, BooleanBoxes.Box(value));
		}
	}

	public bool ShowSystemMenu
	{
		get
		{
			return (bool)GetValue(ShowSystemMenuProperty);
		}
		set
		{
			SetValue(ShowSystemMenuProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowSystemMenuOnRightClick
	{
		get
		{
			return (bool)GetValue(ShowSystemMenuOnRightClickProperty);
		}
		set
		{
			SetValue(ShowSystemMenuOnRightClickProperty, BooleanBoxes.Box(value));
		}
	}

	public int TitleBarHeight
	{
		get
		{
			return (int)GetValue(TitleBarHeightProperty);
		}
		set
		{
			SetValue(TitleBarHeightProperty, value);
		}
	}

	public CharacterCasing TitleCharacterCasing
	{
		get
		{
			return (CharacterCasing)GetValue(TitleCharacterCasingProperty);
		}
		set
		{
			SetValue(TitleCharacterCasingProperty, value);
		}
	}

	public HorizontalAlignment TitleAlignment
	{
		get
		{
			return (HorizontalAlignment)GetValue(TitleAlignmentProperty);
		}
		set
		{
			SetValue(TitleAlignmentProperty, value);
		}
	}

	public Brush WindowTitleBrush
	{
		get
		{
			return (Brush)GetValue(WindowTitleBrushProperty);
		}
		set
		{
			SetValue(WindowTitleBrushProperty, value);
		}
	}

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

	public Brush NonActiveBorderBrush
	{
		get
		{
			return (Brush)GetValue(NonActiveBorderBrushProperty);
		}
		set
		{
			SetValue(NonActiveBorderBrushProperty, value);
		}
	}

	public Brush NonActiveWindowTitleBrush
	{
		get
		{
			return (Brush)GetValue(NonActiveWindowTitleBrushProperty);
		}
		set
		{
			SetValue(NonActiveWindowTitleBrushProperty, value);
		}
	}

	public Brush OverlayBrush
	{
		get
		{
			return (Brush)GetValue(OverlayBrushProperty);
		}
		set
		{
			SetValue(OverlayBrushProperty, value);
		}
	}

	public double OverlayOpacity
	{
		get
		{
			return (double)GetValue(OverlayOpacityProperty);
		}
		set
		{
			SetValue(OverlayOpacityProperty, value);
		}
	}

	public Brush FlyoutOverlayBrush
	{
		get
		{
			return (Brush)GetValue(FlyoutOverlayBrushProperty);
		}
		set
		{
			SetValue(FlyoutOverlayBrushProperty, value);
		}
	}

	public Storyboard OverlayFadeIn
	{
		get
		{
			return (Storyboard)GetValue(OverlayFadeInProperty);
		}
		set
		{
			SetValue(OverlayFadeInProperty, value);
		}
	}

	public Storyboard OverlayFadeOut
	{
		get
		{
			return (Storyboard)GetValue(OverlayFadeOutProperty);
		}
		set
		{
			SetValue(OverlayFadeOutProperty, value);
		}
	}

	protected override IEnumerator LogicalChildren
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			if (Content != null)
			{
				arrayList.Add(Content);
			}
			if (LeftWindowCommands != null)
			{
				arrayList.Add(LeftWindowCommands);
			}
			if (RightWindowCommands != null)
			{
				arrayList.Add(RightWindowCommands);
			}
			if (WindowButtonCommands != null)
			{
				arrayList.Add(WindowButtonCommands);
			}
			if (Flyouts != null)
			{
				arrayList.Add(Flyouts);
			}
			return arrayList.GetEnumerator();
		}
	}

	protected internal IntPtr CriticalHandle
	{
		get
		{
			VerifyAccess();
			object obj = typeof(Window).GetProperty("CriticalHandle", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(this, new object[0]) ?? ((object)IntPtr.Zero);
			return (IntPtr)obj;
		}
	}

	public event RoutedEventHandler FlyoutsStatusChanged
	{
		add
		{
			AddHandler(FlyoutsStatusChangedEvent, value);
		}
		remove
		{
			RemoveHandler(FlyoutsStatusChangedEvent, value);
		}
	}

	public event RoutedEventHandler WindowTransitionCompleted
	{
		add
		{
			AddHandler(WindowTransitionCompletedEvent, value);
		}
		remove
		{
			RemoveHandler(WindowTransitionCompletedEvent, value);
		}
	}

	private static void OnLeftWindowCommandsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is WindowCommands element)
		{
			AutomationProperties.SetName(element, "LeftWindowCommands");
		}
		UpdateLogicalChilds(d, e);
	}

	private static void OnRightWindowCommandsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is WindowCommands element)
		{
			AutomationProperties.SetName(element, "RightWindowCommands");
		}
		UpdateLogicalChilds(d, e);
	}

	public virtual IWindowPlacementSettings GetWindowPlacementSettings()
	{
		return WindowPlacementSettings ?? new WindowApplicationSettings(this);
	}

	private static void OnShowIconOnTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MetroWindow metroWindow = (MetroWindow)d;
		if (e.NewValue != e.OldValue)
		{
			metroWindow.SetVisibiltyForIcon();
		}
	}

	private static void OnShowTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MetroWindow metroWindow = (MetroWindow)d;
		if (e.NewValue != e.OldValue)
		{
			metroWindow.SetVisibiltyForAllTitleElements();
		}
	}

	private static object OnShowTitleBarCoerceValueCallback(DependencyObject d, object value)
	{
		if (((MetroWindow)d).UseNoneWindowStyle)
		{
			return false;
		}
		return value;
	}

	private static void OnUseNoneWindowStylePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && (bool)e.NewValue)
		{
			((MetroWindow)d).SetCurrentValue(ShowTitleBarProperty, BooleanBoxes.FalseBox);
		}
	}

	private static void TitleBarHeightPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		MetroWindow metroWindow = (MetroWindow)dependencyObject;
		if (e.NewValue != e.OldValue)
		{
			metroWindow.SetVisibiltyForAllTitleElements();
		}
	}

	private void SetVisibiltyForIcon()
	{
		if (icon != null)
		{
			Visibility visibility = (((!IconOverlayBehavior.HasFlag(OverlayBehavior.HiddenTitleBar) || ShowTitleBar) && (!ShowIconOnTitleBar || !ShowTitleBar)) ? Visibility.Collapsed : Visibility.Visible);
			icon.Visibility = visibility;
		}
	}

	private void SetVisibiltyForAllTitleElements()
	{
		SetVisibiltyForIcon();
		Visibility visibility = ((TitleBarHeight <= 0 || !ShowTitleBar || UseNoneWindowStyle) ? Visibility.Collapsed : Visibility.Visible);
		titleBar?.SetCurrentValue(UIElement.VisibilityProperty, visibility);
		titleBarBackground?.SetCurrentValue(UIElement.VisibilityProperty, visibility);
		Visibility visibility2 = ((!LeftWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || UseNoneWindowStyle) ? visibility : Visibility.Visible);
		LeftWindowCommandsPresenter?.SetCurrentValue(UIElement.VisibilityProperty, visibility2);
		Visibility visibility3 = ((!RightWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || UseNoneWindowStyle) ? visibility : Visibility.Visible);
		RightWindowCommandsPresenter?.SetCurrentValue(UIElement.VisibilityProperty, visibility3);
		Visibility visibility4 = ((!WindowButtonCommandsOverlayBehavior.HasFlag(OverlayBehavior.HiddenTitleBar)) ? visibility : Visibility.Visible);
		WindowButtonCommandsPresenter?.SetCurrentValue(UIElement.VisibilityProperty, visibility4);
		SetWindowEvents();
	}

	private static void OnTitleAlignmentChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is MetroWindow metroWindow)
		{
			metroWindow.SizeChanged -= metroWindow.MetroWindow_SizeChanged;
			if (e.NewValue is HorizontalAlignment && (HorizontalAlignment)e.NewValue == HorizontalAlignment.Center && metroWindow.titleBar != null)
			{
				metroWindow.SizeChanged += metroWindow.MetroWindow_SizeChanged;
			}
		}
	}

	private bool CanUseOverlayFadingStoryboard(Storyboard sb, out DoubleAnimation animation)
	{
		animation = null;
		if (sb == null)
		{
			return false;
		}
		sb.Dispatcher.VerifyAccess();
		animation = sb.Children.OfType<DoubleAnimation>().FirstOrDefault();
		if (animation == null)
		{
			return false;
		}
		if ((!sb.Duration.HasTimeSpan || sb.Duration.TimeSpan.Ticks <= 0) && !(sb.AccelerationRatio > 0.0) && !(sb.DecelerationRatio > 0.0) && (!animation.Duration.HasTimeSpan || animation.Duration.TimeSpan.Ticks <= 0) && !(animation.AccelerationRatio > 0.0))
		{
			return animation.DecelerationRatio > 0.0;
		}
		return true;
	}

	public Task ShowOverlayAsync()
	{
		if (overlayBox == null)
		{
			throw new InvalidOperationException("OverlayBox can not be founded in this MetroWindow's template. Are you calling this before the window has loaded?");
		}
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		if (IsOverlayVisible() && overlayStoryboard == null)
		{
			tcs.SetResult(null);
			return tcs.Task;
		}
		Dispatcher.VerifyAccess();
		Storyboard sb = OverlayFadeIn?.Clone();
		overlayStoryboard = sb;
		if (CanUseOverlayFadingStoryboard(sb, out var animation))
		{
			overlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
			animation.To = OverlayOpacity;
			EventHandler completionHandler = null;
			completionHandler = (object sender, EventArgs args) =>
			{
				sb.Completed -= completionHandler;
				if (overlayStoryboard == sb)
				{
					overlayStoryboard = null;
				}
				tcs.TrySetResult(null);
			};
			sb.Completed += completionHandler;
			overlayBox.BeginStoryboard(sb);
		}
		else
		{
			ShowOverlay();
			tcs.TrySetResult(null);
		}
		return tcs.Task;
	}

	public Task HideOverlayAsync()
	{
		if (overlayBox == null)
		{
			throw new InvalidOperationException("OverlayBox can not be founded in this MetroWindow's template. Are you calling this before the window has loaded?");
		}
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		if (overlayBox.Visibility == Visibility.Visible && overlayBox.Opacity <= 0.0)
		{
			overlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
			tcs.SetResult(null);
			return tcs.Task;
		}
		Dispatcher.VerifyAccess();
		Storyboard sb = OverlayFadeOut?.Clone();
		overlayStoryboard = sb;
		if (CanUseOverlayFadingStoryboard(sb, out var animation))
		{
			animation.To = 0.0;
			EventHandler completionHandler = null;
			completionHandler = (object sender, EventArgs args) =>
			{
				sb.Completed -= completionHandler;
				if (overlayStoryboard == sb)
				{
					overlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
					overlayStoryboard = null;
				}
				tcs.TrySetResult(null);
			};
			sb.Completed += completionHandler;
			overlayBox.BeginStoryboard(sb);
		}
		else
		{
			HideOverlay();
			tcs.TrySetResult(null);
		}
		return tcs.Task;
	}

	public bool IsOverlayVisible()
	{
		if (overlayBox == null)
		{
			throw new InvalidOperationException("OverlayBox can not be founded in this MetroWindow's template. Are you calling this before the window has loaded?");
		}
		if (overlayBox.Visibility == Visibility.Visible)
		{
			return overlayBox.Opacity >= OverlayOpacity;
		}
		return false;
	}

	public void ShowOverlay()
	{
		overlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
		overlayBox.SetCurrentValue(UIElement.OpacityProperty, OverlayOpacity);
	}

	public void HideOverlay()
	{
		overlayBox.SetCurrentValue(UIElement.OpacityProperty, 0.0);
		overlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
	}

	public void StoreFocus(IInputElement thisElement = null)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			restoreFocus = thisElement ?? restoreFocus ?? FocusManager.GetFocusedElement(this);
		}));
	}

	internal void RestoreFocus()
	{
		if (restoreFocus != null)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				Keyboard.Focus(restoreFocus);
				restoreFocus = null;
			}));
		}
	}

	public void ResetStoredFocus()
	{
		restoreFocus = null;
	}

	static MetroWindow()
	{
		ShowIconOnTitleBarProperty = DependencyProperty.Register("ShowIconOnTitleBar", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox, OnShowIconOnTitleBarPropertyChangedCallback));
		IconEdgeModeProperty = DependencyProperty.Register("IconEdgeMode", typeof(EdgeMode), typeof(MetroWindow), new PropertyMetadata(EdgeMode.Aliased));
		IconBitmapScalingModeProperty = DependencyProperty.Register("IconBitmapScalingMode", typeof(BitmapScalingMode), typeof(MetroWindow), new PropertyMetadata(BitmapScalingMode.HighQuality));
		IconScalingModeProperty = DependencyProperty.Register("IconScalingMode", typeof(MultiFrameImageMode), typeof(MetroWindow), new FrameworkPropertyMetadata(MultiFrameImageMode.ScaleDownLargerFrame, FrameworkPropertyMetadataOptions.AffectsRender));
		ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox, OnShowTitleBarPropertyChangedCallback, OnShowTitleBarCoerceValueCallback));
		ShowDialogsOverTitleBarProperty = DependencyProperty.Register("ShowDialogsOverTitleBar", typeof(bool), typeof(MetroWindow), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
		IsAnyDialogOpenPropertyKey = DependencyProperty.RegisterReadOnly("IsAnyDialogOpen", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.FalseBox));
		IsAnyDialogOpenProperty = IsAnyDialogOpenPropertyKey.DependencyProperty;
		ShowMinButtonProperty = DependencyProperty.Register("ShowMinButton", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		ShowMaxRestoreButtonProperty = DependencyProperty.Register("ShowMaxRestoreButton", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		ShowCloseButtonProperty = DependencyProperty.Register("ShowCloseButton", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsMinButtonEnabledProperty = DependencyProperty.Register("IsMinButtonEnabled", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsMaxRestoreButtonEnabledProperty = DependencyProperty.Register("IsMaxRestoreButtonEnabled", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsCloseButtonEnabledProperty = DependencyProperty.Register("IsCloseButtonEnabled", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsCloseButtonEnabledWithDialogPropertyKey = DependencyProperty.RegisterReadOnly("IsCloseButtonEnabledWithDialog", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsCloseButtonEnabledWithDialogProperty = IsCloseButtonEnabledWithDialogPropertyKey.DependencyProperty;
		ShowSystemMenuProperty = DependencyProperty.Register("ShowSystemMenu", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		ShowSystemMenuOnRightClickProperty = DependencyProperty.Register("ShowSystemMenuOnRightClick", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		TitleBarHeightProperty = DependencyProperty.Register("TitleBarHeight", typeof(int), typeof(MetroWindow), new PropertyMetadata(30, TitleBarHeightPropertyChangedCallback));
		TitleCharacterCasingProperty = DependencyProperty.Register("TitleCharacterCasing", typeof(CharacterCasing), typeof(MetroWindow), new FrameworkPropertyMetadata(CharacterCasing.Upper, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.Inherits), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);
		TitleAlignmentProperty = DependencyProperty.Register("TitleAlignment", typeof(HorizontalAlignment), typeof(MetroWindow), new PropertyMetadata(HorizontalAlignment.Stretch, OnTitleAlignmentChanged));
		SaveWindowPositionProperty = DependencyProperty.Register("SaveWindowPosition", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.FalseBox));
		WindowPlacementSettingsProperty = DependencyProperty.Register("WindowPlacementSettings", typeof(IWindowPlacementSettings), typeof(MetroWindow), new PropertyMetadata(null));
		TitleForegroundProperty = DependencyProperty.Register("TitleForeground", typeof(Brush), typeof(MetroWindow));
		FlyoutsProperty = DependencyProperty.Register("Flyouts", typeof(FlyoutsControl), typeof(MetroWindow), new PropertyMetadata(null, UpdateLogicalChilds));
		WindowTransitionsEnabledProperty = DependencyProperty.Register("WindowTransitionsEnabled", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		MetroDialogOptionsProperty = DependencyProperty.Register("MetroDialogOptions", typeof(MetroDialogSettings), typeof(MetroWindow), new PropertyMetadata((object)null));
		WindowTitleBrushProperty = DependencyProperty.Register("WindowTitleBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(Brushes.Transparent));
		NonActiveWindowTitleBrushProperty = DependencyProperty.Register("NonActiveWindowTitleBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(Brushes.Gray));
		NonActiveBorderBrushProperty = DependencyProperty.Register("NonActiveBorderBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(Brushes.Gray));
		GlowBrushProperty = DependencyProperty.Register("GlowBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(null));
		NonActiveGlowBrushProperty = DependencyProperty.Register("NonActiveGlowBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(null));
		OverlayBrushProperty = DependencyProperty.Register("OverlayBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(null));
		OverlayOpacityProperty = DependencyProperty.Register("OverlayOpacity", typeof(double), typeof(MetroWindow), new PropertyMetadata(0.7));
		FlyoutOverlayBrushProperty = DependencyProperty.Register("FlyoutOverlayBrush", typeof(Brush), typeof(MetroWindow), new PropertyMetadata(null));
		OverlayFadeInProperty = DependencyProperty.Register("OverlayFadeIn", typeof(Storyboard), typeof(MetroWindow), new PropertyMetadata((object)null));
		OverlayFadeOutProperty = DependencyProperty.Register("OverlayFadeOut", typeof(Storyboard), typeof(MetroWindow), new PropertyMetadata((object)null));
		IconTemplateProperty = DependencyProperty.Register("IconTemplate", typeof(DataTemplate), typeof(MetroWindow), new PropertyMetadata(null));
		TitleTemplateProperty = DependencyProperty.Register("TitleTemplate", typeof(DataTemplate), typeof(MetroWindow), new PropertyMetadata(null));
		LeftWindowCommandsProperty = DependencyProperty.Register("LeftWindowCommands", typeof(WindowCommands), typeof(MetroWindow), new PropertyMetadata(null, OnLeftWindowCommandsPropertyChanged));
		RightWindowCommandsProperty = DependencyProperty.Register("RightWindowCommands", typeof(WindowCommands), typeof(MetroWindow), new PropertyMetadata(null, OnRightWindowCommandsPropertyChanged));
		WindowButtonCommandsProperty = DependencyProperty.Register("WindowButtonCommands", typeof(WindowButtonCommands), typeof(MetroWindow), new PropertyMetadata(null, UpdateLogicalChilds));
		LeftWindowCommandsOverlayBehaviorProperty = DependencyProperty.Register("LeftWindowCommandsOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(MetroWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Never, OnShowTitleBarPropertyChangedCallback));
		RightWindowCommandsOverlayBehaviorProperty = DependencyProperty.Register("RightWindowCommandsOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(MetroWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Never, OnShowTitleBarPropertyChangedCallback));
		WindowButtonCommandsOverlayBehaviorProperty = DependencyProperty.Register("WindowButtonCommandsOverlayBehavior", typeof(OverlayBehavior), typeof(MetroWindow), new PropertyMetadata(OverlayBehavior.Always, OnShowTitleBarPropertyChangedCallback));
		IconOverlayBehaviorProperty = DependencyProperty.Register("IconOverlayBehavior", typeof(OverlayBehavior), typeof(MetroWindow), new PropertyMetadata(OverlayBehavior.Never, OnShowTitleBarPropertyChangedCallback));
		UseNoneWindowStyleProperty = DependencyProperty.Register("UseNoneWindowStyle", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.FalseBox, OnUseNoneWindowStylePropertyChangedCallback));
		OverrideDefaultWindowCommandsBrushProperty = DependencyProperty.Register("OverrideDefaultWindowCommandsBrush", typeof(Brush), typeof(MetroWindow));
		IsWindowDraggableProperty = DependencyProperty.Register("IsWindowDraggable", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		FlyoutsStatusChangedEvent = EventManager.RegisterRoutedEvent("FlyoutsStatusChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(MetroWindow));
		WindowTransitionCompletedEvent = EventManager.RegisterRoutedEvent("WindowTransitionCompleted", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(MetroWindow));
		IgnoreTaskbarOnMaximizeProperty = DependencyProperty.Register("IgnoreTaskbarOnMaximize", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.FalseBox));
		ResizeBorderThicknessProperty = DependencyProperty.Register("ResizeBorderThickness", typeof(Thickness), typeof(MetroWindow), new PropertyMetadata(new Thickness(6.0)));
		KeepBorderOnMaximizeProperty = DependencyProperty.Register("KeepBorderOnMaximize", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.TrueBox));
		TryToBeFlickerFreeProperty = DependencyProperty.Register("TryToBeFlickerFree", typeof(bool), typeof(MetroWindow), new PropertyMetadata(BooleanBoxes.FalseBox));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MetroWindow), new FrameworkPropertyMetadata(typeof(MetroWindow)));
	}

	public MetroWindow()
	{
		SetCurrentValue(MetroDialogOptionsProperty, new MetroDialogSettings());
		InitializeWindowChromeBehavior();
		InitializeSettingsBehavior();
		InitializeGlowWindowBehavior();
		DataContextChanged += MetroWindow_DataContextChanged;
		Loaded += MetroWindow_Loaded;
	}

	private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
	{
		if (Flyouts == null)
		{
			Flyouts = new FlyoutsControl();
		}
		this.ResetAllWindowCommandsBrush();
		ThemeManager.Current.ThemeChanged += ThemeManagerOnIsThemeChanged;
		Unloaded += (object o, RoutedEventArgs args) =>
		{
			ThemeManager.Current.ThemeChanged -= ThemeManagerOnIsThemeChanged;
		};
	}

	private void InitializeWindowChromeBehavior()
	{
		BorderlessWindowBehavior value = new BorderlessWindowBehavior();
		Interaction.GetBehaviors(this).Add(value);
	}

	private void InitializeGlowWindowBehavior()
	{
		GlowWindowBehavior glowWindowBehavior = new GlowWindowBehavior();
		BindingOperations.SetBinding(glowWindowBehavior, GlowWindowBehavior.ResizeBorderThicknessProperty, new Binding
		{
			Path = new PropertyPath(ResizeBorderThicknessProperty),
			Source = this
		});
		BindingOperations.SetBinding(glowWindowBehavior, GlowWindowBehavior.GlowBrushProperty, new Binding
		{
			Path = new PropertyPath(GlowBrushProperty),
			Source = this
		});
		BindingOperations.SetBinding(glowWindowBehavior, GlowWindowBehavior.NonActiveGlowBrushProperty, new Binding
		{
			Path = new PropertyPath(NonActiveGlowBrushProperty),
			Source = this
		});
		Interaction.GetBehaviors(this).Add(glowWindowBehavior);
	}

	private void InitializeSettingsBehavior()
	{
		WindowsSettingBehavior value = new WindowsSettingBehavior();
		Interaction.GetBehaviors(this).Add(value);
	}

	private void InitializeBehaviors()
	{
	}

	protected override async void OnClosing(CancelEventArgs e)
	{
		if (!e.Cancel)
		{
			BaseMetroDialog baseMetroDialog = await this.GetCurrentDialogAsync<BaseMetroDialog>();
			e.Cancel = baseMetroDialog != null && (ShowDialogsOverTitleBar || baseMetroDialog.DialogSettings == null || !baseMetroDialog.DialogSettings.OwnerCanCloseWithDialog);
		}
		base.OnClosing(e);
	}

	private void MetroWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (LeftWindowCommands != null)
		{
			LeftWindowCommands.DataContext = DataContext;
		}
		if (RightWindowCommands != null)
		{
			RightWindowCommands.DataContext = DataContext;
		}
		if (WindowButtonCommands != null)
		{
			WindowButtonCommands.DataContext = DataContext;
		}
		if (Flyouts != null)
		{
			Flyouts.DataContext = DataContext;
		}
	}

	private void MetroWindow_SizeChanged(object sender, RoutedEventArgs e)
	{
		if (TitleAlignment == HorizontalAlignment.Center)
		{
			double num = ActualWidth / 2.0;
			Thickness thickness = (Thickness)titleBar.GetValue(FrameworkElement.MarginProperty);
			double num2 = (titleBar.DesiredSize.Width - thickness.Left - thickness.Right) / 2.0;
			double num3 = icon?.ActualWidth ?? 0.0;
			double num4 = LeftWindowCommands?.ActualWidth ?? 0.0;
			double num5 = RightWindowCommands?.ActualWidth ?? 0.0;
			double num6 = WindowButtonCommands?.ActualWidth ?? 0.0;
			double num7 = num3 + num4;
			double num8 = num5 + num6;
			double num9 = num7 + num2 + 5.0;
			double num10 = num8 + num2 + 5.0;
			if (num9 < num && num10 < num)
			{
				titleBar.SetCurrentValue(FrameworkElement.MarginProperty, default(Thickness));
				Grid.SetColumn(titleBar, 0);
				Grid.SetColumnSpan(titleBar, 5);
			}
			else
			{
				titleBar.SetCurrentValue(FrameworkElement.MarginProperty, new Thickness(num4, 0.0, num5, 0.0));
				Grid.SetColumn(titleBar, 2);
				Grid.SetColumnSpan(titleBar, 1);
			}
		}
	}

	private void ThemeManagerOnIsThemeChanged(object sender, ThemeChangedEventArgs e)
	{
		this.Invoke(() =>
		{
			List<Flyout> list = Flyouts.GetFlyouts().ToList();
			List<FlyoutsControl> source = (Content as DependencyObject).FindChildren<FlyoutsControl>(forceUsingTheVisualTreeHelper: true).ToList();
			if (source.Any())
			{
				list.AddRange(source.SelectMany((FlyoutsControl flyoutsControl) => flyoutsControl.GetFlyouts()));
			}
			if (!list.Any())
			{
				this.ResetAllWindowCommandsBrush();
			}
			else
			{
				foreach (Flyout item in list)
				{
					item.ChangeFlyoutTheme(e.NewTheme);
				}
				this.HandleWindowCommandsForFlyouts(list);
			}
		});
	}

	private void FlyoutsPreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.OriginalSource is DependencyObject dependencyObject && (dependencyObject.TryFindParent<Flyout>() != null || object.Equals(dependencyObject, overlayBox) || dependencyObject.TryFindParent<BaseMetroDialog>() != null || object.Equals(dependencyObject.TryFindParent<ContentControl>(), icon) || dependencyObject.TryFindParent<WindowCommands>() != null || dependencyObject.TryFindParent<WindowButtonCommands>() != null))
		{
			return;
		}
		if (!Flyouts.OverrideExternalCloseButton.HasValue)
		{
			foreach (Flyout item in from x in Flyouts.GetFlyouts()
				where x.IsOpen && x.ExternalCloseButton == e.ChangedButton && (!x.IsPinned || Flyouts.OverrideIsPinned)
				select x)
			{
				item.IsOpen = false;
			}
			return;
		}
		if (Flyouts.OverrideExternalCloseButton != e.ChangedButton)
		{
			return;
		}
		foreach (Flyout item2 in from x in Flyouts.GetFlyouts()
			where x.IsOpen && (!x.IsPinned || Flyouts.OverrideIsPinned)
			select x)
		{
			item2.IsOpen = false;
		}
	}

	private static void UpdateLogicalChilds(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is MetroWindow metroWindow)
		{
			if (e.OldValue is FrameworkElement child)
			{
				metroWindow.RemoveLogicalChild(child);
			}
			if (e.NewValue is FrameworkElement frameworkElement)
			{
				metroWindow.AddLogicalChild(frameworkElement);
				frameworkElement.DataContext = metroWindow.DataContext;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		LeftWindowCommandsPresenter = GetTemplateChild("PART_LeftWindowCommands") as ContentPresenter;
		RightWindowCommandsPresenter = GetTemplateChild("PART_RightWindowCommands") as ContentPresenter;
		WindowButtonCommandsPresenter = GetTemplateChild("PART_WindowButtonCommands") as ContentPresenter;
		if (LeftWindowCommands == null)
		{
			LeftWindowCommands = new WindowCommands();
		}
		if (RightWindowCommands == null)
		{
			RightWindowCommands = new WindowCommands();
		}
		if (WindowButtonCommands == null)
		{
			WindowButtonCommands = new WindowButtonCommands();
		}
		LeftWindowCommands.SetValue(WindowCommands.ParentWindowPropertyKey, this);
		RightWindowCommands.SetValue(WindowCommands.ParentWindowPropertyKey, this);
		WindowButtonCommands.SetValue(WindowButtonCommands.ParentWindowPropertyKey, this);
		overlayBox = GetTemplateChild("PART_OverlayBox") as Grid;
		metroActiveDialogContainer = GetTemplateChild("PART_MetroActiveDialogContainer") as Grid;
		metroInactiveDialogContainer = GetTemplateChild("PART_MetroInactiveDialogsContainer") as Grid;
		flyoutModal = (Rectangle)GetTemplateChild("PART_FlyoutModal");
		flyoutModal.PreviewMouseDown += FlyoutsPreviewMouseDown;
		PreviewMouseDown += FlyoutsPreviewMouseDown;
		icon = GetTemplateChild("PART_Icon") as FrameworkElement;
		titleBar = GetTemplateChild("PART_TitleBar") as UIElement;
		titleBarBackground = GetTemplateChild("PART_WindowTitleBackground") as UIElement;
		windowTitleThumb = GetTemplateChild("PART_WindowTitleThumb") as Thumb;
		flyoutModalDragMoveThumb = GetTemplateChild("PART_FlyoutModalDragMoveThumb") as Thumb;
		SetVisibiltyForAllTitleElements();
		if (GetTemplateChild("PART_Content") is MetroContentControl metroContentControl)
		{
			metroContentControl.TransitionCompleted += (object sender, RoutedEventArgs args) =>
			{
				RaiseEvent(new RoutedEventArgs(WindowTransitionCompletedEvent));
			};
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new MetroWindowAutomationPeer(this);
	}

	private void ClearWindowEvents()
	{
		if (windowTitleThumb != null)
		{
			windowTitleThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
			windowTitleThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
			windowTitleThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			windowTitleThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (titleBar is IMetroThumb metroThumb)
		{
			metroThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
			metroThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
			metroThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			metroThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (flyoutModalDragMoveThumb != null)
		{
			flyoutModalDragMoveThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
			flyoutModalDragMoveThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
			flyoutModalDragMoveThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			flyoutModalDragMoveThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (icon != null)
		{
			icon.MouseDown -= IconMouseDown;
		}
		SizeChanged -= MetroWindow_SizeChanged;
	}

	private void SetWindowEvents()
	{
		ClearWindowEvents();
		if (icon != null && icon.Visibility == Visibility.Visible)
		{
			icon.MouseDown += IconMouseDown;
		}
		if (windowTitleThumb != null)
		{
			windowTitleThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
			windowTitleThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
			windowTitleThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			windowTitleThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (titleBar is IMetroThumb metroThumb)
		{
			metroThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
			metroThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
			metroThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			metroThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (flyoutModalDragMoveThumb != null)
		{
			flyoutModalDragMoveThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
			flyoutModalDragMoveThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
			flyoutModalDragMoveThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
			flyoutModalDragMoveThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
		}
		if (titleBar != null && TitleAlignment == HorizontalAlignment.Center)
		{
			SizeChanged += MetroWindow_SizeChanged;
		}
	}

	private void IconMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			if (e.ClickCount == 2)
			{
				Close();
			}
			else if (ShowSystemMenu)
			{
				ControlzEx.Windows.Shell.SystemCommands.ShowSystemMenuPhysicalCoordinates(this, PointToScreen(new Point(BorderThickness.Left, (double)TitleBarHeight + BorderThickness.Top)));
			}
		}
	}

	private void WindowTitleThumbOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		DoWindowTitleThumbOnPreviewMouseLeftButtonUp(this, e);
	}

	private void WindowTitleThumbMoveOnDragDelta(object sender, DragDeltaEventArgs dragDeltaEventArgs)
	{
		DoWindowTitleThumbMoveOnDragDelta(sender as IMetroThumb, this, dragDeltaEventArgs);
	}

	private void WindowTitleThumbChangeWindowStateOnMouseDoubleClick(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		DoWindowTitleThumbChangeWindowStateOnMouseDoubleClick(this, mouseButtonEventArgs);
	}

	private void WindowTitleThumbSystemMenuOnMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		DoWindowTitleThumbSystemMenuOnMouseRightButtonUp(this, e);
	}

	internal static void DoWindowTitleThumbOnPreviewMouseLeftButtonUp(MetroWindow window, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (mouseButtonEventArgs.Source == mouseButtonEventArgs.OriginalSource)
		{
			Mouse.Capture(null);
		}
	}

	internal static void DoWindowTitleThumbMoveOnDragDelta(IMetroThumb thumb, MetroWindow window, DragDeltaEventArgs dragDeltaEventArgs)
	{
		if (thumb == null)
		{
			throw new ArgumentNullException("thumb");
		}
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		if (!window.IsWindowDraggable || (!(Math.Abs(dragDeltaEventArgs.HorizontalChange) > 2.0) && !(Math.Abs(dragDeltaEventArgs.VerticalChange) > 2.0)))
		{
			return;
		}
		window.VerifyAccess();
		bool flag = window.WindowState == WindowState.Maximized;
		bool flag2 = Mouse.GetPosition(thumb).Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0;
		if (!flag2 & flag)
		{
			return;
		}
		UnsafeNativeMethods.ReleaseCapture();
		if (flag)
		{
			EventHandler windowOnStateChanged = null;
			windowOnStateChanged = (object sender, EventArgs args) =>
			{
				window.StateChanged -= windowOnStateChanged;
				if (window.WindowState == WindowState.Normal)
				{
					Mouse.Capture(thumb, CaptureMode.Element);
				}
			};
			window.StateChanged -= windowOnStateChanged;
			window.StateChanged += windowOnStateChanged;
		}
		IntPtr criticalHandle = window.CriticalHandle;
		Point point = window.PointToScreen(Mouse.GetPosition(window));
		int num = (int)point.X;
		int num2 = (int)point.Y;
		NativeMethods.SendMessage(criticalHandle, WM.NCLBUTTONDOWN, (IntPtr)2, new IntPtr(num | (num2 << 16)));
	}

	internal static void DoWindowTitleThumbChangeWindowStateOnMouseDoubleClick(MetroWindow window, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (mouseButtonEventArgs.ChangedButton != MouseButton.Left)
		{
			return;
		}
		bool flag = window.ResizeMode == ResizeMode.CanResizeWithGrip || window.ResizeMode == ResizeMode.CanResize;
		bool flag2 = Mouse.GetPosition(window).Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0;
		if (flag & flag2)
		{
			if (window.WindowState == WindowState.Normal)
			{
				ControlzEx.Windows.Shell.SystemCommands.MaximizeWindow(window);
			}
			else
			{
				ControlzEx.Windows.Shell.SystemCommands.RestoreWindow(window);
			}
			mouseButtonEventArgs.Handled = true;
		}
	}

	internal static void DoWindowTitleThumbSystemMenuOnMouseRightButtonUp(MetroWindow window, MouseButtonEventArgs e)
	{
		if (window.ShowSystemMenuOnRightClick)
		{
			Point position = e.GetPosition(window);
			if ((position.Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0) || (window.UseNoneWindowStyle && window.TitleBarHeight <= 0))
			{
				ControlzEx.Windows.Shell.SystemCommands.ShowSystemMenuPhysicalCoordinates(window, window.PointToScreen(position));
			}
		}
	}

	internal T GetPart<T>(string name) where T : class
	{
		return GetTemplateChild(name) as T;
	}

	internal DependencyObject GetPart(string name)
	{
		return GetTemplateChild(name);
	}

	internal void HandleFlyoutStatusChange(Flyout flyout, IList<Flyout> visibleFlyouts)
	{
		int num = (flyout.IsOpen ? (Panel.GetZIndex(flyout) + 3) : (visibleFlyouts.Count() + 2));
		icon?.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!IconOverlayBehavior.HasFlag(OverlayBehavior.Flyouts)) ? 1 : num) : 0);
		LeftWindowCommandsPresenter?.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? 1 : 0);
		RightWindowCommandsPresenter?.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? 1 : 0);
		WindowButtonCommandsPresenter?.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!WindowButtonCommandsOverlayBehavior.HasFlag(OverlayBehavior.Flyouts)) ? 1 : num) : 0);
		this.HandleWindowCommandsForFlyouts(visibleFlyouts);
		if (flyoutModal != null)
		{
			flyoutModal.Visibility = ((!visibleFlyouts.Any((Flyout x) => x.IsModal)) ? Visibility.Hidden : Visibility.Visible);
		}
		RaiseEvent(new FlyoutStatusChangedRoutedEventArgs(FlyoutsStatusChangedEvent, this)
		{
			ChangedFlyout = flyout
		});
	}
}
