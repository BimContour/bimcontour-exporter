using System;

namespace PdfSharp.Pdf;

[Flags]
internal enum PdfOutlineStyle
{
	Regular = 0,
	Italic = 1,
	Bold = 2,
	BoldItalic = Italic | Bold
}
