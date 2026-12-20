using System.Globalization;
using System.Linq.Dynamic.Core.Exceptions;
using System.Text.RegularExpressions;

namespace System.Linq.Dynamic.Core.Parser;

internal static class StringParser
{
	private const string TwoDoubleQuotes = "\"\"";

	private const string SingleDoubleQuote = "\"";

	internal static string ParseStringAndUnescape(string s, int pos = 0)
	{
		if (s == null || s.Length < 2)
		{
			throw new ParseException(string.Format(CultureInfo.CurrentCulture, "String '{0}' should have at least {1} characters.", s, 2), pos);
		}
		if (s[0] != '"' && s[0] != '\'')
		{
			throw new ParseException(string.Format(CultureInfo.CurrentCulture, "An escaped string should start with a double (\") or a single (') quote."), pos);
		}
		char c = s[0];
		if (s.Last() != c)
		{
			throw new ParseException(string.Format(CultureInfo.CurrentCulture, "Unexpected end of string with unclosed string at position {0} near '{1}'.", s.Length, s), pos);
		}
		try
		{
			return Regex.Unescape(s.Substring(1, s.Length - 2));
		}
		catch (Exception ex)
		{
			throw new ParseException(ex.Message, pos, ex);
		}
	}

	internal static string ParseStringAndUnescapeTwoDoubleQuotesByASingleDoubleQuote(string input, int position = 0)
	{
		return ReplaceTwoDoubleQuotesByASingleDoubleQuote(ParseStringAndUnescape(input, position), position);
	}

	private static string ReplaceTwoDoubleQuotesByASingleDoubleQuote(string input, int position)
	{
		try
		{
			return Regex.Replace(input, "\"\"", "\"");
		}
		catch (Exception ex)
		{
			throw new ParseException(ex.Message, position, ex);
		}
	}
}
