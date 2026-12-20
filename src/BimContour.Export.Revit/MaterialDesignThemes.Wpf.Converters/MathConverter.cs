using System;
using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

internal sealed class MathConverter : IValueConverter
{
	public MathOperation Operation { get; set; }

	public object? Convert(object? value, Type? targetType, object? parameter, CultureInfo? culture)
	{
		try
		{
			double num = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
			double num2 = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
			return Operation switch
			{
				MathOperation.Add => num + num2, 
				MathOperation.Divide => num / num2, 
				MathOperation.Multiply => num * num2, 
				MathOperation.Subtract => num - num2, 
				MathOperation.Pow => Math.Pow(num, num2), 
				_ => Binding.DoNothing, 
			};
		}
		catch (FormatException)
		{
			return Binding.DoNothing;
		}
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
