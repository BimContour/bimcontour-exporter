using System;
using PdfSharp.Fonts;

namespace PdfSharp.Snippets.Font;

internal class TestXFilesFontResolver3 : IFontResolver, IFontResolverMarker
{
	private const string XFiles = "xfiles";

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		bool mustSimulateItalic = isItalic;
		if (familyName.Equals("xfiles", StringComparison.OrdinalIgnoreCase))
		{
			return new FontResolverInfo("xfiles", mustSimulateBold: false, mustSimulateItalic);
		}
		throw new ArgumentException("Illegal exception in font resolver.");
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
