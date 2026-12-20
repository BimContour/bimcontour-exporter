using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class OutlinedDateTimePickerActiveBorderThicknessConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length == 2 && values[0] is Thickness thickness && values[1] is Thickness thickness2)
		{
			return new Thickness(thickness.Left - thickness2.Left, thickness.Top - thickness2.Top, thickness.Right - thickness2.Right, thickness.Bottom - thickness2.Bottom);
		}
		return default(Thickness);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
