using System;
using System.Globalization;
using System.Text.RegularExpressions;
using BimContour.Export.Domain.Enums;

namespace BimContour.Export.Domain.Utils;

public static class SheetFilterConditionEvaluator
{
	private static readonly Regex LeadingNumberRegex = new Regex("^[+-]?\\d[\\d\\s\\u00A0]*([.,]\\d+)?", RegexOptions.Compiled);

	public static bool Matches(string actual, SheetFilterCondition condition, string expected)
	{
		string text = actual ?? string.Empty;
		string text2 = expected ?? string.Empty;
		int comparison;
		int comparison2;
		int comparison3;
		int comparison4;
		return condition switch
		{
			SheetFilterCondition.Equals => EqualsValue(text, text2), 
			SheetFilterCondition.NotEquals => !EqualsValue(text, text2), 
			SheetFilterCondition.Contains => !string.IsNullOrEmpty(text2) && text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0, 
			SheetFilterCondition.NotContains => !string.IsNullOrEmpty(text2) && text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) < 0, 
			SheetFilterCondition.StartsWith => !string.IsNullOrEmpty(text2) && text.StartsWith(text2, StringComparison.OrdinalIgnoreCase), 
			SheetFilterCondition.NotStartsWith => !string.IsNullOrEmpty(text2) && !text.StartsWith(text2, StringComparison.OrdinalIgnoreCase), 
			SheetFilterCondition.EndsWith => !string.IsNullOrEmpty(text2) && text.EndsWith(text2, StringComparison.OrdinalIgnoreCase), 
			SheetFilterCondition.NotEndsWith => !string.IsNullOrEmpty(text2) && !text.EndsWith(text2, StringComparison.OrdinalIgnoreCase), 
			SheetFilterCondition.Greater => TryCompare(text, text2, out comparison) && comparison > 0, 
			SheetFilterCondition.NotGreater => TryCompare(text, text2, out comparison2) && comparison2 <= 0, 
			SheetFilterCondition.Less => TryCompare(text, text2, out comparison3) && comparison3 < 0, 
			SheetFilterCondition.NotLess => TryCompare(text, text2, out comparison4) && comparison4 >= 0, 
			_ => false, 
		};
	}

	public static string StripUnits(string valueString)
	{
		if (string.IsNullOrWhiteSpace(valueString))
		{
			return string.Empty;
		}
		valueString = valueString.Trim();
		Match match = LeadingNumberRegex.Match(valueString);
		if (!match.Success)
		{
			return valueString;
		}
		return match.Value.Replace(" ", string.Empty).Replace("\u00a0", string.Empty);
	}

	private static bool EqualsValue(string actual, string expected)
	{
		if (string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (TryParseDouble(actual, out var number) && TryParseDouble(expected, out var number2))
		{
			return number.Equals(number2);
		}
		return false;
	}

	private static bool TryCompare(string actual, string expected, out int comparison)
	{
		if (TryParseDouble(actual, out var number) && TryParseDouble(expected, out var number2))
		{
			comparison = number.CompareTo(number2);
			return true;
		}
		comparison = 0;
		return false;
	}

	private static bool TryParseDouble(string value, out double number)
	{
		value = StripUnits(value ?? string.Empty);
		return double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out number) || double.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out number);
	}
}
