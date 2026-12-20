using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Automation.Peers;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[ContentProperty("Content")]
[TemplatePart(Name = "HeaderContentPresenter", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "ContentPresenter", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "OffContentPresenter", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "OnContentPresenter", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "SwitchKnobBounds", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "SwitchKnob", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "KnobTranslateTransform", Type = typeof(TranslateTransform))]
[TemplatePart(Name = "SwitchThumb", Type = typeof(Thumb))]
[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "MouseOver")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Pressed")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Disabled")]
[TemplateVisualState(GroupName = "ContentStates", Name = "OffContent")]
[TemplateVisualState(GroupName = "ContentStates", Name = "OnContent")]
[TemplateVisualState(GroupName = "ToggleStates", Name = "Dragging")]
[TemplateVisualState(GroupName = "ToggleStates", Name = "Off")]
[TemplateVisualState(GroupName = "ToggleStates", Name = "On")]
internal class ToggleSwitch : HeaderedContentControl, ICommandSource
{
	private const string ContentStatesGroup = "ContentStates";

	private const string OffContentState = "OffContent";

	private const string OnContentState = "OnContent";

	private const string ToggleStatesGroup = "ToggleStates";

	private const string DraggingState = "Dragging";

	private const string OffState = "Off";

	private const string OnState = "On";

	private double onTranslation;

	private double startTranslation;

	private bool wasDragged;

	public static readonly DependencyProperty ContentDirectionProperty;

	public static readonly DependencyProperty ContentPaddingProperty;

	public static readonly DependencyProperty IsOnProperty;

	public static readonly DependencyProperty OnContentProperty;

	public static readonly DependencyProperty OnContentTemplateProperty;

	public static readonly DependencyProperty OnContentTemplateSelectorProperty;

	public static readonly DependencyProperty OnContentStringFormatProperty;

	public static readonly DependencyProperty OffContentProperty;

	public static readonly DependencyProperty OffContentTemplateProperty;

	public static readonly DependencyProperty OffContentTemplateSelectorProperty;

	public static readonly DependencyProperty OffContentStringFormatProperty;

	private static readonly DependencyPropertyKey IsPressedPropertyKey;

	public static readonly DependencyProperty IsPressedProperty;

	public static readonly DependencyProperty CommandProperty;

	public static readonly DependencyProperty OnCommandProperty;

	public static readonly DependencyProperty OffCommandProperty;

	public static readonly DependencyProperty CommandParameterProperty;

	public static readonly DependencyProperty CommandTargetProperty;

	private bool canExecute = true;

	private ContentPresenter HeaderContentPresenter { get; set; }

	private ContentPresenter ContentPresenter { get; set; }

	private ContentPresenter OffContentPresenter { get; set; }

	private ContentPresenter OnContentPresenter { get; set; }

	private FrameworkElement SwitchKnobBounds { get; set; }

	private FrameworkElement SwitchKnob { get; set; }

	private TranslateTransform KnobTranslateTransform { get; set; }

	private Thumb SwitchThumb { get; set; }

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public FlowDirection ContentDirection
	{
		get
		{
			return (FlowDirection)GetValue(ContentDirectionProperty);
		}
		set
		{
			SetValue(ContentDirectionProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public Thickness ContentPadding
	{
		get
		{
			return (Thickness)GetValue(ContentPaddingProperty);
		}
		set
		{
			SetValue(ContentPaddingProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public bool IsOn
	{
		get
		{
			return (bool)GetValue(IsOnProperty);
		}
		set
		{
			SetValue(IsOnProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("MahApps.Metro")]
	public object OnContent
	{
		get
		{
			return GetValue(OnContentProperty);
		}
		set
		{
			SetValue(OnContentProperty, value);
		}
	}

	public DataTemplate OnContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(OnContentTemplateProperty);
		}
		set
		{
			SetValue(OnContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public DataTemplateSelector OnContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(OnContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(OnContentTemplateSelectorProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string OnContentStringFormat
	{
		get
		{
			return (string)GetValue(OnContentStringFormatProperty);
		}
		set
		{
			SetValue(OnContentStringFormatProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public object OffContent
	{
		get
		{
			return GetValue(OffContentProperty);
		}
		set
		{
			SetValue(OffContentProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public DataTemplate OffContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(OffContentTemplateProperty);
		}
		set
		{
			SetValue(OffContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public DataTemplateSelector OffContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(OffContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(OffContentTemplateSelectorProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string OffContentStringFormat
	{
		get
		{
			return (string)GetValue(OffContentStringFormatProperty);
		}
		set
		{
			SetValue(OffContentStringFormatProperty, value);
		}
	}

	[Browsable(false)]
	[ReadOnly(true)]
	[Category("MahApps.Metro")]
	public bool IsPressed
	{
		get
		{
			return (bool)GetValue(IsPressedProperty);
		}
		protected set
		{
			SetValue(IsPressedPropertyKey, BooleanBoxes.Box(value));
		}
	}

	[Category("MahApps.Metro")]
	public ICommand Command
	{
		get
		{
			return (ICommand)GetValue(CommandProperty);
		}
		set
		{
			SetValue(CommandProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public ICommand OnCommand
	{
		get
		{
			return (ICommand)GetValue(OnCommandProperty);
		}
		set
		{
			SetValue(OnCommandProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public ICommand OffCommand
	{
		get
		{
			return (ICommand)GetValue(OffCommandProperty);
		}
		set
		{
			SetValue(OffCommandProperty, value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return GetValue(CommandParameterProperty);
		}
		set
		{
			SetValue(CommandParameterProperty, value);
		}
	}

	public IInputElement CommandTarget
	{
		get
		{
			return (IInputElement)GetValue(CommandTargetProperty);
		}
		set
		{
			SetValue(CommandTargetProperty, value);
		}
	}

	protected override bool IsEnabledCore
	{
		get
		{
			if (base.IsEnabledCore)
			{
				return CanExecute;
			}
			return false;
		}
	}

	private bool CanExecute
	{
		get
		{
			return canExecute;
		}
		set
		{
			if (value != canExecute)
			{
				canExecute = value;
				CoerceValue(UIElement.IsEnabledProperty);
			}
		}
	}

	public event RoutedEventHandler Toggled;

	private static void OnIsOnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ToggleSwitch toggleSwitch && e.NewValue != e.OldValue && e.NewValue is bool newValue && e.OldValue is bool oldValue)
		{
			if (UIElementAutomationPeer.FromElement(toggleSwitch) is ToggleSwitchAutomationPeer toggleSwitchAutomationPeer)
			{
				toggleSwitchAutomationPeer.RaiseToggleStatePropertyChangedEvent(oldValue, newValue);
			}
			toggleSwitch.OnToggled();
			toggleSwitch.UpdateVisualStates(useTransitions: true);
		}
	}

	private static void OnOnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ToggleSwitch)d).OnOnContentChanged(e.OldValue, e.NewValue);
	}

	protected virtual void OnOnContentChanged(object oldContent, object newContent)
	{
	}

	private static void OnOffContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ToggleSwitch)d).OnOffContentChanged(e.OldValue, e.NewValue);
	}

	protected virtual void OnOffContentChanged(object oldContent, object newContent)
	{
	}

	protected virtual void OnToggled()
	{
		Toggled?.Invoke(this, new RoutedEventArgs());
	}

	static ToggleSwitch()
	{
		ContentDirectionProperty = DependencyProperty.Register("ContentDirection", typeof(FlowDirection), typeof(ToggleSwitch), new PropertyMetadata(FlowDirection.LeftToRight));
		ContentPaddingProperty = DependencyProperty.Register("ContentPadding", typeof(Thickness), typeof(ToggleSwitch), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsParentMeasure));
		IsOnProperty = DependencyProperty.Register("IsOn", typeof(bool), typeof(ToggleSwitch), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal, OnIsOnChanged));
		OnContentProperty = DependencyProperty.Register("OnContent", typeof(object), typeof(ToggleSwitch), new FrameworkPropertyMetadata("On", OnOnContentChanged));
		OnContentTemplateProperty = DependencyProperty.Register("OnContentTemplate", typeof(DataTemplate), typeof(ToggleSwitch));
		OnContentTemplateSelectorProperty = DependencyProperty.Register("OnContentTemplateSelector", typeof(DataTemplateSelector), typeof(ToggleSwitch), new FrameworkPropertyMetadata((object)null));
		OnContentStringFormatProperty = DependencyProperty.Register("OnContentStringFormat", typeof(string), typeof(ToggleSwitch), new FrameworkPropertyMetadata((object)null));
		OffContentProperty = DependencyProperty.Register("OffContent", typeof(object), typeof(ToggleSwitch), new FrameworkPropertyMetadata("Off", OnOffContentChanged));
		OffContentTemplateProperty = DependencyProperty.Register("OffContentTemplate", typeof(DataTemplate), typeof(ToggleSwitch));
		OffContentTemplateSelectorProperty = DependencyProperty.Register("OffContentTemplateSelector", typeof(DataTemplateSelector), typeof(ToggleSwitch), new FrameworkPropertyMetadata((object)null));
		OffContentStringFormatProperty = DependencyProperty.Register("OffContentStringFormat", typeof(string), typeof(ToggleSwitch), new FrameworkPropertyMetadata((object)null));
		IsPressedPropertyKey = DependencyProperty.RegisterReadOnly("IsPressed", typeof(bool), typeof(ToggleSwitch), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
		IsPressedProperty = IsPressedPropertyKey.DependencyProperty;
		CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(ToggleSwitch), new PropertyMetadata(null, OnCommandChanged));
		OnCommandProperty = DependencyProperty.Register("OnCommand", typeof(ICommand), typeof(ToggleSwitch), new PropertyMetadata(null, OnCommandChanged));
		OffCommandProperty = DependencyProperty.Register("OffCommand", typeof(ICommand), typeof(ToggleSwitch), new PropertyMetadata(null, OnCommandChanged));
		CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(ToggleSwitch), new PropertyMetadata(null));
		CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(ToggleSwitch), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ToggleSwitch), new FrameworkPropertyMetadata(typeof(ToggleSwitch)));
		EventManager.RegisterClassHandler(typeof(ToggleSwitch), UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler(OnMouseLeftButtonDown), handledEventsToo: true);
	}

	public ToggleSwitch()
	{
		IsEnabledChanged += OnIsEnabledChanged;
	}

	public override void OnApplyTemplate()
	{
		if (SwitchKnobBounds != null && SwitchKnob != null && KnobTranslateTransform != null && SwitchThumb != null)
		{
			SwitchThumb.DragStarted -= OnSwitchThumbDragStarted;
			SwitchThumb.DragDelta -= OnSwitchThumbDragDelta;
			SwitchThumb.DragCompleted -= OnSwitchThumbDragCompleted;
		}
		base.OnApplyTemplate();
		HeaderContentPresenter = GetTemplateChild("HeaderContentPresenter") as ContentPresenter;
		ContentPresenter = GetTemplateChild("ContentPresenter") as ContentPresenter;
		OffContentPresenter = GetTemplateChild("OffContentPresenter") as ContentPresenter;
		OnContentPresenter = GetTemplateChild("OnContentPresenter") as ContentPresenter;
		SwitchKnobBounds = GetTemplateChild("SwitchKnobBounds") as FrameworkElement;
		SwitchKnob = GetTemplateChild("SwitchKnob") as FrameworkElement;
		KnobTranslateTransform = GetTemplateChild("KnobTranslateTransform") as TranslateTransform;
		SwitchThumb = GetTemplateChild("SwitchThumb") as Thumb;
		if (SwitchKnobBounds != null && SwitchKnob != null && KnobTranslateTransform != null && SwitchThumb != null)
		{
			SwitchThumb.DragStarted += OnSwitchThumbDragStarted;
			SwitchThumb.DragDelta += OnSwitchThumbDragDelta;
			SwitchThumb.DragCompleted += OnSwitchThumbDragCompleted;
		}
		UpdateHeaderContentPresenterVisibility();
		UpdateContentPresenterVisibility();
		UpdateVisualStates(useTransitions: false);
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		UpdateVisualStates(useTransitions: true);
	}

	private static void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is ToggleSwitch { IsKeyboardFocusWithin: false } toggleSwitch)
		{
			e.Handled = toggleSwitch.Focus() || e.Handled;
		}
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
			Toggle();
		}
		base.OnKeyUp(e);
	}

	protected override void OnHeaderChanged(object oldHeader, object newHeader)
	{
		base.OnHeaderChanged(oldHeader, newHeader);
		UpdateHeaderContentPresenterVisibility();
	}

	private void UpdateHeaderContentPresenterVisibility()
	{
		if (HeaderContentPresenter != null)
		{
			bool flag = (Header is string value && !string.IsNullOrEmpty(value)) || Header != null;
			HeaderContentPresenter.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		UpdateContentPresenterVisibility();
	}

	private void UpdateContentPresenterVisibility()
	{
		if (ContentPresenter != null)
		{
			bool flag = (Content is string value && !string.IsNullOrEmpty(value)) || Content != null;
			ContentPresenter.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			OffContentPresenter.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			OnContentPresenter.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == UIElement.IsMouseOverProperty)
		{
			UpdateVisualStates(useTransitions: true);
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		if (SwitchKnobBounds != null && SwitchKnob != null)
		{
			onTranslation = SwitchKnobBounds.ActualWidth - SwitchKnob.ActualWidth - SwitchKnob.Margin.Left - SwitchKnob.Margin.Right;
		}
	}

	private void OnSwitchThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		e.Handled = true;
		IsPressed = true;
		wasDragged = false;
		startTranslation = KnobTranslateTransform.X;
		UpdateVisualStates(useTransitions: true);
		KnobTranslateTransform.X = startTranslation;
	}

	private void OnSwitchThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		e.Handled = true;
		if (e.HorizontalChange != 0.0)
		{
			wasDragged = Math.Abs(e.HorizontalChange) >= SystemParameters.MinimumHorizontalDragDistance;
			double val = startTranslation + e.HorizontalChange;
			KnobTranslateTransform.X = Math.Max(0.0, Math.Min(onTranslation, val));
		}
	}

	private void OnSwitchThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		e.Handled = true;
		IsPressed = false;
		if (wasDragged)
		{
			if (!IsOn && KnobTranslateTransform.X + SwitchKnob.ActualWidth / 2.0 >= SwitchKnobBounds.ActualWidth / 2.0)
			{
				Toggle();
			}
			else if (IsOn && KnobTranslateTransform.X + SwitchKnob.ActualWidth / 2.0 <= SwitchKnobBounds.ActualWidth / 2.0)
			{
				Toggle();
			}
			else
			{
				UpdateVisualStates(useTransitions: true);
			}
		}
		else
		{
			Toggle();
		}
		wasDragged = false;
	}

	private void UpdateVisualStates(bool useTransitions)
	{
		string stateName;
		if (IsEnabled)
		{
			if (IsPressed)
			{
				stateName = "Pressed";
			}
			else
			{
				stateName = ((!IsMouseOver) ? "Normal" : "MouseOver");
			}
		}
		else
		{
			stateName = "Disabled";
		}
		VisualStateManager.GoToState(this, stateName, useTransitions);
		if (SwitchThumb == null || !SwitchThumb.IsDragging)
		{
			stateName = (IsOn ? "On" : "Off");
		}
		else
		{
			stateName = "Dragging";
		}
		VisualStateManager.GoToState(this, stateName, useTransitions);
		VisualStateManager.GoToState(this, IsOn ? "OnContent" : "OffContent", useTransitions);
	}

	private void Toggle()
	{
		bool flag = !IsOn;
		SetCurrentValue(IsOnProperty, BooleanBoxes.Box(flag));
		CommandHelpers.ExecuteCommandSource(this);
		CommandHelpers.ExecuteCommandSource(this, flag ? OnCommand : OffCommand);
	}

	private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ToggleSwitch)d).OnCommandChanged((ICommand)e.OldValue, (ICommand)e.NewValue);
	}

	private void OnCommandChanged(ICommand oldCommand, ICommand newCommand)
	{
		if (oldCommand != null)
		{
			UnhookCommand(oldCommand);
		}
		if (newCommand != null)
		{
			HookCommand(newCommand);
		}
	}

	private void UnhookCommand(ICommand command)
	{
		CanExecuteChangedEventManager.RemoveHandler(command, OnCanExecuteChanged);
		UpdateCanExecute();
	}

	private void HookCommand(ICommand command)
	{
		CanExecuteChangedEventManager.AddHandler(command, OnCanExecuteChanged);
		UpdateCanExecute();
	}

	private void OnCanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		CanExecute = Command == null || CommandHelpers.CanExecuteCommandSource(this);
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new ToggleSwitchAutomationPeer(this);
	}

	internal void AutomationPeerToggle()
	{
		Toggle();
	}
}
