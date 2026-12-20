using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using PdfSharp.Logging;

namespace PdfSharp.Snippets.Font;

internal class FailsafeFontResolver : IFontResolver, IFontResolverMarker
{
	private static readonly SegoeWpFontResolver SegoeWpFontResolver = new SegoeWpFontResolver();

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		string text = familyName + (isBold ? " bold" : "") + (isItalic ? " italic" : "");
		FontResolverInfo? result = SegoeWpFontResolver.ResolveTypeface(isBold ? "segoe wp bold" : "segoe wp", isBold: false, isItalic);
		PdfSharpLogHost.FontManagementLogger.LogWarning(text + " was substituted by a SegoeWP font.");
		return result;
	}

	public byte[]? GetFont(string faceName)
	{
		PdfSharpLogHost.FontManagementLogger.LogInformation("Get font for '" + faceName + "'.");
		return SegoeWpFontResolver.GetFont(faceName);
	}
}
