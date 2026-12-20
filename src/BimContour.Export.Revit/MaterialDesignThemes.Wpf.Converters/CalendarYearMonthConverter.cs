using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf.Converters;

internal sealed class CalendarYearMonthConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		long num = long.MaxValue;
		foreach (object item in values ?? Enumerable.Empty<object>())
		{
			if (item is DateTime dateTime)
			{
				num = dateTime.Ticks;
			}
			else if (item is XmlLanguage xmlLanguage)
			{
				culture = xmlLanguage.GetSpecificCulture();
			}
		}
		if (num == long.MaxValue)
		{
			return null;
		}
		try
		{
			return new DateTime(num).ToString(CalendarFormatInfo.FromCultureInfo(culture).YearMonthPattern, culture);
		}
		catch (ArgumentOutOfRangeException)
		{
			return new DateTime(num).ToString("Y", CultureInfo.InvariantCulture);
		}
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
