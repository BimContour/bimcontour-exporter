using System;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Internal;

internal static class ParserDiagnostics
{
	public static void ThrowParserException(string message)
	{
		throw new PdfReaderException(message);
	}

	public static void ThrowParserException(string message, Exception innerException)
	{
		throw new PdfReaderException(message, innerException);
	}

	public static void HandleUnexpectedCharacter(char ch, string dump)
	{
		ThrowParserException(FormattableString.Invariant($"Unexpected character '0x{ch:x4}' in PDF stream. The file may be corrupted. ") + "If you think this is a bug in PDFsharp, please send us your PDF file (issues (at) pdfsharp.net).\n" + dump);
	}

	public static void HandleUnexpectedToken(string token, string dump)
	{
		ThrowParserException(FormattableString.Invariant($"Unexpected token '{token}' in PDF stream. The file may be corrupted. ") + "If you think this is a bug in PDFsharp, please send us your PDF file (issues (at) pdfsharp.net).\n" + dump);
	}

	public static void CannotFindEndOfStream(PdfDictionary dict)
	{
		ThrowParserException($"Cannot find end of stream in object '{dict.ObjectID}'.");
	}
}
