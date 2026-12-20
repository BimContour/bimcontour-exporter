using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class RangeLengthConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values.Length != 4 || values.Any((object v) => v == null))
		{
			return Binding.DoNothing;
		}
		if (!double.TryParse(values[0].ToString(), out var result) || !double.TryParse(values[1].ToString(), out var result2) || !double.TryParse(values[2].ToString(), out var result3) || !double.TryParse(values[3].ToString(), out var result4))
		{
			return Binding.DoNothing;
		}
		double num = (result3 - result) / (result2 - result) * result4;
		return (num > result4) ? result4 : num;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
