using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;

namespace MaterialDesignThemes.Wpf.Converters;

internal sealed class CursorConverter : IValueConverter
{
	public Cursor FallbackCursor { get; set; } = Cursors.Arrow;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value as Cursor) ?? FallbackCursor;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
