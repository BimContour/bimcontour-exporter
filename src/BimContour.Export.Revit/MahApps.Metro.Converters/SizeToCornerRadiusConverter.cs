using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(double), typeof(CornerRadius))]
[MarkupExtensionReturnType(typeof(SizeToCornerRadiusConverter))]
internal class SizeToCornerRadiusConverter : MarkupConverter
{
	protected override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value is double num) ? new CornerRadius(num / 2.0) : default(CornerRadius);
	}

	protected override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
