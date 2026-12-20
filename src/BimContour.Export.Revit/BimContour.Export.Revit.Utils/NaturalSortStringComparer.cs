using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BimContour.Export.Revit.Utils;

internal class NaturalSortStringComparer : IComparer<string>
{
	private static readonly Regex _numberRegex = new Regex("\\d+", RegexOptions.Compiled);

	public int Compare(string x, string y)
	{
		if (x == null)
		{
			if (y != null)
			{
				return -1;
			}
			return 0;
		}
		if (y == null)
		{
			return 1;
		}
		MatchCollection matchCollection = _numberRegex.Matches(x);
		MatchCollection matchCollection2 = _numberRegex.Matches(y);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		while (num < x.Length && num2 < y.Length)
		{
			bool flag = num3 < matchCollection.Count && matchCollection[num3].Index == num;
			bool flag2 = num4 < matchCollection2.Count && matchCollection2[num4].Index == num2;
			if (flag & flag2)
			{
				int num5 = int.Parse(matchCollection[num3].Value);
				int value = int.Parse(matchCollection2[num4].Value);
				int num6 = num5.CompareTo(value);
				if (num6 != 0)
				{
					return num6;
				}
				num += matchCollection[num3].Length;
				num2 += matchCollection2[num4].Length;
				num3++;
				num4++;
			}
			else
			{
				int num7 = (flag ? matchCollection[num3].Index : x.Length);
				int num8 = (flag2 ? matchCollection2[num4].Index : y.Length);
				string x2 = x.Substring(num, num7 - num);
				string y2 = y.Substring(num2, num8 - num2);
				int num9 = StringComparer.Ordinal.Compare(x2, y2);
				if (num9 != 0)
				{
					return num9;
				}
				num = num7;
				num2 = num8;
			}
		}
		return x.Length.CompareTo(y.Length);
	}
}
