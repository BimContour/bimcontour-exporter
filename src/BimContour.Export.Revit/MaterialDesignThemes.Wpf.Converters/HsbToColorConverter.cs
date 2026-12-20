using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf.Converters;

internal class HsbToColorConverter : IValueConverter, IMultiValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Hsb hsv)
		{
			return new SolidColorBrush(hsv.ToColor());
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush solidColorBrush)
		{
			return solidColorBrush.Color.ToHsb();
		}
		return Binding.DoNothing;
	}

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		double hue = (double)values[0];
		double saturation = (double)values[1];
		double brightness = (double)values[2];
		return new SolidColorBrush(new Hsb(hue, saturation, brightness).ToColor());
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
