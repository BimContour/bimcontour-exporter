using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(double), typeof(GridLength))]
internal sealed class PercentageToGridLengthConverter : IValueConverter
{
	public static PercentageToGridLengthConverter Default { get; }

	static PercentageToGridLengthConverter()
	{
		Default = new PercentageToGridLengthConverter();
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double num)
		{
			if (parameter as string == bool.TrueString)
			{
				num = 1.0 - num;
			}
			return new GridLength(num, GridUnitType.Star);
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
