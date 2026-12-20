using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class BrushToRadialGradientBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is SolidColorBrush solidColorBrush))
		{
			return Binding.DoNothing;
		}
		return new RadialGradientBrush(solidColorBrush.Color, Colors.Transparent)
		{
			Center = new Point(0.5, 0.5),
			GradientOrigin = new Point(0.5, 0.5),
			RadiusX = 0.75,
			RadiusY = 0.75,
			Opacity = 0.39
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
