using System.Collections.Generic;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal static class HeaderParser
{
	internal static IEnumerable<string> Empty = new string[0];

	internal static IEnumerable<string> SplitValues(StringValues values)
	{
		foreach (string? value in values)
		{
			int num = 0;
			bool inQuotes = false;
			int current;
			for (current = 0; current < value.Length; current++)
			{
				char c = value[current];
				if (inQuotes)
				{
					if (c == '"')
					{
						inQuotes = false;
					}
					continue;
				}
				switch (c)
				{
				case '"':
					inQuotes = true;
					break;
				case ',':
				{
					string text = value.Substring(num, current - num);
					if (!string.IsNullOrWhiteSpace(text))
					{
						yield return text.Trim();
						num = current + 1;
					}
					break;
				}
				}
			}
			if (num < current)
			{
				string text2 = value.Substring(num, current - num);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					yield return text2.Trim();
				}
			}
		}
	}
}
