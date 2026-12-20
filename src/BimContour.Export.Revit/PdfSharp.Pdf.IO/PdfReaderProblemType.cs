namespace PdfSharp.Pdf.IO;

internal enum PdfReaderProblemType
{
	InvalidObjectReference = 1,
	InvalidStreamLength,
	UnreachableStreamLength,
	MultipleObjectId
}
