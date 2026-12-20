using System;

namespace PdfSharp.Drawing;

internal static class XFontStyles
{
	public static XFontStyle Normal => new XFontStyle(XFontStyleValue.Normal);

	public static XFontStyle Oblique => new XFontStyle(XFontStyleValue.Oblique);

	public static XFontStyle Italic => new XFontStyle(XFontStyleValue.Italic);

	internal static bool XFontStyleStringToKnownStyle(string style, IFormatProvider provider, ref XFontStyle xFontStyle)
	{
		if (style.Equals("Normal", StringComparison.OrdinalIgnoreCase))
		{
			xFontStyle = Normal;
			return true;
		}
		if (style.Equals("Italic", StringComparison.OrdinalIgnoreCase))
		{
			xFontStyle = Italic;
			return true;
		}
		if (!style.Equals("Oblique", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		xFontStyle = Oblique;
		return true;
	}
}
