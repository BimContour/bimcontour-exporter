using System;

namespace PdfSharp.Pdf.IO;

internal enum PdfDocumentOpenMode
{
	Modify,
	Import,
	[Obsolete("ReadOnly is not implemented, use Import instead.")]
	ReadOnly,
	[Obsolete("InformationOnly is not implemented, use Import instead.")]
	InformationOnly
}
