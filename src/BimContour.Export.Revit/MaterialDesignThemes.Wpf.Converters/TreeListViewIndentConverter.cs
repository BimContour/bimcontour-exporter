using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class TreeListViewIndentConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values != null && values.Length == 2 && values[0] is double num && values[1] is int num2)
		{
			return new Thickness(num * (double)num2, 0.0, 0.0, 0.0);
		}
		return Binding.DoNothing;
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
