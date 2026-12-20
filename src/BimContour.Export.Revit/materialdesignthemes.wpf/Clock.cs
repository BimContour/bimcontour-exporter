using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using MaterialDesignThemes.Wpf.Converters;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_HoursCanvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_MinutesCanvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_SecondsCanvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_MinuteReadOut", Type = typeof(Grid))]
[TemplatePart(Name = "PART_HourReadOut", Type = typeof(Grid))]
[TemplateVisualState(GroupName = "DisplayModeStates", Name = "Hours")]
[TemplateVisualState(GroupName = "DisplayModeStates", Name = "Minutes")]
internal class Clock : Control
{
	public const string HoursCanvasPartName = "PART_HoursCanvas";

	public const string MinutesCanvasPartName = "PART_MinutesCanvas";

	public const string SecondsCanvasPartName = "PART_SecondsCanvas";

	public const string MinuteReadOutPartName = "PART_MinuteReadOut";

	public const string SecondReadOutPartName = "PART_SecondReadOut";

	public const string HourReadOutPartName = "PART_HourReadOut";

	public const string HoursVisualStateName = "Hours";

	public const string MinutesVisualStateName = "Minutes";

	public const string SecondsVisualStateName = "Seconds";

	private Point _centreCanvas = new Point(0.0, 0.0);

	private Point _currentStartPosition = new Point(0.0, 0.0);

	private Grid? _hourReadOutPartName;

	private Grid? _minuteReadOutPartName;

	private Grid? _secondReadOutPartName;

	public static readonly DependencyProperty TimeProperty;

	public static readonly RoutedEvent TimeChangedEvent;

	private static readonly DependencyPropertyKey IsMidnightHourPropertyKey;

	public static readonly DependencyProperty IsMidnightHourProperty;

	private static readonly DependencyPropertyKey IsMiddayHourPropertyKey;

	public static readonly DependencyProperty IsMiddayHourProperty;

	public static readonly DependencyProperty IsPostMeridiemProperty;

	public static readonly DependencyProperty Is24HoursProperty;

	public static readonly DependencyProperty DisplayModeProperty;

	public static readonly DependencyProperty DisplayAutomationProperty;

	public static readonly DependencyProperty ButtonStyleProperty;

	public static readonly DependencyProperty LesserButtonStyleProperty;

	public static readonly DependencyProperty ButtonRadiusRatioProperty;

	public static readonly DependencyProperty ButtonRadiusInnerRatioProperty;

	private static readonly DependencyPropertyKey HourLineAnglePropertyKey;

	public static readonly DependencyProperty HourLineAngleProperty;

	public static readonly DependencyProperty IsHeaderVisibleProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly RoutedEvent ClockChoiceMadeEvent;

	public DateTime Time
	{
		get
		{
			return (DateTime)GetValue(TimeProperty);
		}
		set
		{
			SetValue(TimeProperty, value);
		}
	}

	public bool IsMidnightHour
	{
		get
		{
			return (bool)GetValue(IsMidnightHourProperty);
		}
		private set
		{
			SetValue(IsMidnightHourPropertyKey, value);
		}
	}

	public bool IsMiddayHour
	{
		get
		{
			return (bool)GetValue(IsMiddayHourProperty);
		}
		private set
		{
			SetValue(IsMiddayHourPropertyKey, value);
		}
	}

	public bool IsPostMeridiem
	{
		get
		{
			return (bool)GetValue(IsPostMeridiemProperty);
		}
		set
		{
			SetValue(IsPostMeridiemProperty, value);
		}
	}

	public bool Is24Hours
	{
		get
		{
			return (bool)GetValue(Is24HoursProperty);
		}
		set
		{
			SetValue(Is24HoursProperty, value);
		}
	}

	public ClockDisplayMode DisplayMode
	{
		get
		{
			return (ClockDisplayMode)GetValue(DisplayModeProperty);
		}
		set
		{
			SetValue(DisplayModeProperty, value);
		}
	}

	public ClockDisplayAutomation DisplayAutomation
	{
		get
		{
			return (ClockDisplayAutomation)GetValue(DisplayAutomationProperty);
		}
		set
		{
			SetValue(DisplayAutomationProperty, value);
		}
	}

	public Style? ButtonStyle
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

	public Style? LesserButtonStyle
	{
		get
		{
			return (Style)GetValue(LesserButtonStyleProperty);
		}
		set
		{
			SetValue(LesserButtonStyleProperty, value);
		}
	}

	public double ButtonRadiusRatio
	{
		get
		{
			return (double)GetValue(ButtonRadiusRatioProperty);
		}
		set
		{
			SetValue(ButtonRadiusRatioProperty, value);
		}
	}

	public double ButtonRadiusInnerRatio
	{
		get
		{
			return (double)GetValue(ButtonRadiusInnerRatioProperty);
		}
		set
		{
			SetValue(ButtonRadiusInnerRatioProperty, value);
		}
	}

	public double HourLineAngle
	{
		get
		{
			return (double)GetValue(HourLineAngleProperty);
		}
		private set
		{
			SetValue(HourLineAnglePropertyKey, value);
		}
	}

	public bool IsHeaderVisible
	{
		get
		{
			return (bool)GetValue(IsHeaderVisibleProperty);
		}
		set
		{
			SetValue(IsHeaderVisibleProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public event EventHandler<TimeChangedEventArgs> TimeChanged
	{
		add
		{
			AddHandler(TimeChangedEvent, value);
		}
		remove
		{
			RemoveHandler(TimeChangedEvent, value);
		}
	}

	static Clock()
	{
		TimeProperty = DependencyProperty.Register("Time", typeof(DateTime), typeof(Clock), new FrameworkPropertyMetadata(default(DateTime), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, TimePropertyChangedCallback));
		TimeChangedEvent = EventManager.RegisterRoutedEvent("TimeChanged", RoutingStrategy.Direct, typeof(EventHandler<TimeChangedEventArgs>), typeof(Clock));
		IsMidnightHourPropertyKey = DependencyProperty.RegisterReadOnly("IsMidnightHour", typeof(bool), typeof(Clock), new PropertyMetadata(false));
		IsMidnightHourProperty = IsMidnightHourPropertyKey.DependencyProperty;
		IsMiddayHourPropertyKey = DependencyProperty.RegisterReadOnly("IsMiddayHour", typeof(bool), typeof(Clock), new PropertyMetadata(false));
		IsMiddayHourProperty = IsMiddayHourPropertyKey.DependencyProperty;
		IsPostMeridiemProperty = DependencyProperty.Register("IsPostMeridiem", typeof(bool), typeof(Clock), new PropertyMetadata(false, IsPostMeridiemPropertyChangedCallback));
		Is24HoursProperty = DependencyProperty.Register("Is24Hours", typeof(bool), typeof(Clock), new PropertyMetadata(false, Is24HoursChanged));
		DisplayModeProperty = DependencyProperty.Register("DisplayMode", typeof(ClockDisplayMode), typeof(Clock), new FrameworkPropertyMetadata(ClockDisplayMode.Hours, DisplayModePropertyChangedCallback));
		DisplayAutomationProperty = DependencyProperty.Register("DisplayAutomation", typeof(ClockDisplayAutomation), typeof(Clock), new PropertyMetadata(ClockDisplayAutomation.None));
		ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(Clock), new PropertyMetadata((object)null));
		LesserButtonStyleProperty = DependencyProperty.Register("LesserButtonStyle", typeof(Style), typeof(Clock), new PropertyMetadata((object)null));
		ButtonRadiusRatioProperty = DependencyProperty.Register("ButtonRadiusRatio", typeof(double), typeof(Clock), new PropertyMetadata(0.0));
		ButtonRadiusInnerRatioProperty = DependencyProperty.Register("ButtonRadiusInnerRatio", typeof(double), typeof(Clock), new PropertyMetadata(0.0));
		HourLineAnglePropertyKey = DependencyProperty.RegisterReadOnly("HourLineAngle", typeof(double), typeof(Clock), new PropertyMetadata(0.0));
		HourLineAngleProperty = HourLineAnglePropertyKey.DependencyProperty;
		IsHeaderVisibleProperty = DependencyProperty.Register("IsHeaderVisible", typeof(bool), typeof(Clock), new PropertyMetadata(false));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(Clock), new PropertyMetadata(default(CornerRadius)));
		ClockChoiceMadeEvent = EventManager.RegisterRoutedEvent("ClockChoiceMade", RoutingStrategy.Bubble, typeof(ClockChoiceMadeEventHandler), typeof(Clock));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Clock), new FrameworkPropertyMetadata(typeof(Clock)));
	}

	public Clock()
	{
		AddHandler(ClockItemButton.DragStartedEvent, new DragStartedEventHandler(ClockItemDragStartedHandler));
		AddHandler(ClockItemButton.DragDeltaEvent, new DragDeltaEventHandler(ClockItemDragDeltaHandler));
		AddHandler(ClockItemButton.DragCompletedEvent, new DragCompletedEventHandler(ClockItemDragCompletedHandler));
	}

	private static void TimePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		Clock clock = (Clock)dependencyObject;
		SetFlags(clock);
		TimeChangedEventArgs timeChangedEventArgs = new TimeChangedEventArgs(TimeChangedEvent, (DateTime)e.OldValue, (DateTime)e.NewValue);
		clock.OnTimeChanged(timeChangedEventArgs);
	}

	protected virtual void OnTimeChanged(TimeChangedEventArgs timeChangedEventArgs)
	{
		RaiseEvent(timeChangedEventArgs);
	}

	private static void IsPostMeridiemPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		Clock clock = (Clock)dependencyObject;
		if (clock.IsPostMeridiem && clock.Time.Hour < 12)
		{
			clock.Time = new DateTime(clock.Time.Year, clock.Time.Month, clock.Time.Day, clock.Time.Hour + 12, clock.Time.Minute, clock.Time.Second);
		}
		else if (!clock.IsPostMeridiem && clock.Time.Hour >= 12)
		{
			clock.Time = new DateTime(clock.Time.Year, clock.Time.Month, clock.Time.Day, clock.Time.Hour - 12, clock.Time.Minute, clock.Time.Second);
		}
	}

	private static void Is24HoursChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((Clock)d).GenerateButtons();
	}

	private static void DisplayModePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		((Clock)dependencyObject).GotoVisualState(!TransitionAssist.GetDisableTransitions(dependencyObject));
	}

	private static void OnClockChoiceMade(DependencyObject d, ClockDisplayMode displayMode)
	{
		Clock clock = (Clock)d;
		ClockChoiceMadeEventArgs e = new ClockChoiceMadeEventArgs(displayMode)
		{
			RoutedEvent = ClockChoiceMadeEvent
		};
		clock.RaiseEvent(e);
	}

	public override void OnApplyTemplate()
	{
		SetFlags(this);
		GenerateButtons();
		if (_hourReadOutPartName != null)
		{
			_hourReadOutPartName.PreviewMouseLeftButtonDown -= HourReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		if (_minuteReadOutPartName != null)
		{
			_minuteReadOutPartName.PreviewMouseLeftButtonDown -= MinuteReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		if (_secondReadOutPartName != null)
		{
			_secondReadOutPartName.PreviewMouseLeftButtonDown -= SecondReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		_hourReadOutPartName = GetTemplateChild("PART_HourReadOut") as Grid;
		_minuteReadOutPartName = GetTemplateChild("PART_MinuteReadOut") as Grid;
		_secondReadOutPartName = GetTemplateChild("PART_SecondReadOut") as Grid;
		if (_hourReadOutPartName != null)
		{
			_hourReadOutPartName.PreviewMouseLeftButtonDown += HourReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		if (_minuteReadOutPartName != null)
		{
			_minuteReadOutPartName.PreviewMouseLeftButtonDown += MinuteReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		if (_secondReadOutPartName != null)
		{
			_secondReadOutPartName.PreviewMouseLeftButtonDown += SecondReadOutPartNameOnPreviewMouseLeftButtonDown;
		}
		base.OnApplyTemplate();
		GotoVisualState(useTransitions: false);
	}

	private void GotoVisualState(bool useTransitions)
	{
		Clock control = this;
		string stateName;
		if (DisplayMode != ClockDisplayMode.Hours)
		{
			stateName = ((DisplayMode == ClockDisplayMode.Minutes) ? "Minutes" : "Seconds");
		}
		else
		{
			stateName = "Hours";
		}
		VisualStateManager.GoToState(control, stateName, useTransitions);
	}

	private void GenerateButtons()
	{
		if (GetTemplateChild("PART_HoursCanvas") is Canvas canvas)
		{
			RemoveExistingButtons(canvas);
			if (Is24Hours)
			{
				GenerateButtons(canvas, Enumerable.Range(13, 12).ToList(), ButtonRadiusRatio, new ClockItemIsCheckedConverter(() => Time, ClockDisplayMode.Hours, Is24Hours), (int i) => "ButtonStyle", "00", ClockDisplayMode.Hours);
				GenerateButtons(canvas, Enumerable.Range(1, 12).ToList(), ButtonRadiusInnerRatio, new ClockItemIsCheckedConverter(() => Time, ClockDisplayMode.Hours, Is24Hours), (int i) => "ButtonStyle", "#", ClockDisplayMode.Hours);
			}
			else
			{
				GenerateButtons(canvas, Enumerable.Range(1, 12).ToList(), ButtonRadiusRatio, new ClockItemIsCheckedConverter(() => Time, ClockDisplayMode.Hours, Is24Hours), (int i) => "ButtonStyle", "0", ClockDisplayMode.Hours);
			}
		}
		if (GetTemplateChild("PART_MinutesCanvas") is Canvas canvas2)
		{
			RemoveExistingButtons(canvas2);
			GenerateButtons(canvas2, Enumerable.Range(1, 60).ToList(), ButtonRadiusRatio, new ClockItemIsCheckedConverter(() => Time, ClockDisplayMode.Minutes, Is24Hours), (int i) => ((double)i / 5.0 % 1.0 != 0.0) ? "LesserButtonStyle" : "ButtonStyle", "0", ClockDisplayMode.Minutes);
		}
		if (GetTemplateChild("PART_SecondsCanvas") is Canvas canvas3)
		{
			RemoveExistingButtons(canvas3);
			GenerateButtons(canvas3, Enumerable.Range(1, 60).ToList(), ButtonRadiusRatio, new ClockItemIsCheckedConverter(() => Time, ClockDisplayMode.Seconds, Is24Hours), (int i) => ((double)i / 5.0 % 1.0 != 0.0) ? "LesserButtonStyle" : "ButtonStyle", "0", ClockDisplayMode.Seconds);
		}
		static void RemoveExistingButtons(Canvas canvas4)
		{
			for (int num = canvas4.Children.Count - 1; num >= 0; num--)
			{
				if (canvas4.Children[num] is ClockItemButton)
				{
					canvas4.Children.RemoveAt(num);
				}
			}
		}
	}

	private void SecondReadOutPartNameOnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		SetCurrentValue(DisplayModeProperty, ClockDisplayMode.Seconds);
	}

	private void MinuteReadOutPartNameOnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		SetCurrentValue(DisplayModeProperty, ClockDisplayMode.Minutes);
	}

	private void HourReadOutPartNameOnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		SetCurrentValue(DisplayModeProperty, ClockDisplayMode.Hours);
	}

	private void GenerateButtons(Panel canvas, ICollection<int> range, double radiusRatio, IValueConverter isCheckedConverter, Func<int, string> stylePropertySelector, string format, ClockDisplayMode clockDisplayMode)
	{
		double num = 360.0 / (double)range.Count * (Math.PI / 180.0);
		if (canvas.Width < 10.0 || Math.Abs(canvas.Height - canvas.Width) > 0.0)
		{
			return;
		}
		_centreCanvas = new Point(canvas.Width / 2.0, canvas.Height / 2.0);
		double num2 = _centreCanvas.X * radiusRatio;
		foreach (int item in range)
		{
			ClockItemButton clockItemButton = new ClockItemButton();
			clockItemButton.SetBinding(FrameworkElement.StyleProperty, GetBinding(stylePropertySelector(item)));
			double num3 = Math.Cos((double)item * num) * num2;
			double num4 = Math.Sin((double)item * num) * num2;
			clockItemButton.CentreX = _centreCanvas.X + num4;
			clockItemButton.CentreY = _centreCanvas.Y - num3;
			clockItemButton.SetBinding(ToggleButton.IsCheckedProperty, GetBinding("Time", null, isCheckedConverter, item));
			clockItemButton.SetBinding(Canvas.LeftProperty, GetBinding("X", clockItemButton));
			clockItemButton.SetBinding(Canvas.TopProperty, GetBinding("Y", clockItemButton));
			clockItemButton.Content = ((item != 60) ? ((item != 24 || clockDisplayMode != ClockDisplayMode.Hours) ? item : 0) : 0).ToString(format);
			canvas.Children.Add(clockItemButton);
		}
		BindingBase GetBinding(string propertyName, object? owner = null, IValueConverter? converter = null, object? converterParameter = null)
		{
			return new Binding(propertyName)
			{
				Source = (owner ?? this),
				Converter = converter,
				ConverterParameter = converterParameter
			};
		}
	}

	private void ClockItemDragCompletedHandler(object sender, DragCompletedEventArgs e)
	{
		OnClockChoiceMade(this, DisplayMode);
		switch (DisplayAutomation)
		{
		case ClockDisplayAutomation.Cycle:
			DisplayMode = ((DisplayMode == ClockDisplayMode.Hours) ? ClockDisplayMode.Minutes : ClockDisplayMode.Hours);
			break;
		case ClockDisplayAutomation.CycleWithSeconds:
			if (DisplayMode == ClockDisplayMode.Hours)
			{
				DisplayMode = ClockDisplayMode.Minutes;
			}
			else if (DisplayMode == ClockDisplayMode.Minutes)
			{
				DisplayMode = ClockDisplayMode.Seconds;
			}
			else
			{
				DisplayMode = ClockDisplayMode.Hours;
			}
			break;
		case ClockDisplayAutomation.ToMinutesOnly:
			if (DisplayMode == ClockDisplayMode.Hours)
			{
				DisplayMode = ClockDisplayMode.Minutes;
			}
			break;
		case ClockDisplayAutomation.ToSeconds:
			if (DisplayMode == ClockDisplayMode.Hours)
			{
				DisplayMode = ClockDisplayMode.Minutes;
			}
			else if (DisplayMode == ClockDisplayMode.Minutes)
			{
				DisplayMode = ClockDisplayMode.Seconds;
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ClockDisplayAutomation.None:
			break;
		}
	}

	private void ClockItemDragStartedHandler(object sender, DragStartedEventArgs dragStartedEventArgs)
	{
		_currentStartPosition = new Point(dragStartedEventArgs.HorizontalOffset, dragStartedEventArgs.VerticalOffset);
	}

	private void ClockItemDragDeltaHandler(object sender, DragDeltaEventArgs dragDeltaEventArgs)
	{
		Point point = new Point(_currentStartPosition.X + dragDeltaEventArgs.HorizontalChange, _currentStartPosition.Y + dragDeltaEventArgs.VerticalChange);
		Point point2 = new Point(point.X - _centreCanvas.X, point.Y - _centreCanvas.Y);
		double num = Math.Atan2(point2.X, 0.0 - point2.Y);
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		DateTime dateTime;
		if (DisplayMode == ClockDisplayMode.Hours)
		{
			if (Is24Hours)
			{
				double num2 = _centreCanvas.X * ButtonRadiusInnerRatio + (_centreCanvas.X * ButtonRadiusRatio - _centreCanvas.X * ButtonRadiusInnerRatio) / 2.0;
				bool flag = Math.Sqrt((_centreCanvas.X - point.X) * (_centreCanvas.X - point.X) + (_centreCanvas.Y - point.Y) * (_centreCanvas.Y - point.Y)) > num2;
				int num3 = (int)Math.Round(6.0 * num / Math.PI, MidpointRounding.AwayFromZero) % 12 + (flag ? 12 : 0);
				switch (num3)
				{
				case 12:
					num3 = 0;
					break;
				case 0:
					num3 = 12;
					break;
				}
				dateTime = new DateTime(Time.Year, Time.Month, Time.Day, num3, Time.Minute, Time.Second);
			}
			else
			{
				dateTime = new DateTime(Time.Year, Time.Month, Time.Day, (int)Math.Round(6.0 * num / Math.PI, MidpointRounding.AwayFromZero) % 12 + (IsPostMeridiem ? 12 : 0), Time.Minute, Time.Second);
			}
		}
		else
		{
			int num4 = (int)Math.Round(30.0 * num / Math.PI, MidpointRounding.AwayFromZero) % 60;
			dateTime = ((DisplayMode != ClockDisplayMode.Minutes) ? new DateTime(Time.Year, Time.Month, Time.Day, Time.Hour, Time.Minute, num4) : new DateTime(Time.Year, Time.Month, Time.Day, Time.Hour, num4, Time.Second));
		}
		SetCurrentValue(TimeProperty, dateTime);
	}

	private static void SetFlags(Clock clock)
	{
		clock.IsPostMeridiem = clock.Time.Hour >= 12;
		clock.IsMidnightHour = clock.Time.Hour == 0;
		clock.IsMiddayHour = clock.Time.Hour == 12;
	}
}
