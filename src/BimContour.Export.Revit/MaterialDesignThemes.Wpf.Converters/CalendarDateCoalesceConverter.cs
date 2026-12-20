using System;
using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class CalendarDateCoalesceConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values == null || values.Length != 2)
		{
			throw new ArgumentException("Must specify two values", "values");
		}
		if (!(values[0] is DateTime))
		{
			throw new ArgumentException("First value should be a DateTime", "values");
		}
		if (values[1] != null && !(values[1] is DateTime))
		{
			throw new ArgumentException("Second value should be null or a DateTime", "values");
		}
		DateTime? dateTime = (DateTime?)values[1];
		if (!dateTime.HasValue)
		{
			return values[0];
		}
		return dateTime.GetValueOrDefault();
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		return null;
	}
}
