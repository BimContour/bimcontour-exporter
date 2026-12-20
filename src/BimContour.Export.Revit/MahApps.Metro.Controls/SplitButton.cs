using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[ContentProperty("ItemsSource")]
[TemplatePart(Name = "PART_Container", Type = typeof(Grid))]
[TemplatePart(Name = "PART_Button", Type = typeof(Button))]
[TemplatePart(Name = "PART_ButtonContent", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_Expander", Type = typeof(Button))]
[StyleTypedProperty(Property = "ButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "ButtonArrowStyle", StyleTargetType = typeof(Button))]
internal class SplitButton : ComboBox, ICommandSource
{
	public static readonly RoutedEvent ClickEvent;

	public static readonly DependencyProperty ExtraTagProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty IconProperty;

	public static readonly DependencyProperty IconTemplateProperty;

	public static readonly DependencyProperty CommandProperty;

	public static readonly DependencyProperty CommandTargetProperty;

	public static readonly DependencyProperty CommandParameterProperty;

	public static readonly DependencyProperty ButtonStyleProperty;

	public static readonly DependencyProperty ButtonArrowStyleProperty;

	public static readonly DependencyProperty ArrowBrushProperty;

	public static readonly DependencyProperty ArrowMouseOverBrushProperty;

	public static readonly DependencyProperty ArrowPressedBrushProperty;

	private bool canExecute = true;

	private Button button;

	private Button expanderButton;

	public object ExtraTag
	{
		get
		{
			return GetValue(ExtraTagProperty);
		}
		set
		{
			SetValue(ExtraTagProperty, value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	[Bindable(true)]
	public object Icon
	{
		get
		{
			return GetValue(IconProperty);
		}
		set
		{
			SetValue(IconProperty, value);
		}
	}

	[Bindable(true)]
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

	public Style ButtonStyle
	{
		get
		{
			return (Style)GetValue(ButtonStyleProperty);
		}
		set
		{
			SetValue(ButtonStyleProperty, value);
		}
	}

	public Style ButtonArrowStyle
	{
		get
		{
			return (Style)GetValue(ButtonArrowStyleProperty);
		}
		set
		{
			SetValue(ButtonArrowStyleProperty, value);
		}
	}

	public Brush ArrowBrush
	{
		get
		{
			return (Brush)GetValue(ArrowBrushProperty);
		}
		set
		{
			SetValue(ArrowBrushProperty, value);
		}
	}

	public Brush ArrowMouseOverBrush
	{
		get
		{
			return (Brush)GetValue(ArrowMouseOverBrushProperty);
		}
		set
		{
			SetValue(ArrowMouseOverBrushProperty, value);
		}
	}

	public Brush ArrowPressedBrush
	{
		get
		{
			return (Brush)GetValue(ArrowPressedBrushProperty);
		}
		set
		{
			SetValue(ArrowPressedBrushProperty, value);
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

	public event RoutedEventHandler Click
	{
		add
		{
			AddHandler(ClickEvent, value);
		}
		remove
		{
			RemoveHandler(ClickEvent, value);
		}
	}

	private static void OnCommandPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		(dependencyObject as SplitButton)?.OnCommandChanged((ICommand)e.OldValue, (ICommand)e.NewValue);
	}

	static SplitButton()
	{
		ClickEvent = EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SplitButton));
		ExtraTagProperty = DependencyProperty.Register("ExtraTag", typeof(object), typeof(SplitButton));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(SplitButton), new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsMeasure));
		IconProperty = DependencyProperty.Register("Icon", typeof(object), typeof(SplitButton));
		IconTemplateProperty = DependencyProperty.Register("IconTemplate", typeof(DataTemplate), typeof(SplitButton));
		CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(SplitButton), new PropertyMetadata(null, OnCommandPropertyChangedCallback));
		CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(SplitButton), new PropertyMetadata(null));
		CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(SplitButton), new PropertyMetadata(null));
		ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(SplitButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));
		ButtonArrowStyleProperty = DependencyProperty.Register("ButtonArrowStyle", typeof(Style), typeof(SplitButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));
		ArrowBrushProperty = DependencyProperty.Register("ArrowBrush", typeof(Brush), typeof(SplitButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		ArrowMouseOverBrushProperty = DependencyProperty.Register("ArrowMouseOverBrush", typeof(Brush), typeof(SplitButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		ArrowPressedBrushProperty = DependencyProperty.Register("ArrowPressedBrush", typeof(Brush), typeof(SplitButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SplitButton), new FrameworkPropertyMetadata(typeof(SplitButton)));
		ComboBox.IsEditableProperty.OverrideMetadata(typeof(SplitButton), new FrameworkPropertyMetadata(false, null, CoerceIsEditableProperty));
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

	private static object CoerceIsEditableProperty(DependencyObject dependencyObject, object value)
	{
		return false;
	}

	private void ButtonClick(object sender, RoutedEventArgs e)
	{
		CommandHelpers.ExecuteCommandSource(this);
		e.RoutedEvent = ClickEvent;
		RaiseEvent(e);
		SetCurrentValue(ComboBox.IsDropDownOpenProperty, BooleanBoxes.FalseBox);
	}

	private void ExpanderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		SetCurrentValue(ComboBox.IsDropDownOpenProperty, BooleanBoxes.Box(!IsDropDownOpen));
		e.Handled = true;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (button != null)
		{
			button.Click -= ButtonClick;
		}
		button = GetTemplateChild("PART_Button") as Button;
		if (button != null)
		{
			button.Click += ButtonClick;
		}
		if (expanderButton != null)
		{
			expanderButton.PreviewMouseLeftButtonDown -= ExpanderMouseLeftButtonDown;
		}
		expanderButton = GetTemplateChild("PART_Expander") as Button;
		if (expanderButton != null)
		{
			expanderButton.PreviewMouseLeftButtonDown += ExpanderMouseLeftButtonDown;
		}
	}
}
