using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BimContour.Export.Revit.Utils.Converters.Converters;

public class BoolToVisibilityHiddenConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (!(bool)value) ? Visibility.Hidden : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
