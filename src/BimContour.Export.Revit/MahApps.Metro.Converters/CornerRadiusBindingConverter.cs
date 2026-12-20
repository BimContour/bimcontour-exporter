using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(CornerRadius), typeof(CornerRadius), ParameterType = typeof(RadiusType))]
internal class CornerRadiusBindingConverter : IValueConverter
{
	public RadiusType IgnoreRadius { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CornerRadius cornerRadius)
		{
			RadiusType radiusType = IgnoreRadius;
			if (parameter is RadiusType radiusType2)
			{
				radiusType = radiusType2;
			}
			return radiusType switch
			{
				RadiusType.Left => (object)new CornerRadius(0.0, cornerRadius.TopRight, cornerRadius.BottomRight, 0.0), 
				RadiusType.Top => new CornerRadius(0.0, 0.0, cornerRadius.BottomRight, cornerRadius.BottomLeft), 
				RadiusType.Right => new CornerRadius(cornerRadius.TopLeft, 0.0, 0.0, cornerRadius.BottomLeft), 
				RadiusType.Bottom => new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0.0, 0.0), 
				RadiusType.TopLeft => new CornerRadius(0.0, cornerRadius.TopRight, cornerRadius.BottomRight, cornerRadius.BottomLeft), 
				RadiusType.TopRight => new CornerRadius(cornerRadius.TopLeft, 0.0, cornerRadius.BottomRight, cornerRadius.BottomLeft), 
				RadiusType.BottomRight => new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0.0, cornerRadius.BottomLeft), 
				RadiusType.BottomLeft => new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, cornerRadius.BottomRight, 0.0), 
				_ => cornerRadius, 
			};
		}
		return default(CornerRadius);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
