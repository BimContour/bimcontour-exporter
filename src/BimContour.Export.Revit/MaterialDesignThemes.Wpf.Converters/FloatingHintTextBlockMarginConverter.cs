using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class FloatingHintTextBlockMarginConverter : IMultiValueConverter
{
	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		HorizontalAlignment restingAlignment;
		double desiredWidth;
		double availableWidth;
		double scale;
		double scaleMultiplier;
		if (values != null && values.Length == 7 && !values.Any((object v) => v == null) && values[0] is FloatingHintHorizontalAlignment floatingHintHorizontalAlignment)
		{
			object obj = values[1];
			if (obj is HorizontalAlignment)
			{
				restingAlignment = (HorizontalAlignment)obj;
				if (double.TryParse(values[2].ToString(), out desiredWidth) && double.TryParse(values[3].ToString(), out availableWidth) && double.TryParse(values[4].ToString(), out scale) && double.TryParse(values[5].ToString(), out var result) && double.TryParse(values[6].ToString(), out var result2))
				{
					scaleMultiplier = result2 + (result - result2) * scale;
					HorizontalAlignment horizontalAlignment = restingAlignment;
					if (scale != 0.0)
					{
						horizontalAlignment = floatingHintHorizontalAlignment switch
						{
							FloatingHintHorizontalAlignment.Inherit => restingAlignment, 
							FloatingHintHorizontalAlignment.Left => HorizontalAlignment.Left, 
							FloatingHintHorizontalAlignment.Center => HorizontalAlignment.Center, 
							FloatingHintHorizontalAlignment.Right => HorizontalAlignment.Right, 
							FloatingHintHorizontalAlignment.Stretch => HorizontalAlignment.Stretch, 
							_ => throw new ArgumentOutOfRangeException(), 
						};
					}
					return new Thickness(Math.Round(horizontalAlignment switch
					{
						HorizontalAlignment.Right => FloatRight(), 
						HorizontalAlignment.Center => FloatCenter(), 
						_ => FloatLeft(), 
					}), 0.0, 0.0, 0.0);
				}
			}
		}
		return Transform.Identity;
		double FloatCenter()
		{
			if (restingAlignment == HorizontalAlignment.Left || restingAlignment == HorizontalAlignment.Stretch)
			{
				return Math.Max(0.0, (availableWidth - desiredWidth * scaleMultiplier) / 2.0) * scale;
			}
			if (restingAlignment == HorizontalAlignment.Right)
			{
				double num = Math.Max(0.0, availableWidth - desiredWidth);
				double num2 = Math.Max(0.0, (availableWidth - desiredWidth) / 2.0);
				double num3 = num - num2;
				return num2 + num3 * (1.0 - scale);
			}
			return Math.Max(0.0, availableWidth - desiredWidth * scaleMultiplier) / 2.0;
		}
		double FloatLeft()
		{
			if (restingAlignment == HorizontalAlignment.Center)
			{
				double num = Math.Max(0.0, (availableWidth - desiredWidth) / 2.0);
				return num - num * scale;
			}
			if (restingAlignment == HorizontalAlignment.Right)
			{
				double num2 = Math.Max(0.0, availableWidth - desiredWidth);
				return num2 - num2 * scale;
			}
			return 0.0;
		}
		double FloatRight()
		{
			if (restingAlignment == HorizontalAlignment.Left || restingAlignment == HorizontalAlignment.Stretch)
			{
				return Math.Max(0.0, availableWidth - desiredWidth * scaleMultiplier) * scale;
			}
			if (restingAlignment == HorizontalAlignment.Center)
			{
				double num = Math.Max(0.0, (availableWidth - desiredWidth) / 2.0);
				double num2 = Math.Max(0.0, availableWidth - desiredWidth * scaleMultiplier) - num;
				return num + num2 * scale;
			}
			return Math.Max(0.0, availableWidth - desiredWidth * scaleMultiplier);
		}
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
