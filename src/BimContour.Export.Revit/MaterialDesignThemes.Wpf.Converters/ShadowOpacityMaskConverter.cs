using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ShadowOpacityMaskConverter : IMultiValueConverter
{
	public object? Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values != null && values.Length >= 3)
		{
			double? num = GetValidSize(values[0]);
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				num = GetValidSize(values[1]);
				if (num.HasValue)
				{
					double valueOrDefault2 = num.GetValueOrDefault();
					DropShadowEffect dropShadowEffect = GetDropShadow(values[2]);
					if (dropShadowEffect != null)
					{
						double blurRadius = dropShadowEffect.BlurRadius;
						Rect rect = new Rect(0.0 - blurRadius, 0.0 - blurRadius, valueOrDefault + blurRadius + blurRadius, valueOrDefault2 + blurRadius + blurRadius);
						DrawingBrush drawingBrush = new DrawingBrush(new GeometryDrawing(Brushes.White, null, new RectangleGeometry(rect)));
						drawingBrush.Stretch = Stretch.None;
						drawingBrush.TileMode = TileMode.None;
						drawingBrush.Viewport = rect;
						drawingBrush.ViewportUnits = BrushMappingMode.Absolute;
						drawingBrush.Viewbox = rect;
						drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
						drawingBrush.Freeze();
						return drawingBrush;
					}
				}
			}
		}
		return null;
		static DropShadowEffect? GetDropShadow(object? value)
		{
			if (value is Elevation)
			{
				return ElevationAssist.GetDropShadow((Elevation)value);
			}
			return null;
		}
		static double? GetValidSize(object? value)
		{
			if (!(value is double num2) || double.IsNaN(num2) || double.IsInfinity(num2))
			{
				return null;
			}
			return num2;
		}
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
