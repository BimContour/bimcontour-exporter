using System;
using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal sealed class MathMultipleConverter : IMultiValueConverter
{
	public MathOperation Operation { get; set; }

	public object? Convert(object?[]? value, Type? targetType, object? parameter, CultureInfo? culture)
	{
		if (value == null || value.Length < 2 || value[0] == null || value[1] == null)
		{
			return Binding.DoNothing;
		}
		if (!double.TryParse(value[0].ToString(), out var result) || !double.TryParse(value[1].ToString(), out var result2))
		{
			return 0;
		}
		return Operation switch
		{
			MathOperation.Divide => (object?)(result / result2), 
			MathOperation.Multiply => result * result2, 
			MathOperation.Subtract => result - result2, 
			MathOperation.Pow => Math.Pow(result, result2), 
			_ => result + result2, 
		};
	}

	public object?[]? ConvertBack(object? value, Type[]? targetTypes, object? parameter, CultureInfo? culture)
	{
		throw new NotImplementedException();
	}
}
