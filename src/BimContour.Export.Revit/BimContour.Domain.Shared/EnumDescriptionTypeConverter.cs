using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace BimContour.Domain.Shared;

internal class EnumDescriptionTypeConverter : EnumConverter
{
	public EnumDescriptionTypeConverter(Type type)
		: base(type)
	{
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			if (value != null)
			{
				FieldInfo field = value.GetType().GetField(value.ToString());
				if (field != null)
				{
					LocalizedDescriptionAttribute[] array = (LocalizedDescriptionAttribute[])field.GetCustomAttributes(typeof(LocalizedDescriptionAttribute), inherit: false);
					return (array.Length != 0 && !string.IsNullOrEmpty(array[0].Description)) ? array[0].Description : value.ToString();
				}
			}
			return string.Empty;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
