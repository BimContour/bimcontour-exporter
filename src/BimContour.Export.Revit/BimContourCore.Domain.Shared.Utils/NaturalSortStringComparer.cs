using System;
using System.Collections.Generic;

namespace BimContourCore.Domain.Shared.Utils;

internal class NaturalSortStringComparer : IComparer<string>
{
	private readonly StringComparison _stringComparison;

	public static NaturalSortStringComparer OrdinalInstance { get; }

	public static NaturalSortStringComparer InvariantCultureInstance { get; }

	static NaturalSortStringComparer()
	{
		OrdinalInstance = new NaturalSortStringComparer(StringComparison.Ordinal);
		InvariantCultureInstance = new NaturalSortStringComparer(StringComparison.InvariantCulture);
	}

	public NaturalSortStringComparer(StringComparison stringComparison)
	{
		_stringComparison = stringComparison;
	}

	public int Compare(string first, string second)
	{
		ReadOnlySpan<char> span = first;
		ReadOnlySpan<char> span2 = second;
		if (first == null || second == null)
		{
			return string.Compare(first, second, _stringComparison);
		}
		int num = 0;
		int num2 = 0;
		while (num < first.Length && num2 < second.Length)
		{
			int num3 = num;
			int num4 = num2;
			if (char.IsDigit(span[num3]))
			{
				if (!char.IsDigit(span2[num4]))
				{
					return -1;
				}
				ReadOnlySpan<char> fullSegment = GetFullSegment(span, num3);
				ReadOnlySpan<char> fullSegment2 = GetFullSegment(span2, num4);
				num += fullSegment.Length;
				num2 += fullSegment2.Length;
				bool flag = int.TryParse(fullSegment.ToString(), out var result);
				bool flag2 = int.TryParse(fullSegment2.ToString(), out var result2);
				int num5 = result.CompareTo(result2);
				if (num5 != 0)
				{
					return num5;
				}
			}
			else
			{
				if (char.IsDigit(span2[num4]))
				{
					return 1;
				}
				ReadOnlySpan<char> fullSegment3 = GetFullSegment(span, num3);
				ReadOnlySpan<char> fullSegment4 = GetFullSegment(span2, num4);
				num += fullSegment3.Length;
				num2 += fullSegment4.Length;
				int num6 = fullSegment3.CompareTo(fullSegment4, _stringComparison);
				if (num6 != 0)
				{
					return num6;
				}
			}
		}
		if (first.Length > second.Length)
		{
			return 1;
		}
		if (first.Length < second.Length)
		{
			return -1;
		}
		return 0;
	}

	private static ReadOnlySpan<char> GetFullSegment(ReadOnlySpan<char> span, int start)
	{
		int num = start;
		bool flag = char.IsDigit(span[num]);
		for (num++; num < span.Length && char.IsDigit(span[num]) == flag; num++)
		{
		}
		return span.Slice(start, num - start);
	}
}
