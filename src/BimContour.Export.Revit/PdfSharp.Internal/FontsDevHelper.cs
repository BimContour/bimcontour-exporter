using PdfSharp.Drawing;
using PdfSharp.Fonts;

namespace PdfSharp.Internal;

internal static class FontsDevHelper
{
	public static XFont CreateSpecialFont(string familyName, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions, XStyleSimulations styleSimulations)
	{
		return new XFont(familyName, emSize, style, pdfOptions, styleSimulations);
	}

	public static string GetFontCachesState()
	{
		return FontFactory.GetFontCachesState();
	}

	public static (string Stretch, string Weight) TryGetStretchAndWeight(XGlyphTypeface glyphTypeface)
	{
		string text = (glyphTypeface.IsBold ? " (bold)" : "");
		XFontStretch xFontStretch = XFontStretches.FontStretchFromFaceName(glyphTypeface.FaceName);
		XFontWeight xFontWeight = XFontWeights.FontWeightFromFaceName(glyphTypeface.FaceName);
		return (Stretch: xFontStretch.ToString(), Weight: xFontWeight.ToString() + text);
	}
}
