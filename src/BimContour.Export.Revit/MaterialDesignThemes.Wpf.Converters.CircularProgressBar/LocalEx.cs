using System.Collections.Generic;
using System.Linq;

namespace MaterialDesignThemes.Wpf.Converters.CircularProgressBar;

internal static class LocalEx
{
	public static double ExtractDouble(this object value)
	{
		double num = (value as double?) ?? double.NaN;
		if (!double.IsInfinity(num))
		{
			return num;
		}
		return double.NaN;
	}

	public static bool AnyNan(this IEnumerable<double> values)
	{
		return values.Any(double.IsNaN);
	}
}
