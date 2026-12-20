using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf;

internal class VerticalAlignmentConverter : IValueConverter
{
	public VerticalAlignment StretchReplacement { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is VerticalAlignment) || (VerticalAlignment)value != VerticalAlignment.Stretch)
		{
			return value;
		}
		return StretchReplacement;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
