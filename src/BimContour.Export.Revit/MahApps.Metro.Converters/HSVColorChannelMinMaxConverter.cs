#define TRACE
using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(HSVColor), typeof(Color))]
internal sealed class HSVColorChannelMinMaxConverter : IValueConverter
{
	public static HSVColorChannelMinMaxConverter Default { get; }

	static HSVColorChannelMinMaxConverter()
	{
		Default = new HSVColorChannelMinMaxConverter();
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is HSVColor hSVColor && parameter is HSVColorChannelType hSVColorChannelType)
		{
			switch (hSVColorChannelType)
			{
			case HSVColorChannelType.SMin:
				return new HSVColor(hSVColor.Hue, 0.0, hSVColor.Value).ToColor();
			case HSVColorChannelType.SMax:
				return new HSVColor(hSVColor.Hue, 1.0, hSVColor.Value).ToColor();
			case HSVColorChannelType.VMin:
				return new HSVColor(hSVColor.Hue, hSVColor.Saturation, 0.0).ToColor();
			case HSVColorChannelType.VMax:
				return new HSVColor(hSVColor.Hue, hSVColor.Saturation, 1.0).ToColor();
			case HSVColorChannelType.SVMax:
				return new HSVColor(hSVColor.Hue, 1.0, 1.0).ToColor();
			default:
				Trace.TraceWarning(string.Format("Unexpected value {0} = {1}", "parameter", hSVColorChannelType));
				return Binding.DoNothing;
			}
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
