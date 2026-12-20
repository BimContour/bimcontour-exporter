using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Converters;

internal class OutlinedStyleFloatingHintBackgroundConverter : IMultiValueConverter
{
	public object? Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
	{
		if (values != null && values.Length == 2 && values[0] is Brush brush && values[1] is Brush result)
		{
			if (!object.Equals(HintAssist.DefaultBackground, brush))
			{
				return brush;
			}
			return result;
		}
		return Binding.DoNothing;
	}

	public object[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
