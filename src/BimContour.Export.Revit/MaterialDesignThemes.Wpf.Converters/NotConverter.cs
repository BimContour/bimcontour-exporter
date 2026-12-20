using System;
using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class NotConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return (!(value as bool?)) ?? (!bool.Parse(value.ToString() ?? bool.TrueString));
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return (!(value as bool?)) ?? (!bool.Parse(value.ToString() ?? bool.TrueString));
	}
}
