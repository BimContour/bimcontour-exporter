using System;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Logging;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Fonts.Internal;

internal static class UnicodeHelper
{
	internal const char HighSurrogateStart = '\ud800';

	internal const char HighSurrogateEnd = '\udbff';

	internal const char LowSurrogateStart = '\udc00';

	internal const char LowSurrogateEnd = '\udfff';

	internal const int HighSurrogateRange = 1023;

	internal const int UnicodePlane01Start = 65536;

	public static int[] Utf32FromString(string s, bool coerceAnsi = false, byte nonAnsi = 63)
	{
		if (string.IsNullOrEmpty(s))
		{
			return Array.Empty<int>();
		}
		int length = s.Length;
		int[] array = new int[length];
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			ref int reference = ref array[num++];
			char c = (char)(reference = s[i]);
			int num2 = c - 55296;
			if ((uint)num2 <= 1023u)
			{
				i++;
				if ((uint)i >= (uint)s.Length)
				{
					PdfSharpLogHost.FontManagementLogger.LogDebug("High surrogate 0x{Char:X2} found at end of string.", c);
					break;
				}
				int num3 = s[i] - 56320;
				if ((uint)num3 <= 1023u)
				{
					reference = (num2 << 10) + num3 + 65536;
					continue;
				}
				PdfSharpLogHost.FontManagementLogger.LogDebug("High surrogate 0x{Char:X2} not followed by a low surrogate.", c);
				i--;
			}
			else if ((uint)(c - 56320) <= 1023u)
			{
				PdfSharpLogHost.FontManagementLogger.LogDebug("Unexpected low surrogate found: 0x{Char:X2}", c);
			}
			else if (coerceAnsi && !AnsiEncoding.IsAnsi(c))
			{
				reference = nonAnsi;
			}
		}
		if (num < length)
		{
			Array.Resize(ref array, num);
		}
		return array;
	}

	public static int[] SymbolCodePointsFromString(string s, OpenTypeDescriptor openTypeDescriptor)
	{
		if (string.IsNullOrEmpty(s))
		{
			return Array.Empty<int>();
		}
		int length = s.Length;
		int[] array = new int[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = openTypeDescriptor.RemapSymbolChar(s[i]);
		}
		return array;
	}

	public static int ConvertToUtf32(char highSurrogate, char lowSurrogate)
	{
		uint num = (uint)(highSurrogate - 55296);
		uint num2 = (uint)(lowSurrogate - 56320);
		if ((num | num2) > 1023)
		{
			return 0;
		}
		return (int)(num << 10) + (lowSurrogate - 56320) + 65536;
	}

	internal static bool IsInRange(char c, char min, char max)
	{
		return (uint)(c - min) <= (uint)(max - min);
	}
}
