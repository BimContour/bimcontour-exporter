using System;
using PdfSharp.Fonts;

namespace PdfSharp.Snippets.Font;

internal class TestXFilesFontResolver2 : IFontResolver, IFontResolverMarker
{
	private const string XFiles = "xfiles";

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		bool mustSimulateItalic = isItalic;
		if (familyName.Equals("xfiles", StringComparison.OrdinalIgnoreCase))
		{
			return new FontResolverInfo("xfiles", mustSimulateBold: false, mustSimulateItalic);
		}
		return PlatformFontResolver.ResolveTypeface(familyName, isBold, isItalic);
	}

	public byte[]? GetFont(string faceName)
	{
		if (faceName.Equals("xfiles", StringComparison.OrdinalIgnoreCase))
		{
			return ExoticFontsDataHelper.XFiles;
		}
		return null;
	}
}
