using System;
using System.Globalization;
using System.Windows.Markup;

namespace MahApps.Metro.Converters;

[MarkupExtensionReturnType(typeof(MathAddConverter))]
internal sealed class MathAddConverter : MarkupMultiConverter
{
	private static readonly MathConverter MathConverter = new MathConverter
	{
		Operation = MathOperation.Add
	};

	public override object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return MathConverter.Convert(values, targetType, parameter, culture);
	}

	public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return MathConverter.Convert(value, targetType, parameter, culture);
	}

	public override object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return MathConverter.ConvertBack(value, targetTypes, parameter, culture);
	}

	public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return MathConverter.ConvertBack(value, targetType, parameter, culture);
	}
}
