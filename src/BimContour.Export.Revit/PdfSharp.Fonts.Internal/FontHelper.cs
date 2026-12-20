using System;
using PdfSharp.Drawing;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Fonts.Internal;

internal static class FontHelper
{
	public static XSize MeasureString(CodePointGlyphIndexPair[] codeRun, XFont font)
	{
		int num = codeRun.Length;
		if (num == 0)
		{
			return default;
		}
		OpenTypeDescriptor openTypeDescriptor = font.OpenTypeDescriptor;
		XSize result = new XSize
		{
			Height = (double)(openTypeDescriptor.Ascender + openTypeDescriptor.Descender) * font.Size / (double)font.UnitsPerEm
		};
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			ushort glyphIndex = codeRun[i].GlyphIndex;
			num2 += openTypeDescriptor.GlyphIndexToWidth(glyphIndex);
		}
		result.Width = (double)num2 * font.Size / (double)openTypeDescriptor.UnitsPerEm;
		if ((font.GlyphTypeface.StyleSimulations & XStyleSimulations.BoldSimulation) == XStyleSimulations.BoldSimulation)
		{
			result.Width += (double)num * font.Size * 0.02;
		}
		return result;
	}

	public static XTypeface CreateTypeface(XFontFamily family, XFontStyleEx style)
	{
		XFontStyle style2 = XFontStyle.FromGdiFontStyle(style);
		XFontWeight weight = XFontWeight.FromGdiFontStyle(style);
		return new XTypeface(family, style2, weight, XFontStretches.Normal);
	}

	public static ulong CalcChecksum(byte[] buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		uint num = 0u;
		uint num2 = 0u;
		int num3 = buffer.Length;
		int num4 = 0;
		while (num3 > 0)
		{
			int num5 = 3800;
			if (num5 > num3)
			{
				num5 = num3;
			}
			num3 -= num5;
			while (--num5 >= 0)
			{
				num += buffer[num4++];
				num2 += num;
			}
			num %= 65521;
			num2 %= 65521;
		}
		ulong num6 = ((ulong)num2 << 16) | num;
		uint num7 = (uint)buffer.Length;
		return (num6 << 32) | num7;
	}

	public static XFontStyleEx CreateStyle(bool isBold, bool isItalic)
	{
		return (XFontStyleEx)((isBold ? 1 : 0) | (isItalic ? 2 : 0));
	}

	public static int CountGlyphs(XFont font)
	{
		int num = 0;
		for (int i = 0; i < 1114111; i++)
		{
			if ((i < 53248 || i > 57343) && GlyphHelper.GlyphIndexFromCodePoint(i, font) != 0)
			{
				num++;
			}
		}
		return num;
	}
}
