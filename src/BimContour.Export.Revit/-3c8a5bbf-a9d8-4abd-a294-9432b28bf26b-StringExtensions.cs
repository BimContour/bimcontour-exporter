using System;

internal static class _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EStringExtensions
{
	public static bool Contains(this string s, string value, StringComparison comparisonType)
	{
		return s.IndexOf(value, comparisonType) >= 0;
	}
}
