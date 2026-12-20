using System;
using System.Globalization;
using System.Windows.Data;

namespace BimContour.Export.Revit.Utils.Converters;

public class TruncateStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string name = (value as string) ?? value?.ToString() ?? string.Empty;
		int maxLength = 150;
		if (parameter != null && int.TryParse(parameter.ToString(), NumberStyles.Integer, culture, out var result))
		{
			maxLength = result;
		}
		return CompanyNameDisplay.Truncate(name, maxLength);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
