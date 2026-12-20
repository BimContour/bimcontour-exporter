using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class ButtonProgressAssist
{
	private const double DefaultMaximum = 100.0;

	public static readonly DependencyProperty MinimumProperty = DependencyProperty.RegisterAttached("Minimum", typeof(double), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(0.0));

	public static readonly DependencyProperty MaximumProperty = DependencyProperty.RegisterAttached("Maximum", typeof(double), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(100.0));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.RegisterAttached("Value", typeof(double), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(0.0));

	public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.RegisterAttached("IsIndeterminate", typeof(bool), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(false));

	public static readonly DependencyProperty IndicatorForegroundProperty = DependencyProperty.RegisterAttached("IndicatorForeground", typeof(Brush), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty IndicatorBackgroundProperty = DependencyProperty.RegisterAttached("IndicatorBackground", typeof(Brush), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty IsIndicatorVisibleProperty = DependencyProperty.RegisterAttached("IsIndicatorVisible", typeof(bool), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(false));

	public static readonly DependencyProperty OpacityProperty = DependencyProperty.RegisterAttached("Opacity", typeof(double), typeof(ButtonProgressAssist), new FrameworkPropertyMetadata(0.0));

	public static double GetMinimum(ButtonBase element)
	{
		return (double)element.GetValue(MinimumProperty);
	}

	public static void SetMinimum(ButtonBase element, double value)
	{
		element.SetValue(MinimumProperty, value);
	}

	public static double GetMaximum(ButtonBase element)
	{
		return (double)element.GetValue(MaximumProperty);
	}

	public static void SetMaximum(ButtonBase element, double value)
	{
		element.SetValue(MaximumProperty, value);
	}

	public static double GetValue(ButtonBase element)
	{
		return (double)element.GetValue(ValueProperty);
	}

	public static void SetValue(ButtonBase element, double value)
	{
		element.SetValue(ValueProperty, value);
	}

	public static bool GetIsIndeterminate(ButtonBase element)
	{
		return (bool)element.GetValue(IsIndeterminateProperty);
	}

	public static void SetIsIndeterminate(ButtonBase element, bool isIndeterminate)
	{
		element.SetValue(IsIndeterminateProperty, isIndeterminate);
	}

	public static Brush GetIndicatorForeground(ButtonBase element)
	{
		return (Brush)element.GetValue(IndicatorForegroundProperty);
	}

	public static void SetIndicatorForeground(ButtonBase element, Brush indicatorForeground)
	{
		element.SetValue(IndicatorForegroundProperty, indicatorForeground);
	}

	public static Brush GetIndicatorBackground(ButtonBase element)
	{
		return (Brush)element.GetValue(IndicatorBackgroundProperty);
	}

	public static void SetIndicatorBackground(ButtonBase element, Brush indicatorBackground)
	{
		element.SetValue(IndicatorBackgroundProperty, indicatorBackground);
	}

	public static bool GetIsIndicatorVisible(ButtonBase element)
	{
		return (bool)element.GetValue(IsIndicatorVisibleProperty);
	}

	public static void SetIsIndicatorVisible(ButtonBase element, bool isIndicatorVisible)
	{
		element.SetValue(IsIndicatorVisibleProperty, isIndicatorVisible);
	}

	public static double GetOpacity(ButtonBase element)
	{
		return (double)element.GetValue(OpacityProperty);
	}

	public static void SetOpacity(ButtonBase element, double opacity)
	{
		element.SetValue(OpacityProperty, opacity);
	}
}
