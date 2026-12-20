using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class RemoveAlphaBrushConverter : IValueConverter, IMultiValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is SolidColorBrush solidColorBrush))
		{
			return Binding.DoNothing;
		}
		return new SolidColorBrush(RgbaToRgb(solidColorBrush.Color, parameter));
	}

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(values[0] is SolidColorBrush solidColorBrush))
		{
			return Binding.DoNothing;
		}
		return new SolidColorBrush(RgbaToRgb(solidColorBrush.Color, values[1]));
	}

	private static Color RgbaToRgb(Color rgba, object background)
	{
		Color color2;
		if (background is Color color)
		{
			color2 = color;
		}
		else
		{
			color2 = ((!(background is SolidColorBrush solidColorBrush)) ? Colors.White : solidColorBrush.Color);
		}
		Color color3 = color2;
		double num = (double)(int)rgba.A / 255.0;
		double num2 = 1.0 - num;
		return Color.FromRgb((byte)(num * (double)(int)rgba.R + num2 * (double)(int)color3.R), (byte)(num * (double)(int)rgba.G + num2 * (double)(int)color3.G), (byte)(num * (double)(int)rgba.B + num2 * (double)(int)color3.B));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
