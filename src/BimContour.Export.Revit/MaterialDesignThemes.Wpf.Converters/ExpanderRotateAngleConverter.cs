using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ExpanderRotateAngleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double result = 1.0;
		if (parameter != null)
		{
			if (!double.TryParse(parameter.ToString(), out result))
			{
				result = 1.0;
			}
		}
		if (!(value is ExpandDirection expandDirection))
		{
			goto IL_005d;
		}
		double num;
		if (expandDirection != ExpandDirection.Left)
		{
			if (expandDirection != ExpandDirection.Right)
			{
				goto IL_005d;
			}
			num = -90.0 * result;
		}
		else
		{
			num = 90.0 * result;
		}
		goto IL_0067;
		IL_0067:
		return num;
		IL_005d:
		num = 0.0;
		goto IL_0067;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
