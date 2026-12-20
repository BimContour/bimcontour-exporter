namespace System;

internal static class AbpComparableExtensions
{
	public static bool IsBetween<T>(this T value, T minInclusiveValue, T maxInclusiveValue) where T : IComparable<T>
	{
		if (value.CompareTo(minInclusiveValue) >= 0)
		{
			return value.CompareTo(maxInclusiveValue) <= 0;
		}
		return false;
	}
}
