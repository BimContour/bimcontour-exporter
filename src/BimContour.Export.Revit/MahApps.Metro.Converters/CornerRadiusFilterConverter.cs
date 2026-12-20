using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

internal class CornerRadiusFilterConverter : IValueConverter
{
	public RadiusType Filter { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CornerRadius cornerRadius)
		{
			RadiusType radiusType = Filter;
			if (parameter is RadiusType radiusType2)
			{
				radiusType = radiusType2;
			}
			return radiusType switch
			{
				RadiusType.Left => (object)new CornerRadius(cornerRadius.TopLeft, 0.0, 0.0, cornerRadius.BottomLeft), 
				RadiusType.Top => new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0.0, 0.0), 
				RadiusType.Right => new CornerRadius(0.0, cornerRadius.TopRight, cornerRadius.BottomRight, 0.0), 
				RadiusType.Bottom => new CornerRadius(0.0, 0.0, cornerRadius.BottomRight, cornerRadius.BottomLeft), 
				RadiusType.TopLeft => cornerRadius.TopLeft, 
				RadiusType.TopRight => cornerRadius.TopRight, 
				RadiusType.BottomRight => cornerRadius.BottomRight, 
				RadiusType.BottomLeft => cornerRadius.BottomLeft, 
				_ => cornerRadius, 
			};
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}
