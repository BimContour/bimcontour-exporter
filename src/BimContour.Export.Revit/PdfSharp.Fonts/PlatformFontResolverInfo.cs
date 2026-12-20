namespace PdfSharp.Fonts;

internal class PlatformFontResolverInfo : FontResolverInfo
{
	public PlatformFontResolverInfo(string faceName, bool mustSimulateBold, bool mustSimulateItalic)
		: base(faceName, mustSimulateBold, mustSimulateItalic)
	{
	}
}
