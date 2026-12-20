using System.ComponentModel;
using System.Globalization;

namespace System.Linq.Dynamic.Core.TypeConverters;

internal class CustomDateTimeConverter : DateTimeOffsetConverter
{
	public override object? ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return (base.ConvertFrom(context, culture, value) as DateTimeOffset?)?.UtcDateTime;
	}
}
