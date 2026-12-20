using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class SnackbarActionButtonPlacementModeConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		SnackbarActionButtonPlacementMode snackbarActionButtonPlacementMode = (SnackbarActionButtonPlacementMode)values[0];
		double num = (double)values[1];
		double num2 = (double)values[2];
		return snackbarActionButtonPlacementMode switch
		{
			SnackbarActionButtonPlacementMode.Auto => (!(num2 <= num)) ? Dock.Bottom : Dock.Right, 
			SnackbarActionButtonPlacementMode.Inline => Dock.Right, 
			SnackbarActionButtonPlacementMode.SeparateLine => Dock.Bottom, 
			_ => Dock.Right, 
		};
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new InvalidOperationException();
	}
}
