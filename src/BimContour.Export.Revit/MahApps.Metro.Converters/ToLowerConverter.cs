using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace MahApps.Metro.Converters;

[MarkupExtensionReturnType(typeof(ToLowerConverter))]
internal class ToLowerConverter : MarkupConverter
{
	private static ToLowerConverter _instance;

	static ToLowerConverter()
	{
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return _instance ?? (_instance = new ToLowerConverter());
	}

	protected override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text))
		{
			return value;
		}
		return text.ToLower(culture);
	}

	protected override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
