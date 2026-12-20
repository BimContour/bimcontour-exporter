using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BimContour.Export.Revit.Utils.Converters;

public class TypeToVisibilityConverter : IValueConverter
{
	public Type TargetType { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return Visibility.Collapsed;
		}
		return (!(value.GetType() == TargetType)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
