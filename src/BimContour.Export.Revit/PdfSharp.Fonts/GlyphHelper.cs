using PdfSharp.Drawing;

namespace PdfSharp.Fonts;

internal static class GlyphHelper
{
	public static ushort GlyphIndexFromCodePoint(int codePoint, XFont font)
	{
		if (codePoint >= 65536)
		{
			return font.OpenTypeDescriptor.CodepointToGlyphIndex(codePoint);
		}
		return font.OpenTypeDescriptor.BmpCodepointToGlyphIndex((char)codePoint);
	}

	public static CodePointGlyphIndexPair[] GlyphIndicesFromString(string s, XFont font)
	{
		return font.OpenTypeDescriptor.GlyphIndicesFromString(s);
	}
}
