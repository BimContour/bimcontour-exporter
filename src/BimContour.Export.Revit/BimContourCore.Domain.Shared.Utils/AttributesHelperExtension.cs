using System;
using System.ComponentModel;

namespace BimContourCore.Domain.Shared.Utils;

internal static class AttributesHelperExtension
{
	public static string ToDesc(this Enum value)
	{
		DescriptionAttribute[] array = (DescriptionAttribute[])value.GetType().GetField(value.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
		return (array.Length != 0) ? array[0].Description : value.ToString();
	}
}
