namespace PdfSharp.Pdf.IO;

internal class PdfReaderOptions
{
	public PdfReaderProblemBehavior InvalidStreamLength { get; set; }

	public PdfReaderProblemBehavior ReferenceToUndefinedObject { get; set; }

	public PdfReaderProblemBehavior IssuesWithDecryption { get; set; }

	public ReaderProblemDelegate? ReaderProblemCallback { get; set; }
}
