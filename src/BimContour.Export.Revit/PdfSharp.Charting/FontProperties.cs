using System;

namespace PdfSharp.Charting;

[Flags]
internal enum FontProperties
{
	None = 0,
	Name = 1,
	Size = 2,
	Bold = 4,
	Italic = 8,
	Underline = 0x10,
	Color = 0x20,
	Border = 0x40,
	Superscript = 0x80,
	Subscript = 0x100
}
