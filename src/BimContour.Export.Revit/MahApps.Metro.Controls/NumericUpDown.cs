using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_NumericUp", Type = typeof(RepeatButton))]
[TemplatePart(Name = "PART_NumericDown", Type = typeof(RepeatButton))]
[TemplatePart(Name = "PART_TextBox", Type = typeof(TextBox))]
internal class NumericUpDown : Control
{
	private const string PART_NumericDown = "PART_NumericDown";

	private const string PART_NumericUp = "PART_NumericUp";

	private const string PART_TextBox = "PART_TextBox";

	private const string PART_ContentHost = "PART_ContentHost";

	private const double DefaultInterval = 1.0;

	private const int DefaultDelay = 500;

	private static readonly Regex RegexStringFormatHexadecimal;

	private const string RawRegexNumberString = "[-+]?(?<![0-9][<DecimalSeparator><GroupSeparator>])[<DecimalSeparator><GroupSeparator>]?[0-9]+(?:[<DecimalSeparator><GroupSeparator>\\s][0-9]+)*[<DecimalSeparator><GroupSeparator>]?[0-9]?(?:[eE][-+]?[0-9]+)?(?!\\.[0-9])";

	private Regex regexNumber;

	private static readonly Regex RegexHexadecimal;

	private static readonly Regex RegexStringFormat;

	private Lazy<PropertyInfo> handlesMouseWheelScrolling = new Lazy<PropertyInfo>();

	private double internalIntervalMultiplierForCalculation = 1.0;

	private double internalLargeChange = 100.0;

	private double intervalValueSinceReset;

	private bool manualChange;

	private RepeatButton repeatDown;

	private RepeatButton repeatUp;

	private TextBox valueTextBox;

	private ScrollViewer scrollViewer;

	public static readonly RoutedEvent ValueIncrementedEvent;

	public static readonly RoutedEvent ValueDecrementedEvent;

	public static readonly RoutedEvent DelayChangedEvent;

	public static readonly RoutedEvent MaximumReachedEvent;

	public static readonly RoutedEvent MinimumReachedEvent;

	public static readonly RoutedEvent ValueChangedEvent;

	public static readonly DependencyProperty DelayProperty;

	public static readonly DependencyProperty TextAlignmentProperty;

	public static readonly DependencyProperty SpeedupProperty;

	public static readonly DependencyProperty IsReadOnlyProperty;

	public static readonly DependencyProperty StringFormatProperty;

	public static readonly DependencyProperty InterceptArrowKeysProperty;

	public static readonly DependencyProperty InterceptMouseWheelProperty;

	public static readonly DependencyProperty InterceptManualEnterProperty;

	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty MinimumProperty;

	public static readonly DependencyProperty MaximumProperty;

	public static readonly DependencyProperty IntervalProperty;

	public static readonly DependencyProperty TrackMouseWheelWhenMouseOverProperty;

	public static readonly DependencyProperty ButtonsAlignmentProperty;

	public static readonly DependencyProperty HideUpDownButtonsProperty;

	public static readonly DependencyProperty UpDownButtonsWidthProperty;

	public static readonly DependencyProperty UpDownButtonsFocusableProperty;

	public static readonly DependencyProperty SwitchUpDownButtonsProperty;

	public static readonly DependencyProperty ChangeValueOnTextChangedProperty;

	public static readonly DependencyProperty CultureProperty;

	public static readonly DependencyProperty NumericInputModeProperty;

	public static readonly DependencyProperty DecimalPointCorrectionProperty;

	public static readonly DependencyProperty SnapToMultipleOfIntervalProperty;

	public static readonly DependencyProperty ParsingNumberStyleProperty;

	[Bindable(true)]
	[DefaultValue(500)]
	[Category("Behavior")]
	public int Delay
	{
		get
		{
			return (int)GetValue(DelayProperty);
		}
		set
		{
			SetValue(DelayProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Common")]
	[DefaultValue(TextAlignment.Right)]
	public TextAlignment TextAlignment
	{
		get
		{
			return (TextAlignment)GetValue(TextAlignmentProperty);
		}
		set
		{
			SetValue(TextAlignmentProperty, value);
		}
	}

	[Category("Common")]
	[DefaultValue(true)]
	public bool Speedup
	{
		get
		{
			return (bool)GetValue(SpeedupProperty);
		}
		set
		{
			SetValue(SpeedupProperty, BooleanBoxes.Box(value));
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(false)]
	public bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, value);
		}
	}

	[Category("Common")]
	public string StringFormat
	{
		get
		{
			return (string)GetValue(StringFormatProperty);
		}
		set
		{
			SetValue(StringFormatProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue(true)]
	public bool InterceptArrowKeys
	{
		get
		{
			return (bool)GetValue(InterceptArrowKeysProperty);
		}
		set
		{
			SetValue(InterceptArrowKeysProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Behavior")]
	[DefaultValue(true)]
	public bool InterceptMouseWheel
	{
		get
		{
			return (bool)GetValue(InterceptMouseWheelProperty);
		}
		set
		{
			SetValue(InterceptMouseWheelProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Behavior")]
	[DefaultValue(true)]
	public bool InterceptManualEnter
	{
		get
		{
			return (bool)GetValue(InterceptManualEnterProperty);
		}
		set
		{
			SetValue(InterceptManualEnterProperty, BooleanBoxes.Box(value));
		}
	}

	[Bindable(true)]
	[Category("Common")]
	[DefaultValue(null)]
	public double? Value
	{
		get
		{
			return (double?)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Common")]
	[DefaultValue(double.MinValue)]
	public double Minimum
	{
		get
		{
			return (double)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Common")]
	[DefaultValue(double.MaxValue)]
	public double Maximum
	{
		get
		{
			return (double)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue(1.0)]
	public double Interval
	{
		get
		{
			return (double)GetValue(IntervalProperty);
		}
		set
		{
			SetValue(IntervalProperty, value);
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool TrackMouseWheelWhenMouseOver
	{
		get
		{
			return (bool)GetValue(TrackMouseWheelWhenMouseOverProperty);
		}
		set
		{
			SetValue(TrackMouseWheelWhenMouseOverProperty, BooleanBoxes.Box(value));
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(ButtonsAlignment.Right)]
	public ButtonsAlignment ButtonsAlignment
	{
		get
		{
			return (ButtonsAlignment)GetValue(ButtonsAlignmentProperty);
		}
		set
		{
			SetValue(ButtonsAlignmentProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(false)]
	public bool HideUpDownButtons
	{
		get
		{
			return (bool)GetValue(HideUpDownButtonsProperty);
		}
		set
		{
			SetValue(HideUpDownButtonsProperty, BooleanBoxes.Box(value));
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(20.0)]
	public double UpDownButtonsWidth
	{
		get
		{
			return (double)GetValue(UpDownButtonsWidthProperty);
		}
		set
		{
			SetValue(UpDownButtonsWidthProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue(true)]
	public bool UpDownButtonsFocusable
	{
		get
		{
			return (bool)GetValue(UpDownButtonsFocusableProperty);
		}
		set
		{
			SetValue(UpDownButtonsFocusableProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Appearance")]
	[DefaultValue(false)]
	public bool SwitchUpDownButtons
	{
		get
		{
			return (bool)GetValue(SwitchUpDownButtonsProperty);
		}
		set
		{
			SetValue(SwitchUpDownButtonsProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Behavior")]
	public bool ChangeValueOnTextChanged
	{
		get
		{
			return (bool)GetValue(ChangeValueOnTextChangedProperty);
		}
		set
		{
			SetValue(ChangeValueOnTextChangedProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public CultureInfo Culture
	{
		get
		{
			return (CultureInfo)GetValue(CultureProperty);
		}
		set
		{
			SetValue(CultureProperty, value);
		}
	}

	[Category("Common")]
	[DefaultValue(NumericInput.All)]
	public NumericInput NumericInputMode
	{
		get
		{
			return (NumericInput)GetValue(NumericInputModeProperty);
		}
		set
		{
			SetValue(NumericInputModeProperty, value);
		}
	}

	public DecimalPointCorrectionMode DecimalPointCorrection
	{
		get
		{
			return (DecimalPointCorrectionMode)GetValue(DecimalPointCorrectionProperty);
		}
		set
		{
			SetValue(DecimalPointCorrectionProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Common")]
	[DefaultValue(false)]
	public bool SnapToMultipleOfInterval
	{
		get
		{
			return (bool)GetValue(SnapToMultipleOfIntervalProperty);
		}
		set
		{
			SetValue(SnapToMultipleOfIntervalProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Common")]
	[DefaultValue(NumberStyles.Any)]
	public NumberStyles ParsingNumberStyle
	{
		get
		{
			return (NumberStyles)GetValue(ParsingNumberStyleProperty);
		}
		set
		{
			SetValue(ParsingNumberStyleProperty, value);
		}
	}

	private CultureInfo SpecificCultureInfo => Culture ?? Language.GetSpecificCulture();

	public event NumericUpDownChangedRoutedEventHandler ValueIncremented
	{
		add
		{
			AddHandler(ValueIncrementedEvent, value);
		}
		remove
		{
			RemoveHandler(ValueIncrementedEvent, value);
		}
	}

	public event NumericUpDownChangedRoutedEventHandler ValueDecremented
	{
		add
		{
			AddHandler(ValueDecrementedEvent, value);
		}
		remove
		{
			RemoveHandler(ValueDecrementedEvent, value);
		}
	}

	public event RoutedEventHandler DelayChanged
	{
		add
		{
			AddHandler(DelayChangedEvent, value);
		}
		remove
		{
			RemoveHandler(DelayChangedEvent, value);
		}
	}

	public event RoutedEventHandler MaximumReached
	{
		add
		{
			AddHandler(MaximumReachedEvent, value);
		}
		remove
		{
			RemoveHandler(MaximumReachedEvent, value);
		}
	}

	public event RoutedEventHandler MinimumReached
	{
		add
		{
			AddHandler(MinimumReachedEvent, value);
		}
		remove
		{
			RemoveHandler(MinimumReachedEvent, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<double?> ValueChanged
	{
		add
		{
			AddHandler(ValueChangedEvent, value);
		}
		remove
		{
			RemoveHandler(ValueChangedEvent, value);
		}
	}

	private static void OnDelayPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.OldValue is int oldDelay && e.NewValue is int newDelay && d is NumericUpDown numericUpDown)
		{
			numericUpDown.RaiseChangeDelay();
			numericUpDown.OnDelayChanged(oldDelay, newDelay);
		}
	}

	private static void OnSpeedupPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue)
		{
			(d as NumericUpDown)?.OnSpeedupChanged((bool)e.OldValue, (bool)e.NewValue);
		}
	}

	private static void OnIsReadOnlyPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is bool isReadOnly && dependencyObject is NumericUpDown numericUpDown)
		{
			numericUpDown.ToggleReadOnlyMode(isReadOnly);
		}
	}

	private static void OnStringFormatPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && d is NumericUpDown numericUpDown)
		{
			if (numericUpDown.valueTextBox != null && numericUpDown.Value.HasValue)
			{
				numericUpDown.InternalSetText(numericUpDown.Value);
			}
			if (e.NewValue is string text && !string.IsNullOrEmpty(text) && RegexStringFormatHexadecimal.IsMatch(text))
			{
				numericUpDown.SetCurrentValue(ParsingNumberStyleProperty, NumberStyles.HexNumber);
				numericUpDown.SetCurrentValue(NumericInputModeProperty, numericUpDown.NumericInputMode | NumericInput.Decimal);
			}
		}
	}

	private static object CoerceStringFormat(DependencyObject d, object baseValue)
	{
		return baseValue ?? string.Empty;
	}

	private static void OnInterceptManualEnterPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && dependencyObject is NumericUpDown numericUpDown)
		{
			numericUpDown.ToggleReadOnlyMode(numericUpDown.IsReadOnly);
		}
	}

	private static void OnValuePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue)
		{
			(dependencyObject as NumericUpDown)?.OnValueChanged((double?)e.OldValue, (double?)e.NewValue);
		}
	}

	private static object CoerceValue(DependencyObject d, object value)
	{
		if (value == null)
		{
			return null;
		}
		NumericUpDown numericUpDown = (NumericUpDown)d;
		double num = ((double?)value).Value;
		if (!numericUpDown.NumericInputMode.HasFlag(NumericInput.Decimal))
		{
			num = Math.Truncate(num);
		}
		if (num < numericUpDown.Minimum)
		{
			return numericUpDown.Minimum;
		}
		if (num > numericUpDown.Maximum)
		{
			return numericUpDown.Maximum;
		}
		return num;
	}

	private static void OnMinimumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericUpDown numericUpDown = (NumericUpDown)d;
		numericUpDown.CoerceValue(MaximumProperty);
		numericUpDown.CoerceValue(ValueProperty);
		numericUpDown.OnMinimumChanged((double)e.OldValue, (double)e.NewValue);
		numericUpDown.EnableDisableUpDown();
	}

	private static void OnMaximumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericUpDown numericUpDown = (NumericUpDown)d;
		numericUpDown.CoerceValue(ValueProperty);
		numericUpDown.OnMaximumChanged((double)e.OldValue, (double)e.NewValue);
		numericUpDown.EnableDisableUpDown();
	}

	private static object CoerceMaximum(DependencyObject d, object value)
	{
		double minimum = ((NumericUpDown)d).Minimum;
		double num = (double)value;
		return (num < minimum) ? minimum : num;
	}

	private static void OnIntervalPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as NumericUpDown)?.ResetInternal();
	}

	private static void OnCulturePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && d is NumericUpDown numericUpDown)
		{
			numericUpDown.regexNumber = null;
			numericUpDown.OnValueChanged(numericUpDown.Value, numericUpDown.Value);
		}
	}

	private static void OnNumericInputModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is NumericInput numericInput && d is NumericUpDown { Value: not null } numericUpDown && !numericInput.HasFlag(NumericInput.Decimal))
		{
			numericUpDown.Value = Math.Truncate(numericUpDown.Value.GetValueOrDefault());
		}
	}

	private static void OnSnapToMultipleOfIntervalPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is bool flag && d is NumericUpDown numericUpDown && flag && Math.Abs(numericUpDown.Interval) > 0.0)
		{
			double valueOrDefault = numericUpDown.Value.GetValueOrDefault();
			numericUpDown.Value = Math.Round(valueOrDefault / numericUpDown.Interval) * numericUpDown.Interval;
		}
	}

	static NumericUpDown()
	{
		RegexStringFormatHexadecimal = new Regex("^(?<complexHEX>.*{\\d\\s*:[Xx]\\d*}.*)?(?<simpleHEX>[Xx]\\d*)?$", RegexOptions.Compiled);
		RegexHexadecimal = new Regex("^([a-fA-F0-9]{1,2}\\s?)+$", RegexOptions.Compiled);
		RegexStringFormat = new Regex("\\{0\\s*(:(?<format>.*))?\\}", RegexOptions.Compiled);
		ValueIncrementedEvent = EventManager.RegisterRoutedEvent("ValueIncremented", RoutingStrategy.Bubble, typeof(NumericUpDownChangedRoutedEventHandler), typeof(NumericUpDown));
		ValueDecrementedEvent = EventManager.RegisterRoutedEvent("ValueDecremented", RoutingStrategy.Bubble, typeof(NumericUpDownChangedRoutedEventHandler), typeof(NumericUpDown));
		DelayChangedEvent = EventManager.RegisterRoutedEvent("DelayChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericUpDown));
		MaximumReachedEvent = EventManager.RegisterRoutedEvent("MaximumReached", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericUpDown));
		MinimumReachedEvent = EventManager.RegisterRoutedEvent("MinimumReached", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericUpDown));
		ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double?>), typeof(NumericUpDown));
		DelayProperty = DependencyProperty.Register("Delay", typeof(int), typeof(NumericUpDown), new FrameworkPropertyMetadata(500, OnDelayPropertyChanged), (object value) => Convert.ToInt32(value) >= 0);
		TextAlignmentProperty = TextBox.TextAlignmentProperty.AddOwner(typeof(NumericUpDown));
		SpeedupProperty = DependencyProperty.Register("Speedup", typeof(bool), typeof(NumericUpDown), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, OnSpeedupPropertyChanged));
		IsReadOnlyProperty = TextBoxBase.IsReadOnlyProperty.AddOwner(typeof(NumericUpDown), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits, OnIsReadOnlyPropertyChanged));
		StringFormatProperty = DependencyProperty.Register("StringFormat", typeof(string), typeof(NumericUpDown), new FrameworkPropertyMetadata(string.Empty, OnStringFormatPropertyChanged, CoerceStringFormat));
		InterceptArrowKeysProperty = DependencyProperty.Register("InterceptArrowKeys", typeof(bool), typeof(NumericUpDown), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));
		InterceptMouseWheelProperty = DependencyProperty.Register("InterceptMouseWheel", typeof(bool), typeof(NumericUpDown), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));
		InterceptManualEnterProperty = DependencyProperty.Register("InterceptManualEnter", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.TrueBox, OnInterceptManualEnterPropertyChanged));
		ValueProperty = DependencyProperty.Register("Value", typeof(double?), typeof(NumericUpDown), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValuePropertyChanged, CoerceValue));
		MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(double.MinValue, OnMinimumPropertyChanged));
		MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(double.MaxValue, OnMaximumPropertyChanged, CoerceMaximum));
		IntervalProperty = DependencyProperty.Register("Interval", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(1.0, OnIntervalPropertyChanged));
		TrackMouseWheelWhenMouseOverProperty = DependencyProperty.Register("TrackMouseWheelWhenMouseOver", typeof(bool), typeof(NumericUpDown), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
		ButtonsAlignmentProperty = DependencyProperty.Register("ButtonsAlignment", typeof(ButtonsAlignment), typeof(NumericUpDown), new FrameworkPropertyMetadata(ButtonsAlignment.Right, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
		HideUpDownButtonsProperty = DependencyProperty.Register("HideUpDownButtons", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.FalseBox));
		UpDownButtonsWidthProperty = DependencyProperty.Register("UpDownButtonsWidth", typeof(double), typeof(NumericUpDown), new PropertyMetadata(20.0));
		UpDownButtonsFocusableProperty = DependencyProperty.Register("UpDownButtonsFocusable", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.TrueBox));
		SwitchUpDownButtonsProperty = DependencyProperty.Register("SwitchUpDownButtons", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.FalseBox));
		ChangeValueOnTextChangedProperty = DependencyProperty.Register("ChangeValueOnTextChanged", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.TrueBox));
		CultureProperty = DependencyProperty.Register("Culture", typeof(CultureInfo), typeof(NumericUpDown), new PropertyMetadata(null, OnCulturePropertyChanged));
		NumericInputModeProperty = DependencyProperty.Register("NumericInputMode", typeof(NumericInput), typeof(NumericUpDown), new FrameworkPropertyMetadata(NumericInput.All, OnNumericInputModePropertyChanged));
		DecimalPointCorrectionProperty = DependencyProperty.Register("DecimalPointCorrection", typeof(DecimalPointCorrectionMode), typeof(NumericUpDown), new PropertyMetadata(DecimalPointCorrectionMode.Inherits));
		SnapToMultipleOfIntervalProperty = DependencyProperty.Register("SnapToMultipleOfInterval", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(BooleanBoxes.FalseBox, OnSnapToMultipleOfIntervalPropertyChanged));
		ParsingNumberStyleProperty = DependencyProperty.Register("ParsingNumberStyle", typeof(NumberStyles), typeof(NumericUpDown), new PropertyMetadata(NumberStyles.Any));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(typeof(NumericUpDown)));
		Control.VerticalContentAlignmentProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(VerticalAlignment.Center));
		Control.HorizontalContentAlignmentProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(HorizontalAlignment.Right));
		EventManager.RegisterClassHandler(typeof(NumericUpDown), UIElement.GotFocusEvent, new RoutedEventHandler(OnGotFocus));
	}

	private static void OnGotFocus(object sender, RoutedEventArgs e)
	{
		if (e.Handled)
		{
			return;
		}
		NumericUpDown numericUpDown = (NumericUpDown)sender;
		if ((numericUpDown.InterceptManualEnter || numericUpDown.IsReadOnly) && numericUpDown.Focusable && e.OriginalSource == numericUpDown)
		{
			TraversalRequest request = new TraversalRequest(((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next);
			if (Keyboard.FocusedElement is UIElement uIElement)
			{
				uIElement.MoveFocus(request);
			}
			else
			{
				numericUpDown.Focus();
			}
			e.Handled = true;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		repeatUp = GetTemplateChild("PART_NumericUp") as RepeatButton;
		repeatDown = GetTemplateChild("PART_NumericDown") as RepeatButton;
		valueTextBox = GetTemplateChild("PART_TextBox") as TextBox;
		if (repeatUp == null || repeatDown == null || valueTextBox == null)
		{
			throw new InvalidOperationException("You have missed to specify PART_NumericUp, PART_NumericDown or PART_TextBox in your template!");
		}
		ToggleReadOnlyMode(IsReadOnly);
		repeatUp.Click += (object o, RoutedEventArgs e) =>
		{
			ChangeValueWithSpeedUp(toPositive: true);
			if (!UpDownButtonsFocusable)
			{
				manualChange = false;
				InternalSetText(Value);
			}
		};
		repeatDown.Click += (object o, RoutedEventArgs e) =>
		{
			ChangeValueWithSpeedUp(toPositive: false);
			if (!UpDownButtonsFocusable)
			{
				manualChange = false;
				InternalSetText(Value);
			}
		};
		repeatUp.PreviewMouseUp += (object o, MouseButtonEventArgs e) =>
		{
			ResetInternal();
		};
		repeatDown.PreviewMouseUp += (object o, MouseButtonEventArgs e) =>
		{
			ResetInternal();
		};
		OnValueChanged(Value, Value);
		scrollViewer = null;
	}

	private void ToggleReadOnlyMode(bool isReadOnly)
	{
		if (repeatUp != null && repeatDown != null && valueTextBox != null)
		{
			if (isReadOnly)
			{
				valueTextBox.LostFocus -= OnTextBoxLostFocus;
				valueTextBox.PreviewTextInput -= OnPreviewTextInput;
				valueTextBox.PreviewKeyDown -= OnTextBoxKeyDown;
				valueTextBox.TextChanged -= OnTextChanged;
				DataObject.RemovePastingHandler(valueTextBox, OnValueTextBoxPaste);
			}
			else
			{
				valueTextBox.LostFocus += OnTextBoxLostFocus;
				valueTextBox.PreviewTextInput += OnPreviewTextInput;
				valueTextBox.PreviewKeyDown += OnTextBoxKeyDown;
				valueTextBox.TextChanged += OnTextChanged;
				DataObject.AddPastingHandler(valueTextBox, OnValueTextBoxPaste);
			}
		}
	}

	public void SelectAll()
	{
		valueTextBox?.SelectAll();
	}

	private void RaiseChangeDelay()
	{
		RaiseEvent(new RoutedEventArgs(DelayChangedEvent));
	}

	protected virtual void OnDelayChanged(int oldDelay, int newDelay)
	{
	}

	protected virtual void OnSpeedupChanged(bool oldSpeedup, bool newSpeedup)
	{
	}

	protected virtual void OnMaximumChanged(double oldMaximum, double newMaximum)
	{
	}

	protected virtual void OnMinimumChanged(double oldMinimum, double newMinimum)
	{
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		if (!InterceptArrowKeys)
		{
			return;
		}
		if (e.Key == Key.Return)
		{
			if (!ChangeValueOnTextChanged)
			{
				ChangeValueFromTextInput(e.OriginalSource as TextBox);
			}
		}
		else if (e.Key == Key.Up)
		{
			ChangeValueWithSpeedUp(toPositive: true);
			e.Handled = true;
		}
		else if (e.Key == Key.Down)
		{
			ChangeValueWithSpeedUp(toPositive: false);
			e.Handled = true;
		}
		if (e.Handled)
		{
			manualChange = false;
			InternalSetText(Value);
		}
	}

	protected override void OnPreviewKeyUp(KeyEventArgs e)
	{
		base.OnPreviewKeyUp(e);
		if (e.Key == Key.Down || e.Key == Key.Up)
		{
			ResetInternal();
		}
	}

	protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
	{
		base.OnPreviewMouseWheel(e);
		if (InterceptMouseWheel && (IsFocused || valueTextBox.IsFocused || TrackMouseWheelWhenMouseOver))
		{
			bool addInterval = e.Delta > 0;
			manualChange = false;
			ChangeValueInternal(addInterval);
		}
		ScrollViewer scrollViewer = TryFindScrollViewer();
		if (scrollViewer != null && handlesMouseWheelScrolling.Value != null)
		{
			if (TrackMouseWheelWhenMouseOver)
			{
				handlesMouseWheelScrolling.Value.SetValue(scrollViewer, true, null);
			}
			else if (InterceptMouseWheel)
			{
				handlesMouseWheelScrolling.Value.SetValue(scrollViewer, valueTextBox.IsFocused, null);
			}
			else
			{
				handlesMouseWheelScrolling.Value.SetValue(scrollViewer, true, null);
			}
		}
	}

	protected void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		string text = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength).Insert(textBox.CaretIndex, e.Text);
		e.Handled = !ValidateText(text, out var _);
		manualChange = true;
	}

	protected virtual void OnValueChanged(double? oldValue, double? newValue)
	{
		if (!manualChange)
		{
			if (!newValue.HasValue)
			{
				if (valueTextBox != null)
				{
					valueTextBox.Text = null;
				}
				if (oldValue != newValue)
				{
					RaiseEvent(new RoutedPropertyChangedEventArgs<double?>(oldValue, newValue, ValueChangedEvent));
				}
				return;
			}
			if (repeatUp != null && !repeatUp.IsEnabled)
			{
				repeatUp.IsEnabled = true;
			}
			if (repeatDown != null && !repeatDown.IsEnabled)
			{
				repeatDown.IsEnabled = true;
			}
			if (newValue <= Minimum)
			{
				if (repeatDown != null)
				{
					repeatDown.IsEnabled = false;
				}
				ResetInternal();
				if (IsLoaded)
				{
					RaiseEvent(new RoutedEventArgs(MinimumReachedEvent));
				}
			}
			if (newValue >= Maximum)
			{
				if (repeatUp != null)
				{
					repeatUp.IsEnabled = false;
				}
				ResetInternal();
				if (IsLoaded)
				{
					RaiseEvent(new RoutedEventArgs(MaximumReachedEvent));
				}
			}
			if (valueTextBox != null)
			{
				InternalSetText(newValue);
			}
		}
		if (oldValue != newValue)
		{
			RaiseEvent(new RoutedPropertyChangedEventArgs<double?>(oldValue, newValue, ValueChangedEvent));
		}
	}

	private void InternalSetText(double? newValue)
	{
		if (!newValue.HasValue)
		{
			valueTextBox.Text = null;
			return;
		}
		valueTextBox.Text = FormattedValueString(newValue.Value, StringFormat, SpecificCultureInfo);
		if ((bool)GetValue(TextBoxHelper.IsMonitoringProperty))
		{
			SetValue(TextBoxHelper.TextLengthProperty, valueTextBox.Text.Length);
		}
	}

	private static string FormattedValueString(double newValue, string format, CultureInfo culture)
	{
		format = format.Replace("{}", string.Empty);
		if (!string.IsNullOrWhiteSpace(format))
		{
			if (TryFormatHexadecimal(newValue, format, culture, out var output))
			{
				return output;
			}
			Match match = RegexStringFormat.Match(format);
			if (match.Success)
			{
				return string.Format(culture, format, newValue);
			}
			return newValue.ToString(format, culture);
		}
		return newValue.ToString(culture);
	}

	private static double FormattedValue(double newValue, string format, CultureInfo culture)
	{
		format = format.Replace("{}", string.Empty);
		if (!string.IsNullOrWhiteSpace(format) && !TryFormatHexadecimal(newValue, format, culture, out var _))
		{
			Match match = RegexStringFormat.Match(format);
			if (match.Success)
			{
				return ConvertStringFormatValue(newValue, match.Groups["format"].Value);
			}
			return ConvertStringFormatValue(newValue, format);
		}
		return newValue;
	}

	private static double ConvertStringFormatValue(double value, string format)
	{
		if (format.ToUpperInvariant().Contains("P") || format.Contains("%"))
		{
			value /= 100.0;
		}
		else if (format.Contains("‰"))
		{
			value /= 1000.0;
		}
		return value;
	}

	private static bool TryFormatHexadecimal(double newValue, string format, CultureInfo culture, out string output)
	{
		Match match = RegexStringFormatHexadecimal.Match(format);
		if (match.Success)
		{
			if (match.Groups["simpleHEX"].Success)
			{
				output = ((int)newValue).ToString(match.Groups["simpleHEX"].Value, culture);
				return true;
			}
			if (match.Groups["complexHEX"].Success)
			{
				output = string.Format(culture, match.Groups["complexHEX"].Value, (int)newValue);
				return true;
			}
		}
		output = null;
		return false;
	}

	private ScrollViewer TryFindScrollViewer()
	{
		if (scrollViewer != null)
		{
			return scrollViewer;
		}
		valueTextBox.ApplyTemplate();
		scrollViewer = valueTextBox.Template.FindName("PART_ContentHost", valueTextBox) as ScrollViewer;
		if (scrollViewer != null)
		{
			handlesMouseWheelScrolling = new Lazy<PropertyInfo>(() => scrollViewer.GetType().GetProperties(BindingFlags.Instance | BindingFlags.NonPublic).SingleOrDefault((PropertyInfo i) => i.Name == "HandlesMouseWheelScrolling"));
		}
		return scrollViewer;
	}

	private void ChangeValueWithSpeedUp(bool toPositive)
	{
		if (IsReadOnly)
		{
			return;
		}
		double num = (toPositive ? 1 : (-1));
		if (Speedup)
		{
			double num2 = Interval * internalLargeChange;
			if ((intervalValueSinceReset += Interval * internalIntervalMultiplierForCalculation) > num2)
			{
				internalLargeChange *= 10.0;
				internalIntervalMultiplierForCalculation *= 10.0;
			}
			ChangeValueInternal(num * internalIntervalMultiplierForCalculation);
		}
		else
		{
			ChangeValueInternal(num * Interval);
		}
	}

	private void ChangeValueInternal(bool addInterval)
	{
		ChangeValueInternal(addInterval ? Interval : (0.0 - Interval));
	}

	private void ChangeValueInternal(double interval)
	{
		if (!IsReadOnly)
		{
			NumericUpDownChangedRoutedEventArgs e = ((interval > 0.0) ? new NumericUpDownChangedRoutedEventArgs(ValueIncrementedEvent, interval) : new NumericUpDownChangedRoutedEventArgs(ValueDecrementedEvent, interval));
			RaiseEvent(e);
			if (!e.Handled)
			{
				ChangeValueBy(e.Interval);
				valueTextBox.CaretIndex = valueTextBox.Text.Length;
			}
		}
	}

	private void ChangeValueBy(double difference)
	{
		double valueTo = Value.GetValueOrDefault() + difference;
		SetValueTo(valueTo);
	}

	private void SetValueTo(double newValue)
	{
		double num = newValue;
		if (SnapToMultipleOfInterval && Math.Abs(Interval) > 0.0)
		{
			num = Math.Round(newValue / Interval) * Interval;
		}
		if (num > Maximum)
		{
			num = Maximum;
		}
		else if (num < Minimum)
		{
			num = Minimum;
		}
		SetCurrentValue(ValueProperty, CoerceValue(this, num));
	}

	private void EnableDisableDown()
	{
		if (repeatDown != null)
		{
			repeatDown.IsEnabled = !Value.HasValue || Value > Minimum;
		}
	}

	private void EnableDisableUp()
	{
		if (repeatUp != null)
		{
			repeatUp.IsEnabled = !Value.HasValue || Value < Maximum;
		}
	}

	private void EnableDisableUpDown()
	{
		EnableDisableUp();
		EnableDisableDown();
	}

	private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
	{
		manualChange = manualChange || e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Decimal || e.Key == Key.OemComma || e.Key == Key.OemPeriod;
		if (e.Key == Key.Decimal && DecimalPointCorrection != DecimalPointCorrectionMode.Inherits)
		{
			e.Handled = true;
			TextBoxBase textBox = (TextBoxBase)sender;
			DecimalPointCorrectionMode decimalPointCorrection = DecimalPointCorrection;
			CultureInfo specificCultureInfo = SpecificCultureInfo;
			SimulateDecimalPointKeyPress(textBox, decimalPointCorrection, specificCultureInfo);
		}
	}

	private static async void SimulateDecimalPointKeyPress(TextBoxBase textBox, DecimalPointCorrectionMode mode, CultureInfo culture)
	{
		string text = mode switch
		{
			DecimalPointCorrectionMode.Number => culture.NumberFormat.NumberDecimalSeparator, 
			DecimalPointCorrectionMode.Currency => culture.NumberFormat.CurrencyDecimalSeparator, 
			DecimalPointCorrectionMode.Percent => culture.NumberFormat.PercentDecimalSeparator, 
			_ => null, 
		};
		if (!string.IsNullOrEmpty(text))
		{
			TextComposition composition = new TextComposition(InputManager.Current, textBox, text);
			TextCompositionManager.StartComposition(composition);
		}
		await Task.FromResult(result: true);
	}

	private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
	{
		ChangeValueFromTextInput(sender as TextBox);
	}

	private void ChangeValueFromTextInput(TextBox textBox)
	{
		if (textBox == null || !InterceptManualEnter)
		{
			return;
		}
		if (manualChange)
		{
			manualChange = false;
			if (ValidateText(textBox.Text, out var convertedValue))
			{
				convertedValue = FormattedValue(convertedValue, StringFormat, SpecificCultureInfo);
				SetValueTo(convertedValue);
			}
		}
		OnValueChanged(Value, Value);
	}

	private void OnTextChanged(object sender, TextChangedEventArgs e)
	{
		if (ChangeValueOnTextChanged)
		{
			double convertedValue;
			if (string.IsNullOrEmpty(((TextBox)sender).Text))
			{
				Value = null;
			}
			else if ((manualChange || e.UndoAction == UndoAction.Undo || e.UndoAction == UndoAction.Redo) && ValidateText(((TextBox)sender).Text, out convertedValue))
			{
				convertedValue = FormattedValue(convertedValue, StringFormat, SpecificCultureInfo);
				SetValueTo(convertedValue);
			}
		}
	}

	private void OnValueTextBoxPaste(object sender, DataObjectPastingEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		string text = textBox.Text;
		if (!e.SourceDataObject.GetDataPresent(DataFormats.Text, autoConvert: true))
		{
			e.CancelCommand();
			return;
		}
		string text2 = e.SourceDataObject.GetData(DataFormats.Text) as string;
		string text3 = text.Substring(0, textBox.SelectionStart) + text2 + text.Substring(textBox.SelectionStart + textBox.SelectionLength);
		if (!ValidateText(text3, out var _))
		{
			e.CancelCommand();
		}
		else
		{
			manualChange = true;
		}
	}

	private void ResetInternal()
	{
		if (!IsReadOnly)
		{
			internalLargeChange = 100.0 * Interval;
			internalIntervalMultiplierForCalculation = Interval;
			intervalValueSinceReset = 0.0;
		}
	}

	private bool ValidateText(string text, out double convertedValue)
	{
		convertedValue = 0.0;
		if (text == SpecificCultureInfo.NumberFormat.PositiveSign || text == SpecificCultureInfo.NumberFormat.NegativeSign)
		{
			return true;
		}
		if (text.Count((char c) => c == SpecificCultureInfo.NumberFormat.PositiveSign[0]) > 2 || text.Count((char c) => c == SpecificCultureInfo.NumberFormat.NegativeSign[0]) > 2 || text.Count((char c) => c == SpecificCultureInfo.NumberFormat.NumberGroupSeparator[0]) > 1)
		{
			return false;
		}
		bool flag = NumericInputMode == NumericInput.Numbers || ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) || ParsingNumberStyle == NumberStyles.HexNumber || ParsingNumberStyle == NumberStyles.Integer || ParsingNumberStyle == NumberStyles.Number;
		bool isHex = NumericInputMode == NumericInput.Numbers || ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) || ParsingNumberStyle == NumberStyles.HexNumber;
		string text2 = TryGetNumberFromText(text, isHex);
		if (flag)
		{
			return ConvertNumber(text2, out convertedValue);
		}
		if (text2 == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator || text2 == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator || text2 == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator)
		{
			return true;
		}
		if (!double.TryParse(text2, ParsingNumberStyle, SpecificCultureInfo, out convertedValue))
		{
			return false;
		}
		return true;
	}

	private bool ConvertNumber(string text, out double convertedValue)
	{
		if (text.Any((char c) => c == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator[0] || c == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator[0] || c == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator[0]))
		{
			convertedValue = 0.0;
			return false;
		}
		if (!long.TryParse(text, ParsingNumberStyle, SpecificCultureInfo, out var result))
		{
			convertedValue = result;
			return false;
		}
		convertedValue = result;
		return true;
	}

	private string TryGetNumberFromText(string text, bool isHex)
	{
		if (isHex)
		{
			MatchCollection matchCollection = RegexHexadecimal.Matches(text);
			if (matchCollection.Count <= 0)
			{
				return text;
			}
			return matchCollection[0].Value;
		}
		if (regexNumber == null)
		{
			regexNumber = new Regex("[-+]?(?<![0-9][<DecimalSeparator><GroupSeparator>])[<DecimalSeparator><GroupSeparator>]?[0-9]+(?:[<DecimalSeparator><GroupSeparator>\\s][0-9]+)*[<DecimalSeparator><GroupSeparator>]?[0-9]?(?:[eE][-+]?[0-9]+)?(?!\\.[0-9])".Replace("<DecimalSeparator>", SpecificCultureInfo.NumberFormat.NumberDecimalSeparator).Replace("<GroupSeparator>", SpecificCultureInfo.NumberFormat.NumberGroupSeparator), RegexOptions.Compiled);
		}
		MatchCollection matchCollection2 = regexNumber.Matches(text);
		if (matchCollection2.Count <= 0)
		{
			return text;
		}
		return matchCollection2[0].Value;
	}
}
