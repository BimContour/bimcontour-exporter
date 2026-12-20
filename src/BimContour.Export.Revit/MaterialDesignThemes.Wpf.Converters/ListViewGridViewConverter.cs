using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ListViewGridViewConverter : IValueConverter
{
	public object? DefaultValue { get; set; }

	public object? ViewValue { get; set; }

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is ListView listView)
		{
			if (listView.View == null)
			{
				return DefaultValue;
			}
			return ViewValue;
		}
		if (!(value is ViewBase))
		{
			return DefaultValue;
		}
		return ViewValue;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
