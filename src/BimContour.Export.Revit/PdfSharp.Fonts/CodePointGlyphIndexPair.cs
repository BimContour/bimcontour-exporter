namespace PdfSharp.Fonts;

internal struct CodePointGlyphIndexPair(int codePoint, ushort glyphIndex)
{
	public int CodePoint = codePoint;

	public ushort GlyphIndex = glyphIndex;
}
