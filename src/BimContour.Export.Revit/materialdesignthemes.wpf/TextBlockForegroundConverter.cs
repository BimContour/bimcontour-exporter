using System;
using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf;

// Reconstruction bridge between decompiled BAML and the nested converter metadata.
internal sealed class TextBlockForegroundConverter : IMultiValueConverter
{
	public static TextBlockForegroundConverter Instance { get; } = new TextBlockForegroundConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return RatingBar.TextBlockForegroundConverter.Instance.Convert(values, targetType, parameter, culture);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return RatingBar.TextBlockForegroundConverter.Instance.ConvertBack(value, targetTypes, parameter, culture);
	}
}

// The following two converters are nested in RatingBar in the binary as well;
// BAML refers to them as top-level x:Static types.
internal sealed class PreviewIndicatorTransformXConverter : IMultiValueConverter
{
	public static PreviewIndicatorTransformXConverter Instance { get; } = new PreviewIndicatorTransformXConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return RatingBar.PreviewIndicatorTransformXConverter.Instance.Convert(values, targetType, parameter, culture);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return RatingBar.PreviewIndicatorTransformXConverter.Instance.ConvertBack(value, targetTypes, parameter, culture);
	}
}

internal sealed class PreviewIndicatorTransformYConverter : IMultiValueConverter
{
	public static PreviewIndicatorTransformYConverter Instance { get; } = new PreviewIndicatorTransformYConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return RatingBar.PreviewIndicatorTransformYConverter.Instance.Convert(values, targetType, parameter, culture);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return RatingBar.PreviewIndicatorTransformYConverter.Instance.ConvertBack(value, targetTypes, parameter, culture);
	}
}
