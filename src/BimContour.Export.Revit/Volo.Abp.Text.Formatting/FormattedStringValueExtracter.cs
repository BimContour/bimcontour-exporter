using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.Text.Formatting;

internal class FormattedStringValueExtracter
{
	public class ExtractionResult
	{
		public bool IsMatch { get; set; }

		public List<NameValue> Matches { get; private set; }

		internal ExtractionResult(bool isMatch)
		{
			IsMatch = isMatch;
			Matches = new List<NameValue>();
		}
	}

	public static ExtractionResult Extract(string str, string format, bool ignoreCase = false)
	{
		StringComparison comparisonType = (ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
		if (str == format)
		{
			return new ExtractionResult(isMatch: true);
		}
		List<FormatStringToken> list = new FormatStringTokenizer().Tokenize(format);
		if (list.IsNullOrEmpty())
		{
			return new ExtractionResult(str == "");
		}
		ExtractionResult extractionResult = new ExtractionResult(isMatch: true);
		for (int i = 0; i < list.Count; i++)
		{
			FormatStringToken formatStringToken = list[i];
			FormatStringToken formatStringToken2 = ((i > 0) ? list[i - 1] : null);
			if (formatStringToken.Type != FormatStringTokenType.ConstantText)
			{
				continue;
			}
			if (i == 0)
			{
				if (!str.StartsWith(formatStringToken.Text, comparisonType))
				{
					extractionResult.IsMatch = false;
					return extractionResult;
				}
				str = str.Substring(formatStringToken.Text.Length);
				continue;
			}
			int num = str.IndexOf(formatStringToken.Text, comparisonType);
			if (num < 0)
			{
				extractionResult.IsMatch = false;
				return extractionResult;
			}
			extractionResult.Matches.Add(new NameValue(formatStringToken2.Text, str.Substring(0, num)));
			str = str.Substring(num + formatStringToken.Text.Length);
		}
		FormatStringToken formatStringToken3 = list.Last();
		if (formatStringToken3.Type == FormatStringTokenType.DynamicValue)
		{
			extractionResult.Matches.Add(new NameValue(formatStringToken3.Text, str));
		}
		return extractionResult;
	}

	public static bool IsMatch(string str, string format, out string[] values, bool ignoreCase = false)
	{
		ExtractionResult extractionResult = Extract(str, format, ignoreCase);
		if (!extractionResult.IsMatch)
		{
			values = new string[0];
			return false;
		}
		values = extractionResult.Matches.Select((NameValue m) => m.Value).ToArray();
		return true;
	}
}
