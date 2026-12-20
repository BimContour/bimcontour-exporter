#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Converters;

[MarkupExtensionReturnType(typeof(ColorToNameConverter))]
[ValueConversion(typeof(Color?), typeof(string))]
internal class ColorToNameConverter : MarkupMultiConverter
{
	public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ColorHelper.GetColorName(value as Color?, parameter as Dictionary<Color?, string>);
	}

	public override object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Color? color = values?.FirstOrDefault((object x) => x?.GetType() == typeof(Color)) as Color?;
		Dictionary<Color?, string> colorNamesDictionary = values?.FirstOrDefault((object x) => x?.GetType() == typeof(Dictionary<Color?, string>)) as Dictionary<Color?, string>;
		return ColorHelper.GetColorName(color, colorNamesDictionary);
	}

	public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string colorName)
		{
			Color? color = ColorHelper.ColorFromString(colorName, parameter as Dictionary<Color?, string>);
			if (!color.HasValue)
			{
				return Binding.DoNothing;
			}
			return color.GetValueOrDefault();
		}
		Trace.TraceError($"Unable to convert the provided value '{value}' to System.Windows.Media.Color");
		return Binding.DoNothing;
	}

	public override object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
