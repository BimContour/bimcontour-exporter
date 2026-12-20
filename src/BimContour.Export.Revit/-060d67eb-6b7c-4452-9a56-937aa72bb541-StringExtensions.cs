using System;

internal static class _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EStringExtensions
{
	public static bool Contains(this string s, string value, StringComparison comparisonType)
	{
		return s.IndexOf(value, comparisonType) >= 0;
	}
}
