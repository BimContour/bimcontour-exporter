using System;
using System.Globalization;
using System.Windows.Data;

namespace BimContour.Export.Revit.Utils.Converters;

public class TokenMaskConverter : IValueConverter
{
	private const string Mask = "••••••••";

	private const string EmptyDisplay = "Не задан";

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string value2)
		{
			if (!string.IsNullOrEmpty(value2))
			{
				return "••••••••";
			}
			return "Не задан";
		}
		return "Не задан";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
