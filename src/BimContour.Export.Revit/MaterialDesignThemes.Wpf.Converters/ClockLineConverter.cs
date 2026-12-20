using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ClockLineConverter : MarkupExtension, IValueConverter
{
	public ClockDisplayMode DisplayMode { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		DateTime dateTime = (DateTime)value;
		return (DisplayMode == ClockDisplayMode.Hours) ? (((dateTime.Hour > 13) ? (dateTime.Hour - 12) : dateTime.Hour) * 30) : ((DisplayMode == ClockDisplayMode.Minutes) ? (((dateTime.Minute == 0) ? 60 : dateTime.Minute) * 6) : (((dateTime.Second == 0) ? 60 : dateTime.Second) * 6));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
