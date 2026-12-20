using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal class RatingBar : Control
{
	internal class TextBlockForegroundConverter : IMultiValueConverter
	{
		internal static byte SemiTransparent => 66;

		public static TextBlockForegroundConverter Instance { get; } = new TextBlockForegroundConverter();

		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values != null && values.Length == 5 && values[0] is SolidColorBrush solidColorBrush && values[1] is Orientation orientation && values[2] is bool flag && values[3] is double num && values[4] is int num2)
			{
				if (num >= (double)num2)
				{
					return solidColorBrush;
				}
				Color color = solidColorBrush.Color;
				Color color2 = Color.FromArgb(SemiTransparent, solidColorBrush.Color.R, solidColorBrush.Color.G, solidColorBrush.Color.B);
				if (num > (double)num2 - 1.0)
				{
					double num3 = num - (double)num2 + 1.0;
					if (flag)
					{
						num3 = 1.0 - num3;
					}
					return new LinearGradientBrush
					{
						StartPoint = ((orientation == Orientation.Horizontal) ? new Point(0.0, 0.5) : new Point(0.5, 0.0)),
						EndPoint = ((orientation == Orientation.Horizontal) ? new Point(1.0, 0.5) : new Point(0.5, 1.0)),
						GradientStops = CreateGradientStopCollection(color, color2, num3, flag)
					};
				}
				return new SolidColorBrush(color2);
			}
			return Brushes.Transparent;
			static GradientStopCollection CreateGradientStopCollection(Color originalColor, Color semiTransparent, double offset, bool invertDirection)
			{
				if (invertDirection)
				{
					return new GradientStopCollection
					{
						new GradientStop
						{
							Color = semiTransparent,
							Offset = offset
						},
						new GradientStop
						{
							Color = originalColor,
							Offset = offset
						}
					};
				}
				return new GradientStopCollection
				{
					new GradientStop
					{
						Color = originalColor,
						Offset = offset
					},
					new GradientStop
					{
						Color = semiTransparent,
						Offset = offset
					}
				};
			}
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	internal class PreviewIndicatorTransformXConverter : IMultiValueConverter
	{
		public static PreviewIndicatorTransformXConverter Instance { get; } = new PreviewIndicatorTransformXConverter();

		internal static double Margin => 2.0;

		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values.Length >= 7 && values[0] is double num && values[1] is double num2 && values[2] is Orientation orientation && values[3] is bool flag && values[4] is bool flag2 && values[5] is double num3 && values[6] is int num4)
			{
				if (!flag2)
				{
					return orientation switch
					{
						Orientation.Horizontal => (num - num2) / 2.0, 
						Orientation.Vertical => 0.0 - num2 - Margin, 
						_ => throw new ArgumentOutOfRangeException(), 
					};
				}
				double num5 = num3 % 1.0;
				if (Math.Abs((double)num4 - num3) <= double.Epsilon)
				{
					num5 = 1.0;
				}
				else if (num5 <= double.Epsilon)
				{
					num5 = 0.0;
				}
				return orientation switch
				{
					Orientation.Horizontal => flag ? ((1.0 - num5) * num - num2 / 2.0) : (num5 * num - num2 / 2.0), 
					Orientation.Vertical => 0.0 - num2 - Margin, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
			}
			return 1.0;
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	internal class PreviewIndicatorTransformYConverter : IMultiValueConverter
	{
		public static PreviewIndicatorTransformYConverter Instance { get; } = new PreviewIndicatorTransformYConverter();

		internal static double Margin => 2.0;

		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values.Length >= 7 && values[0] is double num && values[1] is double num2 && values[2] is Orientation orientation && values[3] is bool flag && values[4] is bool flag2 && values[5] is double num3 && values[6] is int num4)
			{
				if (!flag2)
				{
					return orientation switch
					{
						Orientation.Horizontal => 0.0 - num2 - Margin, 
						Orientation.Vertical => (num - num2) / 2.0, 
						_ => throw new ArgumentOutOfRangeException(), 
					};
				}
				double num5 = num3 % 1.0;
				if (Math.Abs((double)num4 - num3) <= double.Epsilon)
				{
					num5 = 1.0;
				}
				else if (num5 <= double.Epsilon)
				{
					num5 = 0.0;
				}
				return orientation switch
				{
					Orientation.Horizontal => 0.0 - num2 - Margin, 
					Orientation.Vertical => flag ? ((1.0 - num5) * num - num2 / 2.0) : (num5 * num - num2 / 2.0), 
					_ => throw new ArgumentOutOfRangeException(), 
				};
			}
			return 1.0;
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	public static readonly RoutedCommand SelectRatingCommand;

	private readonly ObservableCollection<RatingBarButton> _ratingButtonsInternal = new ObservableCollection<RatingBarButton>();

	private readonly ReadOnlyObservableCollection<RatingBarButton> _ratingButtons;

	public static readonly DependencyProperty MinProperty;

	public static readonly DependencyProperty MaxProperty;

	private static readonly DependencyPropertyKey IsFractionalValueEnabledPropertyKey;

	internal static readonly DependencyProperty IsFractionalValueEnabledProperty;

	public static readonly DependencyProperty ValueIncrementsProperty;

	public static readonly DependencyProperty IsPreviewValueEnabledProperty;

	private static readonly DependencyPropertyKey PreviewValuePropertyKey;

	internal static readonly DependencyProperty PreviewValueProperty;

	public static readonly DependencyProperty ValueProperty;

	public static readonly RoutedEvent ValueChangedEvent;

	public static readonly DependencyProperty ValueItemContainerButtonStyleProperty;

	public static readonly DependencyProperty ValueItemTemplateProperty;

	public static readonly DependencyProperty ValueItemTemplateSelectorProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty IsReadOnlyProperty;

	public static readonly DependencyProperty InvertDirectionProperty;

	public int Min
	{
		get
		{
			return (int)GetValue(MinProperty);
		}
		set
		{
			SetValue(MinProperty, value);
		}
	}

	public int Max
	{
		get
		{
			return (int)GetValue(MaxProperty);
		}
		set
		{
			SetValue(MaxProperty, value);
		}
	}

	internal bool IsFractionalValueEnabled
	{
		get
		{
			return (bool)GetValue(IsFractionalValueEnabledProperty);
		}
		private set
		{
			SetValue(IsFractionalValueEnabledPropertyKey, value);
		}
	}

	public double ValueIncrements
	{
		get
		{
			return (double)GetValue(ValueIncrementsProperty);
		}
		set
		{
			SetValue(ValueIncrementsProperty, value);
		}
	}

	public bool IsPreviewValueEnabled
	{
		get
		{
			return (bool)GetValue(IsPreviewValueEnabledProperty);
		}
		set
		{
			SetValue(IsPreviewValueEnabledProperty, value);
		}
	}

	internal double? PreviewValue
	{
		get
		{
			return (double?)GetValue(PreviewValueProperty);
		}
		private set
		{
			SetValue(PreviewValuePropertyKey, value);
		}
	}

	public double Value
	{
		get
		{
			return (double)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public ReadOnlyObservableCollection<RatingBarButton> RatingButtons => _ratingButtons;

	public Style? ValueItemContainerButtonStyle
	{
		get
		{
			return (Style)GetValue(ValueItemContainerButtonStyleProperty);
		}
		set
		{
			SetValue(ValueItemContainerButtonStyleProperty, value);
		}
	}

	public DataTemplate? ValueItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ValueItemTemplateProperty);
		}
		set
		{
			SetValue(ValueItemTemplateProperty, value);
		}
	}

	public DataTemplateSelector? ValueItemTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(ValueItemTemplateSelectorProperty);
		}
		set
		{
			SetValue(ValueItemTemplateSelectorProperty, value);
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

	public bool InvertDirection
	{
		get
		{
			return (bool)GetValue(InvertDirectionProperty);
		}
		set
		{
			SetValue(InvertDirectionProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<double> ValueChanged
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

	static RatingBar()
	{
		SelectRatingCommand = new RoutedCommand();
		MinProperty = DependencyProperty.Register("Min", typeof(int), typeof(RatingBar), new PropertyMetadata(1, MinPropertyChangedCallback, MinPropertyCoerceValueCallback));
		MaxProperty = DependencyProperty.Register("Max", typeof(int), typeof(RatingBar), new PropertyMetadata(5, MaxPropertyChangedCallback, MaxPropertyCoerceValueCallback));
		IsFractionalValueEnabledPropertyKey = DependencyProperty.RegisterReadOnly("IsFractionalValueEnabled", typeof(bool), typeof(RatingBar), new PropertyMetadata(false));
		IsFractionalValueEnabledProperty = IsFractionalValueEnabledPropertyKey.DependencyProperty;
		ValueIncrementsProperty = DependencyProperty.Register("ValueIncrements", typeof(double), typeof(RatingBar), new PropertyMetadata(1.0, ValueIncrementsPropertyChangedCallback, ValueIncrementsCoerceValueCallback));
		IsPreviewValueEnabledProperty = DependencyProperty.Register("IsPreviewValueEnabled", typeof(bool), typeof(RatingBar), new PropertyMetadata(false));
		PreviewValuePropertyKey = DependencyProperty.RegisterReadOnly("PreviewValue", typeof(double?), typeof(RatingBar), new PropertyMetadata(null, null, PreviewValuePropertyCoerceValueCallback));
		PreviewValueProperty = PreviewValuePropertyKey.DependencyProperty;
		ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(RatingBar), new PropertyMetadata(0.0, ValuePropertyChangedCallback, ValuePropertyCoerceValueCallback));
		ValueChangedEvent = EventManager.RegisterRoutedEvent("Value", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double>), typeof(RatingBar));
		ValueItemContainerButtonStyleProperty = DependencyProperty.Register("ValueItemContainerButtonStyle", typeof(Style), typeof(RatingBar), new PropertyMetadata((object)null));
		ValueItemTemplateProperty = DependencyProperty.Register("ValueItemTemplate", typeof(DataTemplate), typeof(RatingBar), new PropertyMetadata((object)null));
		ValueItemTemplateSelectorProperty = DependencyProperty.Register("ValueItemTemplateSelector", typeof(DataTemplateSelector), typeof(RatingBar), new PropertyMetadata((object)null));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(RatingBar), new PropertyMetadata(Orientation.Horizontal));
		IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(RatingBar), new PropertyMetadata(false));
		InvertDirectionProperty = DependencyProperty.Register("InvertDirection", typeof(bool), typeof(RatingBar), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RatingBar), new FrameworkPropertyMetadata(typeof(RatingBar)));
	}

	public RatingBar()
	{
		CommandBindings.Add(new CommandBinding(SelectRatingCommand, SelectItemHandler));
		_ratingButtons = new ReadOnlyObservableCollection<RatingBarButton>(_ratingButtonsInternal);
		MouseLeave += RatingBar_MouseLeave;
	}

	private void SelectItemHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		if (executedRoutedEventArgs.Parameter is int num && !IsReadOnly)
		{
			if (!IsFractionalValueEnabled)
			{
				Value = num;
			}
			else
			{
				Value = GetValueAtMousePosition((RatingBarButton)executedRoutedEventArgs.OriginalSource);
			}
		}
	}

	private double GetValueAtMousePosition(RatingBarButton ratingBarButton)
	{
		Point position = Mouse.GetPosition(ratingBarButton);
		double num = Orientation switch
		{
			Orientation.Horizontal => (!InvertDirection) ? (position.X / ratingBarButton.ActualWidth) : (1.0 - position.X / ratingBarButton.ActualWidth), 
			Orientation.Vertical => (!InvertDirection) ? (position.Y / ratingBarButton.ActualHeight) : (1.0 - position.Y / ratingBarButton.ActualHeight), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		return (double)(ratingBarButton.Value - 1) + num;
	}

	private static void MinPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		RatingBar ratingBar = (RatingBar)dependencyObject;
		ratingBar.CoerceValue(ValueProperty);
		ratingBar.RebuildButtons();
	}

	private static object MinPropertyCoerceValueCallback(DependencyObject d, object baseValue)
	{
		RatingBar ratingBar = (RatingBar)d;
		return Math.Min((int)baseValue, ratingBar.Max);
	}

	private static void MaxPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		RatingBar ratingBar = (RatingBar)dependencyObject;
		ratingBar.CoerceValue(ValueProperty);
		ratingBar.RebuildButtons();
	}

	private static object MaxPropertyCoerceValueCallback(DependencyObject d, object baseValue)
	{
		RatingBar ratingBar = (RatingBar)d;
		return Math.Max((int)baseValue, ratingBar.Min);
	}

	private static void ValueIncrementsPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RatingBar ratingBar = (RatingBar)d;
		ratingBar.IsFractionalValueEnabled = Math.Abs(ratingBar.ValueIncrements - 1.0) > 1E-10;
		ratingBar.RebuildButtons();
	}

	private static object ValueIncrementsCoerceValueCallback(DependencyObject d, object baseValue)
	{
		return Math.Max(double.Epsilon, Math.Min(1.0, (double)baseValue));
	}

	private static object? PreviewValuePropertyCoerceValueCallback(DependencyObject d, object? baseValue)
	{
		if (baseValue == null)
		{
			return null;
		}
		RatingBar ratingBar = (RatingBar)d;
		if (baseValue is double num)
		{
			if (!ratingBar.IsFractionalValueEnabled)
			{
				num = Math.Ceiling(num);
			}
			return ratingBar.CoerceToValidIncrement(num);
		}
		return (double)ratingBar.Min;
	}

	private static void ValuePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		OnValueChanged((RatingBar)dependencyObject, dependencyPropertyChangedEventArgs);
	}

	private static object ValuePropertyCoerceValueCallback(DependencyObject d, object baseValue)
	{
		RatingBar ratingBar = (RatingBar)d;
		if (!ratingBar.IsFractionalValueEnabled)
		{
			return baseValue;
		}
		if (baseValue is double value)
		{
			return ratingBar.CoerceToValidIncrement(value);
		}
		return (double)ratingBar.Min;
	}

	private double CoerceToValidIncrement(double value)
	{
		double val = Math.Round(value / ValueIncrements, MidpointRounding.AwayFromZero) * ValueIncrements;
		return Math.Min(Max, Math.Max(Min, val));
	}

	private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RatingBar ratingBar = (RatingBar)d;
		RoutedPropertyChangedEventArgs<double> e2 = new RoutedPropertyChangedEventArgs<double>((double)e.OldValue, (double)e.NewValue)
		{
			RoutedEvent = ValueChangedEvent
		};
		ratingBar.RaiseEvent(e2);
	}

	private void RebuildButtons()
	{
		foreach (RatingBarButton item in _ratingButtonsInternal)
		{
			item.MouseMove -= RatingBarButton_MouseMove;
		}
		_ratingButtonsInternal.Clear();
		foreach (RatingBarButton item2 in _ratingButtonsInternal)
		{
			item2.MouseMove -= RatingBarButton_MouseMove;
		}
		_ratingButtonsInternal.Clear();
		int num = (IsFractionalValueEnabled ? (Min + 1) : Min);
		if (InvertDirection)
		{
			for (int num2 = Max; num2 >= num; num2--)
			{
				RatingBarButton ratingBarButton = new RatingBarButton
				{
					Content = num2,
					ContentTemplate = ValueItemTemplate,
					ContentTemplateSelector = ValueItemTemplateSelector,
					Style = ValueItemContainerButtonStyle,
					Value = num2
				};
				ratingBarButton.MouseMove += RatingBarButton_MouseMove;
				_ratingButtonsInternal.Add(ratingBarButton);
			}
		}
		else
		{
			for (int i = num; i <= Max; i++)
			{
				RatingBarButton ratingBarButton2 = new RatingBarButton
				{
					Content = i,
					ContentTemplate = ValueItemTemplate,
					ContentTemplateSelector = ValueItemTemplateSelector,
					Style = ValueItemContainerButtonStyle,
					Value = i
				};
				ratingBarButton2.MouseMove += RatingBarButton_MouseMove;
				_ratingButtonsInternal.Add(ratingBarButton2);
			}
		}
	}

	private void RatingBar_MouseLeave(object sender, MouseEventArgs e)
	{
		PreviewValue = null;
	}

	private void RatingBarButton_MouseMove(object sender, MouseEventArgs e)
	{
		if (IsPreviewValueEnabled)
		{
			RatingBarButton ratingBarButton = (RatingBarButton)sender;
			PreviewValue = GetValueAtMousePosition(ratingBarButton);
		}
	}

	public override void OnApplyTemplate()
	{
		RebuildButtons();
		base.OnApplyTemplate();
	}
}
