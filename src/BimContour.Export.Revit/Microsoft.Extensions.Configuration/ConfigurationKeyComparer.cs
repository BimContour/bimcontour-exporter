using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration;

internal class ConfigurationKeyComparer : IComparer<string>
{
	private const char KeyDelimiter = ':';

	public static ConfigurationKeyComparer Instance { get; } = new ConfigurationKeyComparer();

	internal static Comparison<string> Comparison { get; } = Instance.Compare;

	public int Compare(string? x, string? y)
	{
		ReadOnlySpan<char> readOnlySpan = x;
		ReadOnlySpan<char> readOnlySpan2 = y;
		readOnlySpan = SkipAheadOnDelimiter(readOnlySpan);
		readOnlySpan2 = SkipAheadOnDelimiter(readOnlySpan2);
		while (!readOnlySpan.IsEmpty && !readOnlySpan2.IsEmpty)
		{
			int num = readOnlySpan.IndexOf(':');
			int num2 = readOnlySpan2.IndexOf(':');
			int num3 = Compare((num == -1) ? readOnlySpan : readOnlySpan.Slice(0, num), (num2 == -1) ? readOnlySpan2 : readOnlySpan2.Slice(0, num2));
			if (num3 != 0)
			{
				return num3;
			}
			readOnlySpan = ((num == -1) ? default(ReadOnlySpan<char>) : SkipAheadOnDelimiter(readOnlySpan.Slice(num + 1)));
			readOnlySpan2 = ((num2 == -1) ? default(ReadOnlySpan<char>) : SkipAheadOnDelimiter(readOnlySpan2.Slice(num2 + 1)));
		}
		if (!readOnlySpan.IsEmpty)
		{
			return 1;
		}
		if (!readOnlySpan2.IsEmpty)
		{
			return -1;
		}
		return 0;
		static int Compare(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
		{
			bool flag = int.TryParse(a.ToString(), out var result);
			bool flag2 = int.TryParse(b.ToString(), out var result2);
			if (!flag && !flag2)
			{
				return a.CompareTo(b, StringComparison.OrdinalIgnoreCase);
			}
			if (flag & flag2)
			{
				return result - result2;
			}
			return (!flag) ? 1 : (-1);
		}
		static ReadOnlySpan<char> SkipAheadOnDelimiter(ReadOnlySpan<char> a)
		{
			while (!a.IsEmpty && a[0] == ':')
			{
				a = a.Slice(1);
			}
			return a;
		}
	}
}
