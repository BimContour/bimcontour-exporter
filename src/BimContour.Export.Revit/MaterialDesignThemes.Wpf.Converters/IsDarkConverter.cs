using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf.Converters;

internal class IsDarkConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Color? color;
		if (value is SolidColorBrush solidColorBrush)
		{
			color = solidColorBrush.Color;
		}
		else
		{
			color = ((!(value is Color value2)) ? ((Color?)null) : new Color?(value2));
		}
		Color? color2 = color;
		if (color2.HasValue)
		{
			Color valueOrDefault = color2.GetValueOrDefault();
			return valueOrDefault.IsDarkColor();
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
