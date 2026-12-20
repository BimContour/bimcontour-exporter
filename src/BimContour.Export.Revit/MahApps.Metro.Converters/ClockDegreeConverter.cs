using System;
using System.Globalization;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(double), typeof(double))]
internal class ClockDegreeConverter : IValueConverter
{
	public double TotalParts { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 0;
		}
		if (value is DateTime dateTime)
		{
			return (string)parameter switch
			{
				"h" => (object)(30.0 * dateTime.TimeOfDay.TotalHours), 
				"m" => 6.0 * dateTime.TimeOfDay.TotalMinutes, 
				"s" => 6.0 * (double)dateTime.TimeOfDay.Seconds, 
				_ => throw new ArgumentException("must be \"h\", \"m\", or \"s", "parameter"), 
			};
		}
		if (value is int)
		{
			return 360.0 / TotalParts * (double)(int)value;
		}
		return 360.0 / TotalParts * (double)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new InvalidOperationException();
	}
}
