using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class FloatingHintOffsetCalculationConverter : IMultiValueConverter
{
	public object Convert(object?[] values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values.Length > 3 && values[3] is Point point && IsType<Point>(targetType) && point != HintAssist.DefaultFloatingOffset)
		{
			return point;
		}
		FontFamily fontFamily = (FontFamily)values[0];
		double num = (double)values[1];
		double num2 = (double)values[2];
		double num3 = fontFamily.LineSpacing * num * num2;
		double num4 = num3;
		if (values.Length == 7 && values[4] is double num5 && values[5] is Thickness thickness)
		{
			object obj = values[6];
			if (obj is VerticalAlignment)
			{
				switch ((VerticalAlignment)obj)
				{
				case VerticalAlignment.Top:
				case VerticalAlignment.Stretch:
					num4 = num3 / 2.0 + thickness.Top;
					break;
				case VerticalAlignment.Center:
					num4 = num3 / 2.0 + (num5 - thickness.Top) / 2.0;
					break;
				case VerticalAlignment.Bottom:
					num4 = num3 / 2.0 + num5 - thickness.Top - thickness.Bottom;
					break;
				}
			}
		}
		if (IsType<Point>(targetType))
		{
			return new Point(0.0, 0.0 - num4);
		}
		if (IsType<Thickness>(targetType))
		{
			return new Thickness(0.0, num4, 0.0, 0.0);
		}
		throw new NotSupportedException(targetType.FullName);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}

	private bool IsType<T>(Type type)
	{
		return type == typeof(T);
	}
}
