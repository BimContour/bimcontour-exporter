namespace PdfSharp.Fonts;

internal interface IFontResolver : IFontResolverMarker
{
	FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic);

	byte[]? GetFont(string faceName);
}
