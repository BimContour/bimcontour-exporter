using System;
using PdfSharp.Fonts;
using PdfSharp.WPFonts;

namespace PdfSharp.Snippets.Font;

internal class SegoeWpFontResolver : IFontResolver, IFontResolverMarker
{
	public static class FamilyNames
	{
		public const string SegoeWPLight = "segoe wp light";

		public const string SegoeWPSemilight = "segoe wp semilight";

		public const string SegoeWP = "segoe wp";

		public const string SegoeWPSemibold = "segoe wp semibold";

		public const string SegoeWPBold = "segoe wp bold";

		public const string SegoeWPBlack = "segoe wp black";
	}

	private static class FaceNames
	{
		public const string SegoeWPLight = "SegoeWPLight";

		public const string SegoeWPSemilight = "SegoeWPSemilight";

		public const string SegoeWP = "SegoeWP";

		public const string SegoeWPSemibold = "SegoeWPSemibold";

		public const string SegoeWPBold = "SegoeWPBold";

		public const string SegoeWPBlack = "SegoeWPBlack";
	}

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		string text = familyName.ToLowerInvariant();
		if (text.StartsWith("segoe wp", StringComparison.Ordinal))
		{
			string faceName;
			switch (text)
			{
			case "segoe wp light":
				if (!isBold)
				{
					faceName = "SegoeWPLight";
					break;
				}
				goto case "segoe wp semilight";
			case "segoe wp semilight":
				faceName = "SegoeWPSemilight";
				break;
			case "segoe wp":
				if (!isBold)
				{
					faceName = "SegoeWP";
					break;
				}
				goto IL_0091;
			case "segoe wp semibold":
				faceName = "SegoeWPSemibold";
				break;
			case "segoe wp bold":
				if (!isBold)
				{
					goto IL_0091;
				}
				goto case "segoe wp black";
			case "segoe wp black":
				faceName = "SegoeWPBlack";
				break;
			default:
				{
					return null;
				}
				IL_0091:
				faceName = "SegoeWPBold";
				break;
			}
			return new FontResolverInfo(faceName, mustSimulateBold: false, isItalic);
		}
		return PlatformFontResolver.ResolveTypeface(familyName, isBold, isItalic);
	}

	public byte[]? GetFont(string faceName)
	{
		return faceName switch
		{
			"SegoeWPLight" => FontDataHelper.SegoeWPLight, 
			"SegoeWPSemilight" => FontDataHelper.SegoeWPSemilight, 
			"SegoeWP" => FontDataHelper.SegoeWP, 
			"SegoeWPSemibold" => FontDataHelper.SegoeWPSemibold, 
			"SegoeWPBold" => FontDataHelper.SegoeWPBold, 
			"SegoeWPBlack" => FontDataHelper.SegoeWPBlack, 
			_ => null, 
		};
	}
}
