using System;

namespace PdfSharp.Charting;

internal class PSCSR
{
	internal static string PercentNotSupportedByColumnDataLabel => "Column data label cannot be set to 'Percent'.";

	internal static string InvalidChartTypeForCombination(ChartType chartType)
	{
		return FormattableString.Invariant($"ChartType '{chartType}' not valid for combination of charts.");
	}

	public static string RenderInfoNotInitialized(Type type)
	{
		return FormattableString.Invariant($"RenderInfo '{type.Name}' is not fully initialized.");
	}
}
