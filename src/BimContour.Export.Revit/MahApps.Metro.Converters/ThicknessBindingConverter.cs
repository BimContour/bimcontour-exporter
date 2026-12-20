using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(Thickness), typeof(Thickness), ParameterType = typeof(ThicknessSideType))]
internal class ThicknessBindingConverter : IValueConverter
{
	public ThicknessSideType IgnoreThicknessSide { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Thickness thickness)
		{
			ThicknessSideType thicknessSideType = IgnoreThicknessSide;
			if (parameter is ThicknessSideType thicknessSideType2)
			{
				thicknessSideType = thicknessSideType2;
			}
			return thicknessSideType switch
			{
				ThicknessSideType.Left => (object)new Thickness(0.0, thickness.Top, thickness.Right, thickness.Bottom), 
				ThicknessSideType.Top => new Thickness(thickness.Left, 0.0, thickness.Right, thickness.Bottom), 
				ThicknessSideType.Right => new Thickness(thickness.Left, thickness.Top, 0.0, thickness.Bottom), 
				ThicknessSideType.Bottom => new Thickness(thickness.Left, thickness.Top, thickness.Right, 0.0), 
				_ => thickness, 
			};
		}
		return default(Thickness);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
