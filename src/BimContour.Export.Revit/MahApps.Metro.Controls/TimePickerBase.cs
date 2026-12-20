using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Button", Type = typeof(Button))]
[TemplatePart(Name = "PART_HourHand", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_HourPicker", Type = typeof(Selector))]
[TemplatePart(Name = "PART_MinuteHand", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_SecondHand", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_SecondPicker", Type = typeof(Selector))]
[TemplatePart(Name = "PART_MinutePicker", Type = typeof(Selector))]
[TemplatePart(Name = "PART_AmPmSwitcher", Type = typeof(Selector))]
[TemplatePart(Name = "PART_TextBox", Type = typeof(DatePickerTextBox))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[DefaultEvent("SelectedDateTimeChanged")]
internal abstract class TimePickerBase : Control
{
	private const string ElementAmPmSwitcher = "PART_AmPmSwitcher";

	private const string ElementButton = "PART_Button";

	private const string ElementHourHand = "PART_HourHand";

	private const string ElementHourPicker = "PART_HourPicker";

	private const string ElementMinuteHand = "PART_MinuteHand";

	private const string ElementMinutePicker = "PART_MinutePicker";

	private const string ElementPopup = "PART_Popup";

	private const string ElementSecondHand = "PART_SecondHand";

	private const string ElementSecondPicker = "PART_SecondPicker";

	private const string ElementTextBox = "PART_TextBox";

	private Selector ampmSwitcher;

	private Button dropDownButton;

	private bool deactivateRangeBaseEvent;

	private bool deactivateTextChangedEvent;

	private bool textInputChanged;

	private UIElement hourHand;

	protected Selector hourInput;

	private UIElement minuteHand;

	private Selector minuteInput;

	private Popup popUp;

	private bool disablePopupReopen;

	private UIElement secondHand;

	private Selector secondInput;

	protected DatePickerTextBox textBox;

	protected DateTime? originalSelectedDateTime;

	public static readonly IEnumerable<int> IntervalOf5;

	public static readonly IEnumerable<int> IntervalOf10;

	public static readonly IEnumerable<int> IntervalOf15;

	public static readonly DependencyProperty SourceHoursProperty;

	public static readonly DependencyProperty SourceMinutesProperty;

	public static readonly DependencyProperty SourceSecondsProperty;

	public static readonly DependencyProperty IsDropDownOpenProperty;

	public static readonly DependencyProperty IsClockVisibleProperty;

	public static readonly DependencyProperty IsReadOnlyProperty;

	public static readonly DependencyProperty HandVisibilityProperty;

	public static readonly DependencyProperty CultureProperty;

	public static readonly DependencyProperty PickerVisibilityProperty;

	public static readonly RoutedEvent SelectedDateTimeChangedEvent;

	public static readonly DependencyProperty SelectedDateTimeProperty;

	public static readonly DependencyProperty SelectedTimeFormatProperty;

	public static readonly DependencyProperty HoursItemStringFormatProperty;

	public static readonly DependencyProperty MinutesItemStringFormatProperty;

	public static readonly DependencyProperty SecondsItemStringFormatProperty;

	private static readonly DependencyPropertyKey IsDatePickerVisiblePropertyKey;

	public static readonly DependencyProperty IsDatePickerVisibleProperty;

	[Category("Common")]
	public IEnumerable<int> SourceHours
	{
		get
		{
			return (IEnumerable<int>)GetValue(SourceHoursProperty);
		}
		set
		{
			SetValue(SourceHoursProperty, value);
		}
	}

	[Category("Common")]
	public IEnumerable<int> SourceMinutes
	{
		get
		{
			return (IEnumerable<int>)GetValue(SourceMinutesProperty);
		}
		set
		{
			SetValue(SourceMinutesProperty, value);
		}
	}

	[Category("Common")]
	public IEnumerable<int> SourceSeconds
	{
		get
		{
			return (IEnumerable<int>)GetValue(SourceSecondsProperty);
		}
		set
		{
			SetValue(SourceSecondsProperty, value);
		}
	}

	public bool IsDropDownOpen
	{
		get
		{
			return (bool)GetValue(IsDropDownOpenProperty);
		}
		set
		{
			SetValue(IsDropDownOpenProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Appearance")]
	public bool IsClockVisible
	{
		get
		{
			return (bool)GetValue(IsClockVisibleProperty);
		}
		set
		{
			SetValue(IsClockVisibleProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Appearance")]
	[DefaultValue(TimePartVisibility.All)]
	public TimePartVisibility HandVisibility
	{
		get
		{
			return (TimePartVisibility)GetValue(HandVisibilityProperty);
		}
		set
		{
			SetValue(HandVisibilityProperty, value);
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

	[Category("Appearance")]
	[DefaultValue(TimePartVisibility.All)]
	public TimePartVisibility PickerVisibility
	{
		get
		{
			return (TimePartVisibility)GetValue(PickerVisibilityProperty);
		}
		set
		{
			SetValue(PickerVisibilityProperty, value);
		}
	}

	public DateTime? SelectedDateTime
	{
		get
		{
			return (DateTime?)GetValue(SelectedDateTimeProperty);
		}
		set
		{
			SetValue(SelectedDateTimeProperty, value);
		}
	}

	[Category("Appearance")]
	[DefaultValue(TimePickerFormat.Long)]
	public TimePickerFormat SelectedTimeFormat
	{
		get
		{
			return (TimePickerFormat)GetValue(SelectedTimeFormatProperty);
		}
		set
		{
			SetValue(SelectedTimeFormatProperty, value);
		}
	}

	public string HoursItemStringFormat
	{
		get
		{
			return (string)GetValue(HoursItemStringFormatProperty);
		}
		set
		{
			SetValue(HoursItemStringFormatProperty, value);
		}
	}

	public string MinutesItemStringFormat
	{
		get
		{
			return (string)GetValue(MinutesItemStringFormatProperty);
		}
		set
		{
			SetValue(MinutesItemStringFormatProperty, value);
		}
	}

	public string SecondsItemStringFormat
	{
		get
		{
			return (string)GetValue(SecondsItemStringFormatProperty);
		}
		set
		{
			SetValue(SecondsItemStringFormatProperty, value);
		}
	}

	public bool IsDatePickerVisible
	{
		get
		{
			return (bool)GetValue(IsDatePickerVisibleProperty);
		}
		protected set
		{
			SetValue(IsDatePickerVisiblePropertyKey, BooleanBoxes.Box(value));
		}
	}

	public bool IsMilitaryTime
	{
		get
		{
			DateTimeFormatInfo dateTimeFormat = SpecificCultureInfo.DateTimeFormat;
			if (!string.IsNullOrEmpty(dateTimeFormat.AMDesignator))
			{
				if (!dateTimeFormat.ShortTimePattern.Contains("h"))
				{
					return dateTimeFormat.LongTimePattern.Contains("h");
				}
				return true;
			}
			return false;
		}
	}

	protected CultureInfo SpecificCultureInfo => Culture ?? Language.GetSpecificCulture();

	public event RoutedPropertyChangedEventHandler<DateTime?> SelectedDateTimeChanged
	{
		add
		{
			AddHandler(SelectedDateTimeChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectedDateTimeChangedEvent, value);
		}
	}

	private static object OnCoerceIsDropDownOpen(DependencyObject d, object baseValue)
	{
		if (d is TimePickerBase { IsEnabled: false })
		{
			return false;
		}
		return baseValue;
	}

	private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is TimePickerBase timePickerBase))
		{
			return;
		}
		bool flag = (bool)e.NewValue;
		if (timePickerBase.popUp != null && timePickerBase.popUp.IsOpen != flag)
		{
			timePickerBase.popUp.IsOpen = flag;
			if (flag)
			{
				timePickerBase.originalSelectedDateTime = timePickerBase.SelectedDateTime;
				timePickerBase.FocusElementAfterIsDropDownOpenChanged();
			}
		}
	}

	protected virtual void FocusElementAfterIsDropDownOpenChanged()
	{
	}

	static TimePickerBase()
	{
		IntervalOf5 = CreateValueList(5);
		IntervalOf10 = CreateValueList(10);
		IntervalOf15 = CreateValueList(15);
		SourceHoursProperty = DependencyProperty.Register("SourceHours", typeof(IEnumerable<int>), typeof(TimePickerBase), new FrameworkPropertyMetadata(Enumerable.Range(0, 24), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSourceHours));
		SourceMinutesProperty = DependencyProperty.Register("SourceMinutes", typeof(IEnumerable<int>), typeof(TimePickerBase), new FrameworkPropertyMetadata(Enumerable.Range(0, 60), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSource60));
		SourceSecondsProperty = DependencyProperty.Register("SourceSeconds", typeof(IEnumerable<int>), typeof(TimePickerBase), new FrameworkPropertyMetadata(Enumerable.Range(0, 60), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSource60));
		IsDropDownOpenProperty = DatePicker.IsDropDownOpenProperty.AddOwner(typeof(TimePickerBase), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsDropDownOpenChanged, OnCoerceIsDropDownOpen));
		IsClockVisibleProperty = DependencyProperty.Register("IsClockVisible", typeof(bool), typeof(TimePickerBase), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(TimePickerBase), new PropertyMetadata(BooleanBoxes.FalseBox));
		HandVisibilityProperty = DependencyProperty.Register("HandVisibility", typeof(TimePartVisibility), typeof(TimePickerBase), new PropertyMetadata(TimePartVisibility.All, OnHandVisibilityChanged));
		CultureProperty = DependencyProperty.Register("Culture", typeof(CultureInfo), typeof(TimePickerBase), new PropertyMetadata(null, OnCultureChanged));
		PickerVisibilityProperty = DependencyProperty.Register("PickerVisibility", typeof(TimePartVisibility), typeof(TimePickerBase), new PropertyMetadata(TimePartVisibility.All, OnPickerVisibilityChanged));
		SelectedDateTimeChangedEvent = EventManager.RegisterRoutedEvent("SelectedDateTimeChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<DateTime?>), typeof(TimePickerBase));
		SelectedDateTimeProperty = DependencyProperty.Register("SelectedDateTime", typeof(DateTime?), typeof(TimePickerBase), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedDateTimeChanged));
		SelectedTimeFormatProperty = DependencyProperty.Register("SelectedTimeFormat", typeof(TimePickerFormat), typeof(TimePickerBase), new PropertyMetadata(TimePickerFormat.Long, OnSelectedTimeFormatChanged));
		HoursItemStringFormatProperty = DependencyProperty.Register("HoursItemStringFormat", typeof(string), typeof(TimePickerBase), new FrameworkPropertyMetadata(null));
		MinutesItemStringFormatProperty = DependencyProperty.Register("MinutesItemStringFormat", typeof(string), typeof(TimePickerBase), new FrameworkPropertyMetadata(null));
		SecondsItemStringFormatProperty = DependencyProperty.Register("SecondsItemStringFormat", typeof(string), typeof(TimePickerBase), new FrameworkPropertyMetadata(null));
		IsDatePickerVisiblePropertyKey = DependencyProperty.RegisterReadOnly("IsDatePickerVisible", typeof(bool), typeof(TimePickerBase), new PropertyMetadata(BooleanBoxes.TrueBox));
		IsDatePickerVisibleProperty = IsDatePickerVisiblePropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(typeof(TimePickerBase)));
		EventManager.RegisterClassHandler(typeof(TimePickerBase), UIElement.GotFocusEvent, new RoutedEventHandler(OnGotFocus));
		Control.VerticalContentAlignmentProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(VerticalAlignment.Center));
		FrameworkElement.LanguageProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(OnLanguageChanged));
		UIElement.IsEnabledProperty.OverrideMetadata(typeof(TimePickerBase), new UIPropertyMetadata(OnIsEnabledChanged));
	}

	protected TimePickerBase()
	{
		Mouse.AddPreviewMouseDownOutsideCapturedElementHandler(this, OutsideCapturedElementHandler);
	}

	private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TimePickerBase timePickerBase)
		{
			timePickerBase.CoerceValue(IsDropDownOpenProperty);
		}
	}

	public override void OnApplyTemplate()
	{
		UnSubscribeEvents();
		base.OnApplyTemplate();
		popUp = GetTemplateChild("PART_Popup") as Popup;
		dropDownButton = GetTemplateChild("PART_Button") as Button;
		hourInput = GetTemplateChild("PART_HourPicker") as Selector;
		minuteInput = GetTemplateChild("PART_MinutePicker") as Selector;
		secondInput = GetTemplateChild("PART_SecondPicker") as Selector;
		hourHand = GetTemplateChild("PART_HourHand") as FrameworkElement;
		ampmSwitcher = GetTemplateChild("PART_AmPmSwitcher") as Selector;
		minuteHand = GetTemplateChild("PART_MinuteHand") as FrameworkElement;
		secondHand = GetTemplateChild("PART_SecondHand") as FrameworkElement;
		textBox = GetTemplateChild("PART_TextBox") as DatePickerTextBox;
		SetHandVisibility(HandVisibility);
		SetPickerVisibility(PickerVisibility);
		SetHourPartValues(SelectedDateTime.GetValueOrDefault().TimeOfDay);
		WriteValueToTextBox();
		SetDefaultTimeOfDayValues();
		SubscribeEvents();
		ApplyCulture();
	}

	protected virtual void ApplyCulture()
	{
		deactivateRangeBaseEvent = true;
		if (ampmSwitcher != null)
		{
			ampmSwitcher.Items.Clear();
			if (!string.IsNullOrEmpty(SpecificCultureInfo.DateTimeFormat.AMDesignator))
			{
				ampmSwitcher.Items.Add(SpecificCultureInfo.DateTimeFormat.AMDesignator);
			}
			if (!string.IsNullOrEmpty(SpecificCultureInfo.DateTimeFormat.PMDesignator))
			{
				ampmSwitcher.Items.Add(SpecificCultureInfo.DateTimeFormat.PMDesignator);
			}
		}
		SetAmPmVisibility();
		CoerceValue(SourceHoursProperty);
		if (SelectedDateTime.HasValue)
		{
			SetHourPartValues(SelectedDateTime.Value.TimeOfDay);
		}
		SetDefaultTimeOfDayValues();
		deactivateRangeBaseEvent = false;
		WriteValueToTextBox();
	}

	protected Binding GetBinding(DependencyProperty property, BindingMode bindingMode = BindingMode.Default)
	{
		return new Binding(property.Name)
		{
			Source = this,
			Mode = bindingMode
		};
	}

	protected virtual string GetValueForTextBox()
	{
		string str = ((SelectedTimeFormat == TimePickerFormat.Long) ? string.Intern(SpecificCultureInfo.DateTimeFormat.LongTimePattern) : string.Intern(SpecificCultureInfo.DateTimeFormat.ShortTimePattern));
		return SelectedDateTime?.ToString(string.Intern(str), SpecificCultureInfo);
	}

	protected virtual void ClockSelectedTimeChanged()
	{
		TimeSpan timeSpan = GetSelectedTimeFromGUI() ?? TimeSpan.Zero;
		DateTime dateTime = SelectedDateTime ?? DateTime.Today;
		SetCurrentValue(SelectedDateTimeProperty, dateTime.Date + timeSpan);
	}

	protected void RaiseSelectedDateTimeChangedEvent(DateTime? oldValue, DateTime? newValue)
	{
		RoutedPropertyChangedEventArgs<DateTime?> e = new RoutedPropertyChangedEventArgs<DateTime?>(oldValue, newValue)
		{
			RoutedEvent = SelectedDateTimeChangedEvent
		};
		RaiseEvent(e);
	}

	private static void OnSelectedTimeFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TimePickerBase timePickerBase)
		{
			timePickerBase.WriteValueToTextBox();
		}
	}

	protected void SetDefaultTimeOfDayValues()
	{
		SetDefaultTimeOfDayValue(hourInput);
		SetDefaultTimeOfDayValue(minuteInput);
		SetDefaultTimeOfDayValue(secondInput);
		SetDefaultTimeOfDayValue(ampmSwitcher);
	}

	private void SubscribeEvents()
	{
		if (popUp != null)
		{
			popUp.AddHandler(UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(PopUp_PreviewMouseLeftButtonDown));
			popUp.Opened += PopUp_Opened;
			popUp.Closed += PopUp_Closed;
			if (IsDropDownOpen)
			{
				popUp.IsOpen = true;
			}
		}
		SubscribeTimePickerEvents(hourInput, minuteInput, secondInput, ampmSwitcher);
		if (dropDownButton != null)
		{
			dropDownButton.Click += OnDropDownButtonClicked;
			dropDownButton.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(DropDownButton_MouseLeave), handledEventsToo: true);
		}
		if (textBox != null)
		{
			textBox.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(TextBox_KeyDown), handledEventsToo: true);
			textBox.TextChanged += TextBox_TextChanged;
			textBox.LostFocus += TextBox_LostFocus;
		}
	}

	private void UnSubscribeEvents()
	{
		if (popUp != null)
		{
			popUp.RemoveHandler(UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(PopUp_PreviewMouseLeftButtonDown));
			popUp.Opened -= PopUp_Opened;
			popUp.Closed -= PopUp_Closed;
		}
		UnsubscribeTimePickerEvents(hourInput, minuteInput, secondInput, ampmSwitcher);
		if (dropDownButton != null)
		{
			dropDownButton.Click -= OnDropDownButtonClicked;
			dropDownButton.RemoveHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(DropDownButton_MouseLeave));
		}
		if (textBox != null)
		{
			textBox.RemoveHandler(UIElement.KeyDownEvent, new KeyEventHandler(TextBox_KeyDown));
			textBox.TextChanged -= TextBox_TextChanged;
			textBox.LostFocus -= TextBox_LostFocus;
		}
	}

	private void OutsideCapturedElementHandler(object sender, MouseButtonEventArgs e)
	{
		if (IsDropDownOpen && dropDownButton?.InputHitTest(e.GetPosition(dropDownButton)) == null)
		{
			SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
		}
	}

	private void PopUp_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is Popup { StaysOpen: false } && dropDownButton?.InputHitTest(e.GetPosition(dropDownButton)) != null)
		{
			disablePopupReopen = true;
		}
	}

	private void PopUp_Opened(object sender, EventArgs e)
	{
		if (!IsDropDownOpen)
		{
			SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.TrueBox);
		}
		OnPopUpOpened();
	}

	protected virtual void OnPopUpOpened()
	{
	}

	private void PopUp_Closed(object sender, EventArgs e)
	{
		if (IsDropDownOpen)
		{
			SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
		}
		OnPopUpClosed();
	}

	protected virtual void OnPopUpClosed()
	{
	}

	protected virtual void WriteValueToTextBox()
	{
		if (textBox != null)
		{
			deactivateTextChangedEvent = true;
			textBox.Text = GetValueForTextBox();
			deactivateTextChangedEvent = false;
		}
	}

	private static IList<int> CreateValueList(int interval)
	{
		return Enumerable.Repeat(interval, 60 / interval).Select((int value, int index) => value * index).ToList();
	}

	private static object CoerceSource60(DependencyObject d, object basevalue)
	{
		if (basevalue is IEnumerable<int> source)
		{
			return source.Where((int i) => i >= 0 && i < 60);
		}
		return Enumerable.Empty<int>();
	}

	private static object CoerceSourceHours(DependencyObject d, object basevalue)
	{
		TimePickerBase timePickerBase = d as TimePickerBase;
		IEnumerable<int> enumerable = basevalue as IEnumerable<int>;
		if (timePickerBase != null && enumerable != null)
		{
			if (timePickerBase.IsMilitaryTime)
			{
				return enumerable.Where((int i) => i > 0 && i <= 12).OrderBy((int i) => i, new AmPmComparer());
			}
			return enumerable.Where((int i) => i >= 0 && i < 24);
		}
		return Enumerable.Empty<int>();
	}

	private void TimePickerPreviewKeyDown(object sender, RoutedEventArgs e)
	{
		if (!(e.OriginalSource is Selector))
		{
			return;
		}
		Selector selector = sender as Selector;
		KeyEventArgs e2 = (KeyEventArgs)e;
		if (e2.Key == Key.Escape || e2.Key == Key.Return || e2.Key == Key.Space)
		{
			SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
			if (e2.Key == Key.Escape)
			{
				SetCurrentValue(SelectedDateTimeProperty, originalSelectedDateTime);
			}
		}
	}

	private void TimePickerSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!deactivateRangeBaseEvent)
		{
			ClockSelectedTimeChanged();
		}
	}

	private static void OnCultureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimePickerBase timePickerBase = (TimePickerBase)d;
		CultureInfo cultureInfo = e.NewValue as CultureInfo;
		timePickerBase.Language = ((cultureInfo != null) ? XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag) : XmlLanguage.Empty);
		timePickerBase.ApplyCulture();
	}

	private static void OnLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimePickerBase timePickerBase = (TimePickerBase)d;
		timePickerBase.Language = (e.NewValue as XmlLanguage) ?? XmlLanguage.Empty;
		timePickerBase.ApplyCulture();
	}

	private static void OnGotFocus(object sender, RoutedEventArgs e)
	{
		TimePickerBase timePickerBase = (TimePickerBase)sender;
		if (e.Handled || !timePickerBase.Focusable)
		{
			return;
		}
		if (object.Equals(e.OriginalSource, timePickerBase))
		{
			TraversalRequest request = new TraversalRequest(((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next);
			if (Keyboard.FocusedElement is UIElement uIElement)
			{
				uIElement.MoveFocus(request);
			}
			else
			{
				timePickerBase.Focus();
			}
			e.Handled = true;
		}
		else if (timePickerBase.textBox != null && object.Equals(e.OriginalSource, timePickerBase.textBox))
		{
			timePickerBase.textBox.SelectAll();
			e.Handled = true;
		}
	}

	private static void OnHandVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TimePickerBase)d).SetHandVisibility((TimePartVisibility)e.NewValue);
	}

	private static void OnPickerVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TimePickerBase)d).SetPickerVisibility((TimePartVisibility)e.NewValue);
	}

	private static void OnSelectedDateTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimePickerBase timePickerBase = (TimePickerBase)d;
		if (!timePickerBase.deactivateRangeBaseEvent)
		{
			timePickerBase.OnSelectedDateTimeChanged(e.OldValue as DateTime?, e.NewValue as DateTime?);
			timePickerBase.WriteValueToTextBox();
			timePickerBase.RaiseSelectedDateTimeChangedEvent(e.OldValue as DateTime?, e.NewValue as DateTime?);
		}
	}

	protected virtual void OnSelectedDateTimeChanged(DateTime? oldValue, DateTime? newValue)
	{
		SetHourPartValues(newValue.GetValueOrDefault().TimeOfDay);
	}

	private static void SetVisibility(UIElement partHours, UIElement partMinutes, UIElement partSeconds, TimePartVisibility visibility)
	{
		if (partHours != null)
		{
			partHours.Visibility = ((!visibility.HasFlag(TimePartVisibility.Hour)) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (partMinutes != null)
		{
			partMinutes.Visibility = ((!visibility.HasFlag(TimePartVisibility.Minute)) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (partSeconds != null)
		{
			partSeconds.Visibility = ((!visibility.HasFlag(TimePartVisibility.Second)) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private static bool IsValueSelected(Selector selector)
	{
		if (selector != null)
		{
			return selector.SelectedItem != null;
		}
		return false;
	}

	private static void SetDefaultTimeOfDayValue(Selector selector)
	{
		if (selector != null && selector.SelectedValue == null)
		{
			selector.SelectedIndex = 0;
		}
	}

	protected TimeSpan? GetSelectedTimeFromGUI()
	{
		if (IsValueSelected(hourInput) && IsValueSelected(minuteInput) && IsValueSelected(secondInput))
		{
			int num = (int)hourInput.SelectedItem;
			int minutes = (int)minuteInput.SelectedItem;
			int seconds = (int)secondInput.SelectedItem;
			num += GetAmPmOffset(num);
			return new TimeSpan(num, minutes, seconds);
		}
		return null;
	}

	private int GetAmPmOffset(int currentHour)
	{
		if (IsMilitaryTime)
		{
			if (currentHour == 12)
			{
				if (object.Equals(ampmSwitcher.SelectedItem, SpecificCultureInfo.DateTimeFormat.AMDesignator))
				{
					return -12;
				}
			}
			else if (object.Equals(ampmSwitcher.SelectedItem, SpecificCultureInfo.DateTimeFormat.PMDesignator))
			{
				return 12;
			}
		}
		return 0;
	}

	private void OnDropDownButtonClicked(object sender, RoutedEventArgs e)
	{
		TogglePopUp();
	}

	private void DropDownButton_MouseLeave(object sender, MouseEventArgs e)
	{
		disablePopupReopen = false;
	}

	private void TogglePopUp()
	{
		if (IsDropDownOpen)
		{
			SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
			return;
		}
		if (disablePopupReopen)
		{
			disablePopupReopen = false;
			return;
		}
		SetSelectedDateTime();
		SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.TrueBox);
	}

	private void SetAmPmVisibility()
	{
		if (ampmSwitcher != null)
		{
			if (!PickerVisibility.HasFlag(TimePartVisibility.Hour))
			{
				ampmSwitcher.Visibility = Visibility.Collapsed;
			}
			else
			{
				ampmSwitcher.Visibility = ((!IsMilitaryTime) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	private void SetHandVisibility(TimePartVisibility visibility)
	{
		SetVisibility(hourHand, minuteHand, secondHand, visibility);
	}

	private void SetHourPartValues(TimeSpan timeOfDay)
	{
		if (deactivateRangeBaseEvent)
		{
			return;
		}
		deactivateRangeBaseEvent = true;
		if (hourInput != null)
		{
			if (IsMilitaryTime)
			{
				ampmSwitcher.SelectedValue = ((timeOfDay.Hours < 12) ? SpecificCultureInfo.DateTimeFormat.AMDesignator : SpecificCultureInfo.DateTimeFormat.PMDesignator);
				if (timeOfDay.Hours == 0 || timeOfDay.Hours == 12)
				{
					hourInput.SelectedValue = 12;
				}
				else
				{
					hourInput.SelectedValue = timeOfDay.Hours % 12;
				}
			}
			else
			{
				hourInput.SelectedValue = timeOfDay.Hours;
			}
		}
		if (minuteInput != null)
		{
			minuteInput.SelectedValue = timeOfDay.Minutes;
		}
		if (secondInput != null)
		{
			secondInput.SelectedValue = timeOfDay.Seconds;
		}
		deactivateRangeBaseEvent = false;
	}

	private void SetPickerVisibility(TimePartVisibility visibility)
	{
		SetVisibility(hourInput, minuteInput, secondInput, visibility);
		SetAmPmVisibility();
	}

	private void UnsubscribeTimePickerEvents(params Selector[] selectors)
	{
		foreach (Selector item in selectors.Where((Selector i) => i != null))
		{
			item.PreviewKeyDown -= TimePickerPreviewKeyDown;
			item.SelectionChanged -= TimePickerSelectionChanged;
		}
	}

	private void SubscribeTimePickerEvents(params Selector[] selectors)
	{
		foreach (Selector item in selectors.Where((Selector i) => i != null))
		{
			item.PreviewKeyDown += TimePickerPreviewKeyDown;
			item.SelectionChanged += TimePickerSelectionChanged;
		}
	}

	private bool ProcessKey(KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.System:
		{
			Key systemKey = e.SystemKey;
			if (systemKey == Key.Down && (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
			{
				TogglePopUp();
				return true;
			}
			break;
		}
		case Key.Return:
			SetSelectedDateTime();
			return true;
		}
		return false;
	}

	protected abstract void SetSelectedDateTime();

	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (textInputChanged)
		{
			textInputChanged = false;
			SetSelectedDateTime();
		}
	}

	private void TextBox_KeyDown(object sender, KeyEventArgs e)
	{
		e.Handled = ProcessKey(e) || e.Handled;
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (!deactivateTextChangedEvent)
		{
			textInputChanged = true;
		}
	}
}
