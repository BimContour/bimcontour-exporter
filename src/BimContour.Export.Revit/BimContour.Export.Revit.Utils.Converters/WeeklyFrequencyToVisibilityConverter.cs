using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using BimContour.Export.Revit.Enums.Autoexport;

namespace BimContour.Export.Revit.Utils.Converters;

public class WeeklyFrequencyToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ExportFrequency exportFrequency)
		{
			return (exportFrequency != ExportFrequency.Weekly) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
