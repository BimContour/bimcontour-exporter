using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_PopupContainer", Type = typeof(StackPanel))]
[TemplatePart(Name = "PART_Calendar", Type = typeof(ContentPresenter))]
[StyleTypedProperty(Property = "CalendarStyle", StyleTargetType = typeof(System.Windows.Controls.Calendar))]
internal class DateTimePicker : TimePickerBase
{
	private const string PART_PopupContainer = "PART_PopupContainer";

	private const string PART_Calendar = "PART_Calendar";

	private FrameworkElement popupContainer;

	private ContentPresenter popupCalendarPresenter;

	private System.Windows.Controls.Calendar calendar;

	public static readonly DependencyProperty DisplayDateEndProperty;

	public static readonly DependencyProperty DisplayDateProperty;

	public static readonly DependencyProperty DisplayDateStartProperty;

	public static readonly DependencyProperty FirstDayOfWeekProperty;

	public static readonly DependencyProperty IsTodayHighlightedProperty;

	public static readonly DependencyProperty SelectedDateFormatProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty CalendarStyleProperty;

	public DateTime? DisplayDateEnd
	{
		get
		{
			return (DateTime?)GetValue(DisplayDateEndProperty);
		}
		set
		{
			SetValue(DisplayDateEndProperty, value);
		}
	}

	public DateTime DisplayDate
	{
		get
		{
			return (DateTime)GetValue(DisplayDateProperty);
		}
		set
		{
			SetValue(DisplayDateProperty, value);
		}
	}

	public DateTime? DisplayDateStart
	{
		get
		{
			return (DateTime?)GetValue(DisplayDateStartProperty);
		}
		set
		{
			SetValue(DisplayDateStartProperty, value);
		}
	}

	public DayOfWeek FirstDayOfWeek
	{
		get
		{
			return (DayOfWeek)GetValue(FirstDayOfWeekProperty);
		}
		set
		{
			SetValue(FirstDayOfWeekProperty, value);
		}
	}

	public bool IsTodayHighlighted
	{
		get
		{
			return (bool)GetValue(IsTodayHighlightedProperty);
		}
		set
		{
			SetValue(IsTodayHighlightedProperty, BooleanBoxes.Box(value));
		}
	}

	[Category("Appearance")]
	[DefaultValue(DatePickerFormat.Short)]
	public DatePickerFormat SelectedDateFormat
	{
		get
		{
			return (DatePickerFormat)GetValue(SelectedDateFormatProperty);
		}
		set
		{
			SetValue(SelectedDateFormatProperty, value);
		}
	}

	[Category("Layout")]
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

	public Style CalendarStyle
	{
		get
		{
			return (Style)GetValue(CalendarStyleProperty);
		}
		set
		{
			SetValue(CalendarStyleProperty, value);
		}
	}

	public CalendarBlackoutDatesCollection BlackoutDates => calendar.BlackoutDates;

	static DateTimePicker()
	{
		DisplayDateEndProperty = DatePicker.DisplayDateEndProperty.AddOwner(typeof(DateTimePicker));
		DisplayDateProperty = DatePicker.DisplayDateProperty.AddOwner(typeof(DateTimePicker));
		DisplayDateStartProperty = DatePicker.DisplayDateStartProperty.AddOwner(typeof(DateTimePicker));
		FirstDayOfWeekProperty = DatePicker.FirstDayOfWeekProperty.AddOwner(typeof(DateTimePicker));
		IsTodayHighlightedProperty = DatePicker.IsTodayHighlightedProperty.AddOwner(typeof(DateTimePicker));
		SelectedDateFormatProperty = DatePicker.SelectedDateFormatProperty.AddOwner(typeof(DateTimePicker), new FrameworkPropertyMetadata(DatePickerFormat.Short, OnSelectedDateFormatChanged));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(DateTimePicker), new PropertyMetadata(Orientation.Horizontal, null, CoerceOrientation));
		CalendarStyleProperty = DependencyProperty.Register("CalendarStyle", typeof(Style), typeof(DateTimePicker));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DateTimePicker), new FrameworkPropertyMetadata(typeof(DateTimePicker)));
		TimePickerBase.IsClockVisibleProperty.OverrideMetadata(typeof(DateTimePicker), new PropertyMetadata(OnClockVisibilityChanged));
	}

	public DateTimePicker()
	{
		InitializeCalendar();
		SetCurrentValue(DisplayDateProperty, DateTime.Today);
	}

	protected override void FocusElementAfterIsDropDownOpenChanged()
	{
		if (calendar != null)
		{
			Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)(() =>
			{
				calendar.Focus();
			}));
		}
	}

	private void InitializeCalendar()
	{
		calendar = new System.Windows.Controls.Calendar();
		calendar.PreviewKeyDown += CalendarPreviewKeyDown;
		calendar.DisplayDateChanged += CalendarDisplayDateChanged;
		calendar.SelectedDatesChanged += CalendarSelectedDateChanged;
		calendar.PreviewMouseUp += CalendarPreviewMouseUp;
		calendar.HorizontalAlignment = HorizontalAlignment.Left;
		calendar.VerticalAlignment = VerticalAlignment.Top;
		calendar.SelectionMode = CalendarSelectionMode.SingleDate;
		calendar.SetBinding(Control.ForegroundProperty, GetBinding(Control.ForegroundProperty));
		calendar.SetBinding(FrameworkElement.StyleProperty, GetBinding(CalendarStyleProperty));
		calendar.SetBinding(System.Windows.Controls.Calendar.IsTodayHighlightedProperty, GetBinding(IsTodayHighlightedProperty));
		calendar.SetBinding(System.Windows.Controls.Calendar.FirstDayOfWeekProperty, GetBinding(FirstDayOfWeekProperty));
		calendar.SetBinding(System.Windows.Controls.Calendar.SelectedDateProperty, GetBinding(TimePickerBase.SelectedDateTimeProperty, BindingMode.OneWay));
		calendar.SetBinding(System.Windows.Controls.Calendar.DisplayDateProperty, GetBinding(DisplayDateProperty));
		calendar.SetBinding(System.Windows.Controls.Calendar.DisplayDateStartProperty, GetBinding(DisplayDateStartProperty));
		calendar.SetBinding(System.Windows.Controls.Calendar.DisplayDateEndProperty, GetBinding(DisplayDateEndProperty));
		calendar.SetBinding(Control.FontFamilyProperty, GetBinding(Control.FontFamilyProperty));
		calendar.SetBinding(Control.FontSizeProperty, GetBinding(Control.FontSizeProperty));
		calendar.SetBinding(FrameworkElement.FlowDirectionProperty, GetBinding(FrameworkElement.FlowDirectionProperty));
		RenderOptions.SetClearTypeHint(calendar, ClearTypeHint.Enabled);
	}

	public override void OnApplyTemplate()
	{
		if (popupCalendarPresenter != null)
		{
			popupCalendarPresenter.Content = null;
		}
		base.OnApplyTemplate();
		popupContainer = GetTemplateChild("PART_PopupContainer") as StackPanel;
		popupContainer?.SetBinding(StackPanel.OrientationProperty, GetBinding(OrientationProperty));
		popupCalendarPresenter = GetTemplateChild("PART_Calendar") as ContentPresenter;
		if (popupCalendarPresenter != null)
		{
			popupCalendarPresenter.Content = calendar;
		}
	}

	private static void CalendarPreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (Mouse.Captured is CalendarItem)
		{
			Mouse.Capture(null);
		}
	}

	private void CalendarDisplayDateChanged(object sender, CalendarDateChangedEventArgs e)
	{
		DateTime? addedDate = e.AddedDate;
		if (addedDate.HasValue)
		{
			DateTime valueOrDefault = addedDate.GetValueOrDefault();
			if (valueOrDefault != DisplayDate)
			{
				SetCurrentValue(DisplayDateProperty, valueOrDefault);
			}
		}
	}

	private void CalendarPreviewKeyDown(object sender, RoutedEventArgs e)
	{
		KeyEventArgs e2 = (KeyEventArgs)e;
		if (e2.Key == Key.Escape || ((e2.Key == Key.Return || e2.Key == Key.Space) && calendar.DisplayMode == CalendarMode.Month))
		{
			SetCurrentValue(TimePickerBase.IsDropDownOpenProperty, BooleanBoxes.FalseBox);
			if (e2.Key == Key.Escape)
			{
				SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, originalSelectedDateTime);
			}
		}
	}

	protected override void OnPopUpOpened()
	{
		if (calendar != null)
		{
			calendar.DisplayMode = CalendarMode.Month;
			calendar.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
		}
	}

	protected override void OnPopUpClosed()
	{
		if (calendar.IsKeyboardFocusWithin)
		{
			MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
		}
	}

	private static void OnSelectedDateFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is DateTimePicker dateTimePicker)
		{
			dateTimePicker.WriteValueToTextBox();
		}
	}

	protected override void ApplyCulture()
	{
		base.ApplyCulture();
		SetCurrentValue(FirstDayOfWeekProperty, SpecificCultureInfo.DateTimeFormat.FirstDayOfWeek);
	}

	protected override string GetValueForTextBox()
	{
		DateTimeFormatInfo dateTimeFormat = SpecificCultureInfo.DateTimeFormat;
		string text = ((SelectedTimeFormat == TimePickerFormat.Long) ? dateTimeFormat.LongTimePattern : dateTimeFormat.ShortTimePattern);
		string text2 = ((SelectedDateFormat == DatePickerFormat.Long) ? dateTimeFormat.LongDatePattern : dateTimeFormat.ShortDatePattern);
		string text3 = string.Intern(text2 + " " + text);
		return GetSelectedDateTimeFromGUI()?.ToString(text3, SpecificCultureInfo);
	}

	protected override void SetSelectedDateTime()
	{
		if (textBox == null)
		{
			return;
		}
		if (DateTime.TryParse(textBox.Text, SpecificCultureInfo, DateTimeStyles.None, out var result))
		{
			SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, result);
			SetCurrentValue(DisplayDateProperty, result);
			return;
		}
		SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, null);
		if (!SelectedDateTime.HasValue)
		{
			WriteValueToTextBox();
		}
	}

	private static object CoerceOrientation(DependencyObject d, object basevalue)
	{
		if (((DateTimePicker)d).IsClockVisible)
		{
			return basevalue;
		}
		return Orientation.Vertical;
	}

	private static void OnClockVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		d.CoerceValue(OrientationProperty);
	}

	private void CalendarSelectedDateChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0 && SelectedDateTime.HasValue && DateTime.Compare((DateTime)e.AddedItems[0], SelectedDateTime.Value) != 0)
		{
			SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, (DateTime?)e.AddedItems[0] + GetSelectedTimeFromGUI());
		}
		else if (e.AddedItems.Count == 0)
		{
			SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, null);
		}
		else if (!SelectedDateTime.HasValue && e.AddedItems.Count > 0)
		{
			SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, (DateTime?)e.AddedItems[0] + GetSelectedTimeFromGUI());
		}
	}

	protected override void OnSelectedDateTimeChanged(DateTime? oldValue, DateTime? newValue)
	{
		calendar?.SetCurrentValue(System.Windows.Controls.Calendar.SelectedDateProperty, newValue);
		base.OnSelectedDateTimeChanged(oldValue, newValue);
	}

	private DateTime? GetSelectedDateTimeFromGUI()
	{
		DateTime? selectedDateTime = SelectedDateTime;
		if (selectedDateTime.HasValue)
		{
			return selectedDateTime.Value.Date + GetSelectedTimeFromGUI().GetValueOrDefault();
		}
		return null;
	}
}
