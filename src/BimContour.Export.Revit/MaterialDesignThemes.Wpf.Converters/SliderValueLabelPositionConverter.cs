using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

[ValueConversion(typeof(double), typeof(double), ParameterType = typeof(Orientation))]
internal class SliderValueLabelPositionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter is Orientation orientation && value is double num)
		{
			return orientation switch
			{
				Orientation.Horizontal => (0.0 - num) * 0.5 + 9.0, 
				Orientation.Vertical => 0.0 - num - 4.0, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
