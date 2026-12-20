#define TRACE
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace MahApps.Metro.Converters;

[ValueConversion(typeof(object), typeof(object))]
internal sealed class MathConverter : IValueConverter, IMultiValueConverter
{
	public MathOperation Operation { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DoConvert(value, parameter, Operation);
	}

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values != null)
		{
			return DoConvert(values.ElementAtOrDefault(0), values.ElementAtOrDefault(1), Operation);
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return targetTypes.Select((Type t) => DependencyProperty.UnsetValue).ToArray();
	}

	private static object DoConvert(object firstValue, object secondValue, MathOperation operation)
	{
		if (firstValue == null || secondValue == null || firstValue == DependencyProperty.UnsetValue || secondValue == DependencyProperty.UnsetValue || firstValue == DBNull.Value || secondValue == DBNull.Value)
		{
			return Binding.DoNothing;
		}
		try
		{
			double valueOrDefault = (firstValue as double?).GetValueOrDefault(System.Convert.ToDouble(firstValue, CultureInfo.InvariantCulture));
			double valueOrDefault2 = (secondValue as double?).GetValueOrDefault(System.Convert.ToDouble(secondValue, CultureInfo.InvariantCulture));
			switch (operation)
			{
			case MathOperation.Add:
				return valueOrDefault + valueOrDefault2;
			case MathOperation.Divide:
				if (valueOrDefault2 > 0.0)
				{
					return valueOrDefault / valueOrDefault2;
				}
				Trace.TraceWarning($"Second value can not be used by division, because it's '0' (value1={valueOrDefault}, value2={valueOrDefault2})");
				return Binding.DoNothing;
			case MathOperation.Multiply:
				return valueOrDefault * valueOrDefault2;
			case MathOperation.Subtract:
				return valueOrDefault - valueOrDefault2;
			default:
				return Binding.DoNothing;
			}
		}
		catch (Exception ex)
		{
			Trace.TraceError($"Error while math operation: operation={operation}, value1={firstValue}, value2={secondValue} => exception: {ex}");
			return Binding.DoNothing;
		}
	}
}
