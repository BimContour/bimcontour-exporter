using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf.Converters;

internal class BrushRoundConverter : IValueConverter
{
	public Brush? HighValue { get; set; } = Brushes.White;

	public Brush? LowValue { get; set; } = Brushes.Black;

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (!(value is SolidColorBrush solidColorBrush))
		{
			return null;
		}
		if (!solidColorBrush.Color.IsLightColor())
		{
			return LowValue;
		}
		return HighValue;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
