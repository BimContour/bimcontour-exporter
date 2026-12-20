using System;
using System.ComponentModel;
using System.Globalization;

namespace MaterialDesignThemes.Wpf.Converters;

internal class SnackbarMessageTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
	{
		if (!(sourceType == typeof(string)))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
	{
		if (value is string content)
		{
			return new SnackbarMessage
			{
				Content = content
			};
		}
		return base.ConvertFrom(context, culture, value);
	}
}
