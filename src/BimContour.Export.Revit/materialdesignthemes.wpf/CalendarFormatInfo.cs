using System;
using System.Collections.Generic;
using System.Globalization;

namespace MaterialDesignThemes.Wpf;

internal class CalendarFormatInfo
{
	public struct DayOfWeekStyle
	{
		private const string EthiopicWordspace = "፡";

		private const string EthiopicComma = "፣";

		private const string EthiopicColon = "፥";

		private const string ArabicComma = "،";

		private const string SeparatorChars = ",،፡፣፥";

		public string Pattern { get; }

		public string Separator { get; }

		public bool IsFirst { get; }

		public DayOfWeekStyle(string pattern, string separator, bool isFirst)
		{
			Pattern = pattern ?? string.Empty;
			Separator = separator ?? string.Empty;
			IsFirst = isFirst;
		}

		public static DayOfWeekStyle Parse(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (s.StartsWith("ddd", StringComparison.Ordinal))
			{
				int i = 3;
				if (i < s.Length && s[i] == 'd')
				{
					i++;
				}
				for (; i < s.Length && IsSpace(s[i]); i++)
				{
				}
				string separator = ((i < s.Length && IsSeparator(s[i])) ? s[i].ToString() : string.Empty);
				return new DayOfWeekStyle("ddd", separator, isFirst: true);
			}
			if (s.EndsWith("ddd", StringComparison.Ordinal))
			{
				int num = s.Length - 4;
				if (num >= 0 && s[num] == 'd')
				{
					num--;
				}
				while (num >= 0 && IsSpace(s[num]))
				{
					num--;
				}
				string separator2 = ((num >= 0 && IsSeparator(s[num])) ? s[num].ToString() : string.Empty);
				return new DayOfWeekStyle("ddd", separator2, isFirst: false);
			}
			return new DayOfWeekStyle("ddd", string.Empty, isFirst: true);
			static bool IsSeparator(char c)
			{
				return ",،፡፣፥".IndexOf(c) >= 0;
			}
			static bool IsSpace(char c)
			{
				if (c != ' ')
				{
					return c == '\'';
				}
				return true;
			}
		}
	}

	private const string ShortDayOfWeek = "ddd";

	private const string LongDayOfWeek = "dddd";

	private static readonly Dictionary<string, CalendarFormatInfo> _formatInfoCache;

	private static readonly Dictionary<string, string> _cultureYearPatterns;

	private static readonly Dictionary<string, DayOfWeekStyle> _cultureDayOfWeekStyles;

	private static readonly string[] JapaneseCultureNames;

	private static readonly string[] ZhongwenCultureNames;

	private static readonly string[] KoreanCultureNames;

	private const string CJKYearSuffix = "年";

	private const string KoreanYearSuffix = "년";

	public string YearMonthPattern { get; }

	public string ComponentOnePattern { get; }

	public string ComponentTwoPattern { get; }

	public string ComponentThreePattern { get; }

	static CalendarFormatInfo()
	{
		_formatInfoCache = new Dictionary<string, CalendarFormatInfo>();
		_cultureYearPatterns = new Dictionary<string, string>();
		_cultureDayOfWeekStyles = new Dictionary<string, DayOfWeekStyle>();
		JapaneseCultureNames = new string[2] { "ja", "ja-JP" };
		ZhongwenCultureNames = new string[10] { "zh", "zh-CN", "zh-Hans", "zh-Hans-HK", "zh-Hans-MO", "zh-Hant", "zh-HK", "zh-MO", "zh-SG", "zh-TW" };
		KoreanCultureNames = new string[3] { "ko", "ko-KR", "ko-KP" };
		SetYearPattern(JapaneseCultureNames, "yyyy年");
		SetYearPattern(ZhongwenCultureNames, "yyyy年");
		SetYearPattern(KoreanCultureNames, "yyyy년");
		DayOfWeekStyle dayOfWeekStyle = new DayOfWeekStyle("dddd", string.Empty, isFirst: false);
		SetDayOfWeekStyle(JapaneseCultureNames, dayOfWeekStyle);
		SetDayOfWeekStyle(ZhongwenCultureNames, dayOfWeekStyle);
	}

	public static void SetYearPattern(string[] cultureNames, string yearPattern)
	{
		if (cultureNames == null)
		{
			throw new ArgumentNullException("cultureNames");
		}
		for (int i = 0; i < cultureNames.Length; i++)
		{
			SetYearPattern(cultureNames[i], yearPattern);
		}
	}

	public static void SetYearPattern(string cultureName, string? yearPattern)
	{
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		if (yearPattern != null)
		{
			_cultureYearPatterns[cultureName] = yearPattern;
		}
		else
		{
			_cultureYearPatterns.Remove(cultureName);
		}
		DiscardFormatInfoCache(cultureName);
	}

	public static void SetDayOfWeekStyle(string[] cultureNames, DayOfWeekStyle dayOfWeekStyle)
	{
		if (cultureNames == null)
		{
			throw new ArgumentNullException("cultureNames");
		}
		for (int i = 0; i < cultureNames.Length; i++)
		{
			SetDayOfWeekStyle(cultureNames[i], dayOfWeekStyle);
		}
	}

	public static void SetDayOfWeekStyle(string cultureName, DayOfWeekStyle dayOfWeekStyle)
	{
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		_cultureDayOfWeekStyles[cultureName] = dayOfWeekStyle;
		DiscardFormatInfoCache(cultureName);
	}

	public static void ResetDayOfWeekStyle(string[] cultureNames)
	{
		if (cultureNames == null)
		{
			throw new ArgumentNullException("cultureNames");
		}
		for (int i = 0; i < cultureNames.Length; i++)
		{
			ResetDayOfWeekStyle(cultureNames[i]);
		}
	}

	public static void ResetDayOfWeekStyle(string cultureName)
	{
		if (cultureName == null)
		{
			throw new ArgumentNullException("cultureName");
		}
		if (_cultureDayOfWeekStyles.Remove(cultureName))
		{
			DiscardFormatInfoCache(cultureName);
		}
	}

	private static void DiscardFormatInfoCache(string cultureName)
	{
		_formatInfoCache.Remove(cultureName);
	}

	private CalendarFormatInfo(string yearMonthPattern, string componentOnePattern, string componentTwoPattern, string componentThreePattern)
	{
		YearMonthPattern = yearMonthPattern;
		ComponentOnePattern = componentOnePattern;
		ComponentTwoPattern = componentTwoPattern;
		ComponentThreePattern = componentThreePattern;
	}

	public static CalendarFormatInfo FromCultureInfo(CultureInfo cultureInfo)
	{
		if (cultureInfo == null)
		{
			throw new ArgumentNullException("cultureInfo");
		}
		if (_formatInfoCache.TryGetValue(cultureInfo.Name, out CalendarFormatInfo value))
		{
			return value;
		}
		DateTimeFormatInfo dateTimeFormat = cultureInfo.DateTimeFormat;
		if (!_cultureYearPatterns.TryGetValue(cultureInfo.Name, out string value2))
		{
			value2 = "yyyy";
		}
		if (!_cultureDayOfWeekStyles.TryGetValue(cultureInfo.Name, out var value3))
		{
			value3 = DayOfWeekStyle.Parse(dateTimeFormat.LongDatePattern);
		}
		string text = dateTimeFormat.MonthDayPattern.Replace("MMMM", "MMM");
		value = ((!value3.IsFirst) ? new CalendarFormatInfo(dateTimeFormat.YearMonthPattern, value3.Pattern, text + value3.Separator, value2) : new CalendarFormatInfo(dateTimeFormat.YearMonthPattern, text, value3.Pattern + value3.Separator, value2));
		_formatInfoCache[cultureInfo.Name] = value;
		return value;
	}
}
