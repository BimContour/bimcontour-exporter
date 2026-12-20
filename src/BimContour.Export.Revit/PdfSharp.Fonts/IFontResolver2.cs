using System;
using PdfSharp.Drawing;

namespace PdfSharp.Fonts;

internal interface IFontResolver2 : IFontResolverMarker
{
	FontResolverInfo? ResolveTypeface(string familyName, XFontStyle style, XFontWeight weight, XFontStretch stretch);

	ReadOnlyMemory<byte> GetFont(string faceName);
}
