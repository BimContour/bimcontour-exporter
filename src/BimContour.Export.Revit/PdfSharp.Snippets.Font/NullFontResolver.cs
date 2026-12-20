using System;
using PdfSharp.Fonts;

namespace PdfSharp.Snippets.Font;

internal class NullFontResolver : IFontResolver, IFontResolverMarker
{
	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		return null;
	}

	public byte[]? GetFont(string faceName)
	{
		return Array.Empty<byte>();
	}
}
