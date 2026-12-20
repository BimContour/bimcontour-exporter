using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BimContour.Export.Revit.Models.AnalysisTree;

namespace BimContour.Export.Revit.Utils;

internal class NaturalTreeItemNameComparer : IComparer<TreeItem>
{
	private static readonly Regex _numberRegex = new Regex("\\d+", RegexOptions.Compiled);

	public int Compare(TreeItem x, TreeItem y)
	{
		if (x == null || y == null)
		{
			return StringComparer.Ordinal.Compare(x, y);
		}
		string[] array = _numberRegex.Split(x.Name);
		string[] array2 = _numberRegex.Split(y.Name);
		for (int i = 0; i < Math.Min(array.Length, array2.Length); i++)
		{
			int num = StringComparer.Ordinal.Compare(array[i], array2[i]);
			if (num != 0)
			{
				return num;
			}
			if (i >= array.Length - 1 || i >= array2.Length - 1)
			{
				continue;
			}
			Match match = _numberRegex.Match(x.Name, array[i].Length);
			Match match2 = _numberRegex.Match(y.Name, array2[i].Length);
			if (match.Success && match2.Success)
			{
				int num2 = int.Parse(match.Value);
				int value = int.Parse(match2.Value);
				num = num2.CompareTo(value);
				if (num != 0)
				{
					return num;
				}
			}
		}
		return array.Length.CompareTo(array2.Length);
	}
}
