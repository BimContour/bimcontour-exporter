using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(Thickness), typeof(double), ParameterType = typeof(ThicknessSideType))]
internal class ThicknessToDoubleConverter : IValueConverter
{
	public ThicknessSideType TakeThicknessSide { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Thickness thickness)
		{
			ThicknessSideType thicknessSideType = TakeThicknessSide;
			if (parameter is ThicknessSideType thicknessSideType2)
			{
				thicknessSideType = thicknessSideType2;
			}
			return thicknessSideType switch
			{
				ThicknessSideType.Left => (object)thickness.Left, 
				ThicknessSideType.Top => thickness.Top, 
				ThicknessSideType.Right => thickness.Right, 
				ThicknessSideType.Bottom => thickness.Bottom, 
				_ => 0.0, 
			};
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
