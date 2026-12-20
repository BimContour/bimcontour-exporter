using System.Collections.Generic;
using PdfSharp.Drawing;
using PdfSharp.Fonts.Internal;
using PdfSharp.Internal;

namespace PdfSharp.Fonts;

internal static class PlatformFontResolver
{
	private static readonly IFontResolver CoreBuildFontResolver = new CoreBuildFontResolver();

	public static FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
	{
		FontFactory.CheckInvocationOfPlatformFontResolver();
		FontResolvingOptions fontResolvingOptions = new FontResolvingOptions(FontHelper.CreateStyle(bold, italic));
		return ResolveTypeface(familyName, fontResolvingOptions, XGlyphTypeface.ComputeGtfKey(familyName, fontResolvingOptions));
	}

	internal static FontResolverInfo? ResolveTypeface(string familyName, FontResolvingOptions fontResolvingOptions, string typefaceKey)
	{
		if (string.IsNullOrEmpty(typefaceKey))
		{
			typefaceKey = XGlyphTypeface.ComputeGtfKey(familyName, fontResolvingOptions);
		}
		if (FontFactory.TryGetFontResolverInfoByTypefaceKey(typefaceKey, out FontResolverInfo info))
		{
			return info;
		}
		return TryCoreBuildFontResolver(familyName, fontResolvingOptions, typefaceKey);
	}

	internal static FontResolverInfo? TryCoreBuildFontResolver(string familyName, FontResolvingOptions fontResolvingOptions, string typefaceKey)
	{
		if (string.IsNullOrEmpty(typefaceKey))
		{
			typefaceKey = XGlyphTypeface.ComputeGtfKey(familyName, fontResolvingOptions);
		}
		_ = fontResolvingOptions.FontStyle;
		Dictionary<string, FontResolverInfo> fontResolverInfosByName = Globals.Global.Fonts.FontResolverInfosByName;
		_ = Globals.Global.Fonts.FontSourcesByName;
		if (fontResolverInfosByName.TryGetValue(typefaceKey, out FontResolverInfo _))
		{
			return null;
		}
		FontResolverInfo fontResolverInfo = CoreBuildFontResolver.ResolveTypeface(familyName, fontResolvingOptions.IsBold, fontResolvingOptions.IsItalic);
		if (fontResolverInfo == null)
		{
			return null;
		}
		fontResolverInfo.GetType();
		FontFactory.RegisterResolverResult(CoreBuildFontResolver, familyName, fontResolvingOptions, fontResolverInfo, typefaceKey);
		return fontResolverInfo;
	}
}
