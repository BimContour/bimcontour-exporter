using System.Globalization;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace System.Linq.Dynamic.Core.Parser;

internal class NumberParser
{
	private static readonly Regex RegexBinary32 = new Regex("^[01]{1,32}$", RegexOptions.Compiled);

	private static readonly Regex RegexBinary64 = new Regex("^[01]{1,64}$", RegexOptions.Compiled);

	private static readonly char[] Qualifiers = new char[10] { 'U', 'u', 'L', 'l', 'F', 'f', 'D', 'd', 'M', 'm' };

	private static readonly char[] QualifiersHex = new char[4] { 'U', 'u', 'L', 'l' };

	private static readonly string[] QualifiersReal = new string[6] { "F", "f", "D", "d", "M", "m" };

	private readonly ConstantExpressionHelper _constantExpressionHelper;

	private readonly CultureInfo _culture;

	public NumberParser(ParsingConfig? config)
	{
		_culture = config?.NumberParseCulture ?? CultureInfo.InvariantCulture;
		_constantExpressionHelper = ConstantExpressionHelperFactory.GetInstance(config ?? ParsingConfig.Default);
	}

	public Expression ParseIntegerLiteral(int tokenPosition, string text)
	{
		Check.NotEmpty(text, "text");
		char value = text[text.Length - 1];
		bool flag = text[0] == '-';
		bool flag2 = text.StartsWith(flag ? "-0x" : "0x", StringComparison.OrdinalIgnoreCase);
		bool flag3 = text.StartsWith(flag ? "-0b" : "0b", StringComparison.OrdinalIgnoreCase);
		char[] source = (flag2 ? QualifiersHex : Qualifiers);
		string text2 = null;
		if (source.Contains(value))
		{
			int num = text.Length - 1;
			int num2 = 0;
			while (source.Contains(text[num]))
			{
				num2++;
				num--;
			}
			text2 = text.Substring(text.Length - num2, num2);
			text = text.Substring(0, text.Length - num2);
		}
		if (!flag)
		{
			if (flag2 | flag3)
			{
				text = text.Substring(2);
			}
			if (flag3)
			{
				return ParseAsBinary(tokenPosition, text, flag);
			}
			if (!ulong.TryParse(text, flag2 ? NumberStyles.HexNumber : NumberStyles.Integer, _culture, out var result))
			{
				throw new ParseException(string.Format(_culture, "Invalid integer literal '{0}'", text), tokenPosition);
			}
			if (!string.IsNullOrEmpty(text2) && text2.Length > 0)
			{
				switch (text2)
				{
				case "U":
				case "u":
					return _constantExpressionHelper.CreateLiteral((uint)result, text);
				case "L":
				case "l":
					return _constantExpressionHelper.CreateLiteral((long)result, text);
				default:
					if (QualifiersReal.Contains(text2))
					{
						return ParseRealLiteral(text, text2[0], stripQualifier: false);
					}
					return _constantExpressionHelper.CreateLiteral(result, text);
				}
			}
			if (result <= int.MaxValue)
			{
				return _constantExpressionHelper.CreateLiteral((int)result, text);
			}
			if (result <= uint.MaxValue)
			{
				return _constantExpressionHelper.CreateLiteral((uint)result, text);
			}
			if (result <= long.MaxValue)
			{
				return _constantExpressionHelper.CreateLiteral((long)result, text);
			}
			return _constantExpressionHelper.CreateLiteral(result, text);
		}
		if (flag2 | flag3)
		{
			text = text.Substring(3);
		}
		if (flag3)
		{
			return ParseAsBinary(tokenPosition, text, flag);
		}
		if (!long.TryParse(text, flag2 ? NumberStyles.HexNumber : NumberStyles.Integer, _culture, out var result2))
		{
			throw new ParseException(string.Format(_culture, "Invalid integer literal '{0}'", text), tokenPosition);
		}
		if (flag2)
		{
			result2 = -result2;
		}
		if (!string.IsNullOrEmpty(text2) && text2.Length > 0)
		{
			if (text2 == "L" || text2 == "l")
			{
				return _constantExpressionHelper.CreateLiteral(result2, text);
			}
			if (QualifiersReal.Contains(text2))
			{
				return ParseRealLiteral(text, text2[0], stripQualifier: false);
			}
			throw new ParseException("'-' cannot be applied to unsigned integers.", tokenPosition);
		}
		if (result2 <= int.MaxValue)
		{
			return _constantExpressionHelper.CreateLiteral((int)result2, text);
		}
		return _constantExpressionHelper.CreateLiteral(result2, text);
	}

	public Expression ParseRealLiteral(string text, char qualifier, bool stripQualifier)
	{
		if (stripQualifier)
		{
			int num = text.Length - 1;
			while (num >= 0 && Qualifiers.Contains(text[num]))
			{
				num--;
			}
			if (num < text.Length - 1)
			{
				qualifier = text[num + 1];
				text = text.Substring(0, num + 1);
			}
		}
		switch (qualifier)
		{
		case 'F':
		case 'f':
			return _constantExpressionHelper.CreateLiteral(ParseNumber(text, typeof(float)), text);
		case 'M':
		case 'm':
			return _constantExpressionHelper.CreateLiteral(ParseNumber(text, typeof(decimal)), text);
		case 'D':
		case 'd':
			return _constantExpressionHelper.CreateLiteral(ParseNumber(text, typeof(double)), text);
		default:
			return _constantExpressionHelper.CreateLiteral(ParseNumber(text, typeof(double)), text);
		}
	}

	public bool TryParseNumber(string text, Type type, out object? result)
	{
		result = ParseNumber(text, type);
		return result != null;
	}

	public object? ParseNumber(string text, Type type)
	{
		try
		{
			switch (Type.GetTypeCode(TypeHelper.GetNonNullableType(type)))
			{
			case TypeCode.SByte:
				return sbyte.Parse(text, _culture);
			case TypeCode.Byte:
				return byte.Parse(text, _culture);
			case TypeCode.Int16:
				return short.Parse(text, _culture);
			case TypeCode.UInt16:
				return ushort.Parse(text, _culture);
			case TypeCode.Int32:
				return int.Parse(text, _culture);
			case TypeCode.UInt32:
				return uint.Parse(text, _culture);
			case TypeCode.Int64:
				return long.Parse(text, _culture);
			case TypeCode.UInt64:
				return ulong.Parse(text, _culture);
			case TypeCode.Single:
				return float.Parse(text, _culture);
			case TypeCode.Double:
				return double.Parse(text, _culture);
			case TypeCode.Decimal:
				return decimal.Parse(text, _culture);
			}
		}
		catch
		{
			return null;
		}
		return null;
	}

	private Expression ParseAsBinary(int tokenPosition, string text, bool isNegative)
	{
		if (RegexBinary32.IsMatch(text))
		{
			return _constantExpressionHelper.CreateLiteral(((!isNegative) ? 1 : (-1)) * Convert.ToInt32(text, 2), text);
		}
		if (RegexBinary64.IsMatch(text))
		{
			return _constantExpressionHelper.CreateLiteral(((!isNegative) ? 1 : (-1)) * Convert.ToInt64(text, 2), text);
		}
		throw new ParseException(string.Format(_culture, "Invalid binary integer literal '{0}'", text), tokenPosition);
	}
}
