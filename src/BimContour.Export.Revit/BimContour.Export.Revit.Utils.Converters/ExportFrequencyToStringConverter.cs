using System;
using System.Globalization;
using System.Windows.Data;
using BimContour.Export.Revit.Enums.Autoexport;

namespace BimContour.Export.Revit.Utils.Converters;

public class ExportFrequencyToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ExportFrequency exportFrequency)
		{
			return exportFrequency switch
			{
				ExportFrequency.Daily => (object)"Каждый день", 
				ExportFrequency.Weekly => "Каждую неделю", 
				ExportFrequency.Monthly => "Каждый месяц", 
				_ => exportFrequency.ToString(), 
			};
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
