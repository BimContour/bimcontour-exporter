namespace PdfSharp.Pdf;

internal abstract class PdfNumber : PdfItem
{
	public bool IsInteger { get; protected set; }

	public bool IsLongInteger { get; protected set; }

	public bool IsReal { get; protected set; }
}
