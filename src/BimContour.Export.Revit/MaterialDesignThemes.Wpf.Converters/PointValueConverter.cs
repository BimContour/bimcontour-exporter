using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class PointValueConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values != null && values.Length == 2 && values[0] != null && values[1] != null && double.TryParse(values[0].ToString(), out var result) && double.TryParse(values[1].ToString(), out var result2))
		{
			return new Point(result, result2);
		}
		return default(Point);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		if (value is Point point)
		{
			return new object[2] { point.X, point.Y };
		}
		return new object[0];
	}
}
