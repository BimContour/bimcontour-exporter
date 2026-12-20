using System;

namespace PdfSharp.Drawing;

[Flags]
internal enum XFontStyleEx
{
	Regular = 0,
	Bold = 1,
	Italic = 2,
	BoldItalic = Bold | Italic,
	Underline = 4,
	Strikeout = 8
}
