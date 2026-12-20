using System;

namespace PdfSharp.Pdf;

[Flags]
internal enum PdfStringFlags
{
	RawEncoding = 0,
	StandardEncoding = 1,
	PDFDocEncoding = 2,
	WinAnsiEncoding = StandardEncoding | PDFDocEncoding,
	MacRomanEncoding = 4,
	MacExpertEncoding = StandardEncoding | MacRomanEncoding,
	Unicode = PDFDocEncoding | MacRomanEncoding,
	EncodingMask = 0xF,
	HexLiteral = 0x80
}
