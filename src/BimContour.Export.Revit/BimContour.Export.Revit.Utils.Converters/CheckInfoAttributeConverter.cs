using System;
using System.Globalization;
using System.Windows.Data;
using BimContour.Export.Revit.Models.CheckInfo;

namespace BimContour.Export.Revit.Utils.Converters;

public class CheckInfoAttributeConverter : IValueConverter
{
	public static readonly CheckInfoAttributeConverter Instance = new CheckInfoAttributeConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CheckInfoRow checkInfoRow && parameter is string key && checkInfoRow.AttributeValues != null && checkInfoRow.AttributeValues.TryGetValue(key, out var value2))
		{
			return value2;
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
