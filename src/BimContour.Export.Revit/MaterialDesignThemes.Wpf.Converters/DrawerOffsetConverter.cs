using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class DrawerOffsetConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (value as double?).GetValueOrDefault();
		if (double.IsInfinity(num) || double.IsNaN(num))
		{
			num = 0.0;
		}
		return ((parameter is Dock) ? ((Dock)parameter) : Dock.Left) switch
		{
			Dock.Top => (object)new Thickness(0.0, 0.0 - num, 0.0, 0.0), 
			Dock.Bottom => new Thickness(0.0, 0.0, 0.0, 0.0 - num), 
			Dock.Right => new Thickness(0.0, 0.0, 0.0 - num, 0.0), 
			_ => new Thickness(0.0 - num, 0.0, 0.0, 0.0), 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
