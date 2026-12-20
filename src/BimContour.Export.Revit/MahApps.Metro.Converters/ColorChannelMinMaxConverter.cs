#define TRACE
using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(Color), typeof(Color))]
internal sealed class ColorChannelMinMaxConverter : IValueConverter
{
	public static ColorChannelMinMaxConverter Default { get; }

	static ColorChannelMinMaxConverter()
	{
		Default = new ColorChannelMinMaxConverter();
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Color color && parameter is ColorChannelType colorChannelType)
		{
			switch (colorChannelType)
			{
			case ColorChannelType.RMin:
				return Color.FromRgb(0, color.G, color.B);
			case ColorChannelType.RMax:
				return Color.FromRgb(byte.MaxValue, color.G, color.B);
			case ColorChannelType.GMin:
				return Color.FromRgb(color.R, 0, color.B);
			case ColorChannelType.GMax:
				return Color.FromRgb(color.R, byte.MaxValue, color.B);
			case ColorChannelType.BMin:
				return Color.FromRgb(color.R, color.G, 0);
			case ColorChannelType.BMax:
				return Color.FromRgb(color.R, color.G, byte.MaxValue);
			case ColorChannelType.AMin:
				return Color.FromArgb(0, color.R, color.G, color.B);
			case ColorChannelType.AMax:
				return Color.FromArgb(byte.MaxValue, color.R, color.G, color.B);
			default:
				Trace.TraceWarning(string.Format("Unexpected value {0} = {1}", "parameter", colorChannelType));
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
