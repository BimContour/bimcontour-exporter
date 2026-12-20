using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(object), typeof(object))]
internal sealed class HamburgerMenuItemAccessibleConverter : IMultiValueConverter
{
	internal static HamburgerMenuItemAccessibleConverter Default { get; } = new HamburgerMenuItemAccessibleConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null)
		{
			return Binding.DoNothing;
		}
		string text = values.ElementAtOrDefault(1) as string;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		string text2 = values.ElementAtOrDefault(0) as string;
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return Binding.DoNothing;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return targetTypes.Select((Type t) => Binding.DoNothing).ToArray();
	}
}
