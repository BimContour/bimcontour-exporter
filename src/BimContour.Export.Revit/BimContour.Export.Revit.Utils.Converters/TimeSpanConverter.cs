using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BimContour.Export.Revit.Utils.Converters;

public class TimeSpanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TimeSpan timeSpan)
		{
			return timeSpan.ToString("hh\\:mm");
		}
		return "00:00";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string input && TimeSpan.TryParseExact(input, "hh\\:mm", CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return DependencyProperty.UnsetValue;
	}
}
