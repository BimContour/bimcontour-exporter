using System;

namespace PdfSharp.Pdf;

[Flags]
internal enum PdfStringEncoding
{
	RawEncoding = 0,
	StandardEncoding = 1,
	PDFDocEncoding = 2,
	WinAnsiEncoding = StandardEncoding | PDFDocEncoding,
	MacRomanEncoding = 5,
	MacExpertEncoding = MacRomanEncoding,
	Unicode = 6
}
