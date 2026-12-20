using System;
using System.Text;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Fonts.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Fonts.OpenType;

internal sealed class OpenTypeDescriptor : FontDescriptor
{
	internal OpenTypeFontFace FontFace;

	public int[] Widths;

	public override bool IsBoldFace => FontFace.os2.IsBold;

	public override bool IsItalicFace => FontFace.os2.IsItalic;

	public bool IsSymbolFont => FontFace.cmap.symbol;

	public OpenTypeDescriptor(string fontDescriptorKey, XFont font)
		: base(fontDescriptorKey)
	{
		try
		{
			FontFace = font.GlyphTypeface.FontFace;
			FontName2 = font.Name;
			Initialize();
		}
		catch
		{
			throw;
		}
	}

	public OpenTypeDescriptor(string fontDescriptorKey, XGlyphTypeface glyphTypeface)
		: base(fontDescriptorKey)
	{
		try
		{
			FontFace = glyphTypeface.FontFace;
			FontName2 = glyphTypeface.FaceName;
			Initialize();
		}
		catch
		{
			throw;
		}
	}

	internal OpenTypeDescriptor(string fontDescriptorKey, string idName, byte[] fontData)
		: base(fontDescriptorKey)
	{
		try
		{
			FontFace = new OpenTypeFontFace(fontData, idName);
			if (idName.Contains("XPS-Font-") && FontFace.name != null && FontFace.name.Name.Length != 0)
			{
				string text = "";
				if (idName.IndexOf("+", StringComparison.Ordinal) == 6)
				{
					text = idName.Substring(0, 6);
				}
				idName = text + "+" + FontFace.name.Name;
				if (FontFace.name.Style.Length != 0)
				{
					idName = idName + "," + FontFace.name.Style;
				}
			}
			FontName2 = idName;
			Initialize();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void Initialize()
	{
		ItalicAngle = FontFace.post.italicAngle;
		XMin = FontFace.head.xMin;
		YMin = FontFace.head.yMin;
		XMax = FontFace.head.xMax;
		YMax = FontFace.head.yMax;
		UnderlinePosition = FontFace.post.underlinePosition;
		UnderlineThickness = FontFace.post.underlineThickness;
		StrikeoutPosition = FontFace.os2.yStrikeoutPosition;
		StrikeoutSize = FontFace.os2.yStrikeoutSize;
		StemV = 0;
		UnitsPerEm = FontFace.head.unitsPerEm;
		bool flag = FontFace.os2.sTypoAscender == 0 && FontFace.os2.sTypoDescender == 0 && FontFace.os2.sTypoLineGap == 0;
		bool flag2 = (FontFace.os2.fsSelection & 0x80) != 0;
		if (!flag & flag2)
		{
			int sTypoAscender = FontFace.os2.sTypoAscender;
			int sTypoDescender = FontFace.os2.sTypoDescender;
			int sTypoLineGap = FontFace.os2.sTypoLineGap;
			Ascender = sTypoAscender + sTypoLineGap;
			Descender = -sTypoDescender;
			LineSpacing = sTypoAscender + sTypoLineGap - sTypoDescender;
		}
		else
		{
			int ascender = FontFace.hhea.ascender;
			int num = Math.Abs(FontFace.hhea.descender);
			int num2 = Math.Max((short)0, FontFace.hhea.lineGap);
			if (!flag)
			{
				int usWinAscent = FontFace.os2.usWinAscent;
				int num3 = Math.Abs(FontFace.os2.usWinDescent);
				Ascender = usWinAscent;
				Descender = num3;
				LineSpacing = Math.Max(num2 + ascender + num, usWinAscent + num3);
			}
			else
			{
				Ascender = ascender;
				Descender = num;
				LineSpacing = ascender + num + num2;
			}
		}
		int num4 = Ascender + Descender;
		_ = UnitsPerEm;
		int leading = LineSpacing - num4;
		Leading = leading;
		if (FontFace.os2.version >= 2 && FontFace.os2.sCapHeight != 0)
		{
			CapHeight = FontFace.os2.sCapHeight;
		}
		else
		{
			CapHeight = Ascender;
		}
		if (FontFace.os2.version >= 2 && FontFace.os2.sxHeight != 0)
		{
			XHeight = FontFace.os2.sxHeight;
		}
		else
		{
			XHeight = (int)(0.66 * (double)Ascender);
		}
		Encoding winAnsiEncoding = PdfEncoders.WinAnsiEncoding;
		_ = Encoding.Unicode;
		byte[] array = new byte[256];
		bool isSymbolFont = IsSymbolFont;
		Widths = new int[256];
		for (int i = 0; i < 256; i++)
		{
			array[i] = (byte)i;
			char ch = (char)i;
			if (isSymbolFont)
			{
				ch = RemapSymbolChar(ch);
			}
			else
			{
				string text = winAnsiEncoding.GetString(array, i, 1);
				if (text.Length != 0)
				{
					ch = text[0];
				}
			}
			ushort glyphIndex = BmpCodepointToGlyphIndex(ch);
			Widths[i] = GlyphIndexToPdfWidth(glyphIndex);
		}
	}

	internal int DesignUnitsToPdf(double value)
	{
		return (int)Math.Round(value * 1000.0 / (double)(int)FontFace.head.unitsPerEm);
	}

	public ushort BmpCodepointToGlyphIndex(char ch)
	{
		CMap4 cmap = FontFace.cmap.cmap4;
		int num = cmap.segCountX2 / 2;
		int i;
		for (i = 0; i < num && ch > cmap.endCount[i]; i++)
		{
		}
		if (i == num)
		{
			return 0;
		}
		if (ch < cmap.startCount[i])
		{
			return 0;
		}
		if (cmap.idRangeOffs[i] == 0)
		{
			return (ushort)((ch + cmap.idDelta[i]) & 0xFFFF);
		}
		int num2 = cmap.idRangeOffs[i] / 2 + (ch - cmap.startCount[i]) - (num - i);
		ushort num3 = cmap.glyphIdArray[num2];
		if (num3 == 0)
		{
			return 0;
		}
		return (ushort)((num3 + cmap.idDelta[i]) & 0xFFFF);
	}

	public ushort SurrogatePairToGlyphIndex(char highSurrogate, char lowSurrogate)
	{
		if (FontFace.cmap.cmap12 == null)
		{
			return 0;
		}
		int codePoint = char.ConvertToUtf32(highSurrogate, lowSurrogate);
		return CodepointToGlyphIndex(codePoint);
	}

	public ushort CodepointToGlyphIndex(int codePoint)
	{
		if (codePoint <= 65535)
		{
			PdfSharpLogHost.FontManagementLogger.LogWarning("For code points from the BMP call BmpCharacterToGlyphID directly.");
			return BmpCodepointToGlyphIndex((char)codePoint);
		}
		CMap12 cmap = FontFace.cmap.cmap12;
		if (cmap == null)
		{
			return 0;
		}
		int i;
		for (i = 0; i < cmap.groups.Length && codePoint > cmap.groups[i].endCharCode; i++)
		{
		}
		if (i == cmap.groups.Length)
		{
			return 0;
		}
		if (codePoint < cmap.groups[i].startCharCode)
		{
			return 0;
		}
		return (ushort)(cmap.groups[i].startGlyphIndex + codePoint - cmap.groups[i].startCharCode);
	}

	public int GlyphIndexToPdfWidth(ushort glyphIndex)
	{
		try
		{
			ushort numberOfHMetrics = FontFace.hhea.numberOfHMetrics;
			ushort unitsPerEm = FontFace.head.unitsPerEm;
			if (glyphIndex >= numberOfHMetrics)
			{
				glyphIndex = (ushort)(numberOfHMetrics - 1);
			}
			int advanceWidth = FontFace.hmtx.Metrics[glyphIndex].advanceWidth;
			if (unitsPerEm == 1000)
			{
				return advanceWidth;
			}
			return advanceWidth * 1000 / unitsPerEm;
		}
		catch (Exception)
		{
			PdfSharpLogHost.FontManagementLogger.LogError("Invalid glyph index hmtx: 0x{Glyph:X4}", glyphIndex);
			throw;
		}
	}

	public double GlyphIndexToEmWidth(uint glyphIndex, double emSize)
	{
		try
		{
			uint numberOfHMetrics = FontFace.hhea.numberOfHMetrics;
			int unitsPerEm = FontFace.head.unitsPerEm;
			if (glyphIndex >= numberOfHMetrics)
			{
				glyphIndex = numberOfHMetrics - 1;
			}
			return (double)(int)FontFace.hmtx.Metrics[glyphIndex].advanceWidth * emSize / (double)unitsPerEm;
		}
		catch (Exception exception)
		{
			PdfSharpLogHost.Logger.LogError(exception, "Error calculating em-size for glyph 0x{Glyph:X4}.", glyphIndex);
			throw;
		}
	}

	public int GlyphIndexToWidth(int glyphIndex)
	{
		try
		{
			int numberOfHMetrics = FontFace.hhea.numberOfHMetrics;
			if (glyphIndex >= numberOfHMetrics)
			{
				glyphIndex = numberOfHMetrics - 1;
			}
			return FontFace.hmtx.Metrics[glyphIndex].advanceWidth;
		}
		catch (Exception exception)
		{
			PdfSharpLogHost.Logger.LogError(exception, "Error find advance width for glyph 0x{Glyph:X4}.", glyphIndex);
			throw;
		}
	}

	public CodePointGlyphIndexPair[] GlyphIndicesFromString(string s, bool useAnsiCharactersOnly = false)
	{
		if (string.IsNullOrEmpty(s))
		{
			return Array.Empty<CodePointGlyphIndexPair>();
		}
		int[] codePoints = UnicodeHelper.Utf32FromString(s, coerceAnsi: false, 63);
		return GlyphIndicesFromCodePoints(codePoints);
	}

	public CodePointGlyphIndexPair[] GlyphIndicesFromCodePoints(int[] codePoints, bool useAnsiCharactersOnly = false)
	{
		if (codePoints == null)
		{
			return Array.Empty<CodePointGlyphIndexPair>();
		}
		int num = codePoints.Length;
		if (num == 0)
		{
			return Array.Empty<CodePointGlyphIndexPair>();
		}
		CodePointGlyphIndexPair[] array = new CodePointGlyphIndexPair[num];
		int num2 = 0;
		if (IsSymbolFont)
		{
			for (int i = 0; i < num; i++)
			{
				ref CodePointGlyphIndexPair reference = ref array[num2++];
				int num3 = codePoints[i];
				char c = (char)num3;
				if ((c & 0xFF00) != 0)
				{
					PdfSharpLogHost.FontManagementLogger.LogDebug("Unexpected character found for symbol font: 0x{Char:X2}", c);
				}
				reference.CodePoint = num3;
				reference.GlyphIndex = BmpCodepointToGlyphIndex(c);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				ref CodePointGlyphIndexPair reference2 = ref array[num2++];
				reference2.CodePoint = codePoints[j];
				reference2.GlyphIndex = ((reference2.CodePoint < 65536) ? BmpCodepointToGlyphIndex((char)reference2.CodePoint) : CodepointToGlyphIndex(reference2.CodePoint));
			}
		}
		return array;
	}

	public char RemapSymbolChar(char ch)
	{
		if (ch > 'ÿ' && (uint)(ch - 61440) > 255u)
		{
			int num = ch;
			string text = num.ToString("x4");
			PdfSharpLogHost.FontManagementLogger.LogError("Character 0u{char} of a symbol font is not in valid range.", text);
		}
		return (char)(ch | (FontFace.os2.usFirstCharIndex & 0xFF00));
	}
}
