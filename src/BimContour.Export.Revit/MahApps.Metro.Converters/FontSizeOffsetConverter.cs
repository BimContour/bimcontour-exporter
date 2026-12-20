using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

internal class FontSizeOffsetConverter : IValueConverter
{
	private static FontSizeOffsetConverter _instance;

	public static FontSizeOffsetConverter Instance => _instance ?? (_instance = new FontSizeOffsetConverter());

	static FontSizeOffsetConverter()
	{
	}

	private FontSizeOffsetConverter()
	{
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double && parameter is double num)
		{
			double num2 = (double)value;
			return Math.Round(num2 + num);
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
