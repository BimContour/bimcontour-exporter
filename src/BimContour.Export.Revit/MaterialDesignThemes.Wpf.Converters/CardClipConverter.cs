using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

[Obsolete("This will be removed in the 5.0 release as it is no longer used")]
internal class CardClipConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values == null || values.Length != 2 || !(values[0] is Size) || !(values[1] is Thickness))
		{
			return Binding.DoNothing;
		}
		Size size = (Size)values[0];
		Point point = new Point(Math.Max(0.0, size.Width), Math.Max(0.0, size.Height));
		Thickness thickness = (Thickness)values[1];
		point.Offset(thickness.Left + thickness.Right, thickness.Top + thickness.Bottom);
		return new Rect(default, new Point(point.X, point.Y));
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		return null;
	}
}
