using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class GridLinesVisibilityBorderToThicknessConverter : IValueConverter
{
	private const double GridLinesThickness = 1.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is DataGridGridLinesVisibility dataGridGridLinesVisibility))
		{
			return Binding.DoNothing;
		}
		double num = (parameter as double?) ?? 1.0;
		return dataGridGridLinesVisibility switch
		{
			DataGridGridLinesVisibility.All => new Thickness(0.0, 0.0, num, num), 
			DataGridGridLinesVisibility.Horizontal => new Thickness(0.0, 0.0, 0.0, num), 
			DataGridGridLinesVisibility.Vertical => new Thickness(0.0, 0.0, num, 0.0), 
			DataGridGridLinesVisibility.None => new Thickness(0.0), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
