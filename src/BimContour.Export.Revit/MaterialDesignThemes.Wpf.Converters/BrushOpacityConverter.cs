using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class BrushOpacityConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush solidColorBrush)
		{
			double opacity = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(solidColorBrush.Color);
			solidColorBrush2.Opacity = opacity;
			solidColorBrush2.Freeze();
			return solidColorBrush2;
		}
		return null;
	}

	public object? ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
