using System;
using PdfSharp.Fonts;
using PdfSharp.WPFonts;

namespace PdfSharp.Quality;

internal class DefaultFontResolver_unused : IFontResolver, IFontResolverMarker
{
	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		switch (familyName.ToLower())
		{
		case "segoe wp light":
			return new FontResolverInfo("SegoeWPLight#");
		case "segoe wp semilight":
			return new FontResolverInfo("SegoeWPSemilight#");
		case "segoe wp":
			if (isBold)
			{
				return new FontResolverInfo("SegoeWP#b");
			}
			return new FontResolverInfo("SegoeWP#");
		case "segoe wp semibold":
			return new FontResolverInfo("SegoeWPSemiBold#");
		case "segoe wp black":
			return new FontResolverInfo("SegoeWPBlack#");
		default:
			return PlatformFontResolver.ResolveTypeface(familyName, isBold, isItalic);
		}
	}

	public byte[] GetFont(string faceName)
	{
		return faceName switch
		{
			"SegoeWPLight#" => FontDataHelper.SegoeWPLight, 
			"SegoeWPSemilight#" => FontDataHelper.SegoeWPSemilight, 
			"SegoeWP#" => FontDataHelper.SegoeWP, 
			"SegoeWP#b" => FontDataHelper.SegoeWPBold, 
			"SegoeWPSemiBold#" => FontDataHelper.SegoeWPSemibold, 
			"SegoeWPBlack#" => FontDataHelper.SegoeWPBlack, 
			_ => throw new ArgumentException("'" + faceName + "' is not a known face name."), 
		};
	}
}
