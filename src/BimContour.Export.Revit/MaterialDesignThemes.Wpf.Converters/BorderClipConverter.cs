using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class BorderClipConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length > 1 && values[0] is double num && values[1] is double num2)
		{
			if (num < 1.0 || num2 < 1.0)
			{
				return Geometry.Empty;
			}
			CornerRadius cornerRadius = default;
			Thickness borderThickness = default;
			if (values.Length > 2 && values[2] is CornerRadius cornerRadius2)
			{
				cornerRadius = cornerRadius2;
				if (values.Length > 3 && values[3] is Thickness thickness)
				{
					borderThickness = thickness;
				}
			}
			Geometry roundRectangle = GetRoundRectangle(new Rect(0.0, 0.0, num, num2), borderThickness, cornerRadius);
			roundRectangle.Freeze();
			return roundRectangle;
		}
		return DependencyProperty.UnsetValue;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private static Geometry GetRoundRectangle(Rect baseRect, Thickness borderThickness, CornerRadius cornerRadius)
	{
		if (cornerRadius.TopLeft < double.Epsilon)
		{
			cornerRadius.TopLeft = 0.0;
		}
		if (cornerRadius.TopRight < double.Epsilon)
		{
			cornerRadius.TopRight = 0.0;
		}
		if (cornerRadius.BottomLeft < double.Epsilon)
		{
			cornerRadius.BottomLeft = 0.0;
		}
		if (cornerRadius.BottomRight < double.Epsilon)
		{
			cornerRadius.BottomRight = 0.0;
		}
		double num = borderThickness.Left * 0.5;
		if (num < double.Epsilon)
		{
			num = 0.0;
		}
		double num2 = borderThickness.Top * 0.5;
		if (num2 < double.Epsilon)
		{
			num2 = 0.0;
		}
		double num3 = borderThickness.Right * 0.5;
		if (num3 < double.Epsilon)
		{
			num3 = 0.0;
		}
		double num4 = borderThickness.Bottom * 0.5;
		if (num4 < double.Epsilon)
		{
			num4 = 0.0;
		}
		Rect rect = new Rect(baseRect.Location.X, baseRect.Location.Y, Math.Max(0.0, cornerRadius.TopLeft - num), Math.Max(0.0, cornerRadius.TopLeft - num3));
		Rect rect2 = new Rect(baseRect.Location.X + baseRect.Width - cornerRadius.TopRight + num3, baseRect.Location.Y, Math.Max(0.0, cornerRadius.TopRight - num3), Math.Max(0.0, cornerRadius.TopRight - num2));
		Rect rect3 = new Rect(baseRect.Location.X + baseRect.Width - cornerRadius.BottomRight + num3, baseRect.Location.Y + baseRect.Height - cornerRadius.BottomRight + num4, Math.Max(0.0, cornerRadius.BottomRight - num3), Math.Max(0.0, cornerRadius.BottomRight - num4));
		Rect rect4 = new Rect(baseRect.Location.X, baseRect.Location.Y + baseRect.Height - cornerRadius.BottomLeft + num4, Math.Max(0.0, cornerRadius.BottomLeft - num), Math.Max(0.0, cornerRadius.BottomLeft - num4));
		if (rect.Right > rect2.Left)
		{
			double num5 = rect.Width / (rect.Width + rect2.Width) * baseRect.Width;
			rect = new Rect(rect.Location.X, rect.Location.Y, num5, rect.Height);
			rect2 = new Rect(baseRect.Left + num5, rect2.Location.Y, Math.Max(0.0, baseRect.Width - num5), rect2.Height);
		}
		if (rect2.Bottom > rect3.Top)
		{
			double num6 = rect2.Height / (rect2.Height + rect3.Height) * baseRect.Height;
			rect2 = new Rect(rect2.Location.X, rect2.Location.Y, rect2.Width, num6);
			rect3 = new Rect(rect3.Location.X, baseRect.Top + num6, rect3.Width, Math.Max(0.0, baseRect.Height - num6));
		}
		if (rect3.Left < rect4.Right)
		{
			double num7 = rect4.Width / (rect4.Width + rect3.Width) * baseRect.Width;
			rect4 = new Rect(rect4.Location.X, rect4.Location.Y, num7, rect4.Height);
			rect3 = new Rect(baseRect.Left + num7, rect3.Location.Y, Math.Max(0.0, baseRect.Width - num7), rect3.Height);
		}
		if (rect4.Top < rect.Bottom)
		{
			double num8 = rect.Height / (rect.Height + rect4.Height) * baseRect.Height;
			rect = new Rect(rect.Location.X, rect.Location.Y, rect.Width, num8);
			rect4 = new Rect(rect4.Location.X, baseRect.Top + num8, rect4.Width, Math.Max(0.0, baseRect.Height - num8));
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using StreamGeometryContext streamGeometryContext = streamGeometry.Open();
		streamGeometryContext.BeginFigure(rect.BottomLeft, isFilled: true, isClosed: true);
		streamGeometryContext.ArcTo(rect.TopRight, rect.Size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.LineTo(rect2.TopLeft, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.ArcTo(rect2.BottomRight, rect2.Size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.LineTo(rect3.TopRight, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.ArcTo(rect3.BottomLeft, rect3.Size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.LineTo(rect4.BottomRight, isStroked: true, isSmoothJoin: true);
		streamGeometryContext.ArcTo(rect4.TopLeft, rect4.Size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: true);
		return streamGeometry;
	}
}
