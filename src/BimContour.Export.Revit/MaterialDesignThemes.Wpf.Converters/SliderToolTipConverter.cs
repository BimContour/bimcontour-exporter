using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class SliderToolTipConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type? targetType, object? parameter, CultureInfo? culture)
	{
		if (values != null && values.Length >= 2 && values[1] is string text && !string.IsNullOrEmpty(text))
		{
			try
			{
				return string.Format(culture, text, values[0]);
			}
			catch (FormatException)
			{
			}
		}
		if (values != null && values.Length >= 1 && (object)targetType != null)
		{
			return System.Convert.ChangeType(values[0], targetType, culture);
		}
		return DependencyProperty.UnsetValue;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
