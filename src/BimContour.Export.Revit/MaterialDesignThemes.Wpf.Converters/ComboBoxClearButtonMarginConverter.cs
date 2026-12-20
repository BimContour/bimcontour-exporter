using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ComboBoxClearButtonMarginConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Thickness thickness = (Thickness)values[0];
		Thickness thickness2 = (Thickness)values[1];
		double top = ((Thickness)values[2]).Top;
		return new Thickness(thickness2.Left, thickness2.Top + thickness.Top + top, thickness2.Right + thickness.Right + 8.0 + 2.0, thickness2.Bottom + thickness.Bottom);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
