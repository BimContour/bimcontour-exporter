using PdfSharp.Fonts;

namespace PdfSharp.Snippets.Font;

internal class ExoticFontsFontResolver : IFontResolver, IFontResolverMarker
{
	private static class FamilyNames
	{
		public const string Oblivious = "oblivious";

		public const string XFiles = "xfiles";
	}

	private static class FaceNames
	{
		public const string Oblivious = "Oblivious";

		public const string XFiles = "XFiles";
	}

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		bool mustSimulateItalic = isItalic;
		string text = null;
		string text2 = familyName.ToLower();
		if (!(text2 == "oblivious"))
		{
			if (text2 == "xfiles")
			{
				text = "XFiles";
			}
		}
		else
		{
			text = "Oblivious";
		}
		if (text != null)
		{
			return new FontResolverInfo(text, mustSimulateBold: false, mustSimulateItalic);
		}
		return null;
	}

	public byte[]? GetFont(string faceName)
	{
		if (!(faceName == "Oblivious"))
		{
			if (faceName == "XFiles")
			{
				return ExoticFontsDataHelper.XFiles;
			}
			return null;
		}
		return ExoticFontsDataHelper.Oblivious;
	}
}
