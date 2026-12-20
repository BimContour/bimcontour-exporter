using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace BimContour.Export.Revit.Localization;

public class BindingLocalizationConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values.Length < 2)
		{
			return null;
		}
		string key = System.Convert.ToString(values[1] ?? "");
		object obj = LocalizationManager.Instance.Localize(key);
		if (obj is string)
		{
			object[] array = ((parameter as IEnumerable<object>) ?? values.Skip(2)).ToArray();
			if (array.Length == 1 && !(array[0] is string) && array[0] is IEnumerable)
			{
				array = ((IEnumerable)array[0]).Cast<object>().ToArray();
			}
			if (array.Any())
			{
				return string.Format(obj.ToString(), array);
			}
		}
		return obj;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
