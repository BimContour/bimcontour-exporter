using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class FloatingHintTransformConverter : IMultiValueConverter
{
	public bool ApplyScaleTransform { get; set; } = true;

	public bool ApplyTranslateTransform { get; set; } = true;

	public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values == null || values.Length != 5 || values.Any((object v) => v == null) || !double.TryParse(values[0].ToString(), out var result) || !double.TryParse(values[1].ToString(), out var result2) || !double.TryParse(values[2].ToString(), out var result3) || !(values[3] is Point point) || !double.TryParse(values[4].ToString(), out var result4))
		{
			return Transform.Identity;
		}
		double num = result3 + (result2 - result3) * result;
		TransformGroup transformGroup = new TransformGroup();
		if (ApplyScaleTransform)
		{
			transformGroup.Children.Add(new ScaleTransform
			{
				ScaleX = num,
				ScaleY = num
			});
		}
		if (ApplyTranslateTransform)
		{
			transformGroup.Children.Add(new TranslateTransform
			{
				X = result * point.X,
				Y = Math.Min(result4, result * point.Y)
			});
		}
		return transformGroup;
	}

	public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
