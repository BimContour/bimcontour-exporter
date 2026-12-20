using System;
using System.Globalization;

namespace PdfSharp.Drawing;

internal static class XFontStretches
{
	public static XFontStretch UltraCondensed => new XFontStretch(XFontStretchValue.UltraCondensed);

	public static XFontStretch ExtraCondensed => new XFontStretch(XFontStretchValue.ExtraCondensed);

	public static XFontStretch Condensed => new XFontStretch(XFontStretchValue.Condensed);

	public static XFontStretch SemiCondensed => new XFontStretch(XFontStretchValue.SemiCondensed);

	public static XFontStretch Normal => new XFontStretch(XFontStretchValue.Normal);

	public static XFontStretch Medium => new XFontStretch(XFontStretchValue.Normal);

	public static XFontStretch SemiExpanded => new XFontStretch(XFontStretchValue.SemiExpanded);

	public static XFontStretch Expanded => new XFontStretch(XFontStretchValue.ExtraCondensed);

	public static XFontStretch ExtraExpanded => new XFontStretch(XFontStretchValue.ExtraExpanded);

	public static XFontStretch UltraExpanded => new XFontStretch(XFontStretchValue.UltraExpanded);

	internal static bool XFontStretchStringToKnownStretch(string stretch, IFormatProvider provider, ref XFontStretch xFontStretch)
	{
		switch (stretch.Length)
		{
		case 6:
			if (stretch.Equals("Normal", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = Normal;
				return true;
			}
			if (stretch.Equals("Medium", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = Medium;
				return true;
			}
			break;
		case 8:
			if (stretch.Equals("Expanded", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = Expanded;
				return true;
			}
			break;
		case 9:
			if (stretch.Equals("Condensed", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = Condensed;
				return true;
			}
			break;
		case 12:
			if (stretch.Equals("SemiExpanded", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = SemiExpanded;
				return true;
			}
			break;
		case 13:
			if (stretch.Equals("SemiCondensed", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = SemiCondensed;
				return true;
			}
			if (stretch.Equals("ExtraExpanded", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = ExtraExpanded;
				return true;
			}
			if (stretch.Equals("UltraExpanded", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = UltraExpanded;
				return true;
			}
			break;
		case 14:
			if (stretch.Equals("UltraCondensed", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = UltraCondensed;
				return true;
			}
			if (stretch.Equals("ExtraCondensed", StringComparison.OrdinalIgnoreCase))
			{
				xFontStretch = ExtraCondensed;
				return true;
			}
			break;
		}
		if (!int.TryParse(stretch, NumberStyles.Integer, provider, out var result))
		{
			return false;
		}
		if (result >= 1 && result <= 9)
		{
			xFontStretch = XFontStretch.FromOpenTypeStretch(result);
			return true;
		}
		return false;
	}

	internal static bool XFontStretchToString(XFontStretchValue stretch, out string? convertedValue)
	{
		switch (stretch)
		{
		case XFontStretchValue.UltraCondensed:
			convertedValue = "UltraCondensed";
			return true;
		case XFontStretchValue.ExtraCondensed:
			convertedValue = "ExtraCondensed";
			return true;
		case XFontStretchValue.Condensed:
			convertedValue = "Condensed";
			return true;
		case XFontStretchValue.SemiCondensed:
			convertedValue = "SemiCondensed";
			return true;
		case XFontStretchValue.Normal:
			convertedValue = "Normal";
			return true;
		case XFontStretchValue.SemiExpanded:
			convertedValue = "SemiExpanded";
			return true;
		case XFontStretchValue.Expanded:
			convertedValue = "Expanded";
			return true;
		case XFontStretchValue.ExtraExpanded:
			convertedValue = "ExtraExpanded";
			return true;
		case XFontStretchValue.UltraExpanded:
			convertedValue = "UltraExpanded";
			return true;
		default:
			convertedValue = null;
			return false;
		}
	}

	internal static XFontStretch FontStretchFromFaceName(string faceName)
	{
		string[] array = faceName.Split(' ');
		if (array.Length < 2)
		{
			return Normal;
		}
		for (int i = 1; i < array.Length; i++)
		{
			XFontStretch xFontStretch = Normal;
			if (XFontStretchStringToKnownStretch(array[i], CultureInfo.InvariantCulture, ref xFontStretch))
			{
				return xFontStretch;
			}
		}
		return Normal;
	}
}
