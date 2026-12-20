using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BimContour.Export.Revit.Models.Tree;

internal class LevelToIndentConverter : IValueConverter
{
	private const double IndentSize = 19.0;

	public object Convert(object o, Type type, object parameter, CultureInfo culture)
	{
		return new Thickness((double)(int)o * 19.0, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object o, Type type, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
