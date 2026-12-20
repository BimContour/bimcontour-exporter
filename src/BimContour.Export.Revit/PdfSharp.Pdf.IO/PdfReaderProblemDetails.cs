namespace PdfSharp.Pdf.IO;

internal class PdfReaderProblemDetails
{
	public PdfReaderProblemType Type { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public string Behavior { get; set; }
}
