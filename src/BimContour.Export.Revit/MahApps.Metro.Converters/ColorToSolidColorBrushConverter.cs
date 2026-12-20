using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(Color), typeof(SolidColorBrush))]
internal class ColorToSolidColorBrushConverter : IValueConverter
{
	private static ColorToSolidColorBrushConverter defaultInstance;

	public static ColorToSolidColorBrushConverter DefaultInstance => defaultInstance ?? (defaultInstance = new ColorToSolidColorBrushConverter());

	public SolidColorBrush FallbackBrush { get; set; }

	public Color? FallbackColor { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Color color)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color);
			solidColorBrush.Freeze();
			return solidColorBrush;
		}
		return FallbackBrush;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value is SolidColorBrush solidColorBrush) ? new Color?(solidColorBrush.Color) : FallbackColor;
	}
}
