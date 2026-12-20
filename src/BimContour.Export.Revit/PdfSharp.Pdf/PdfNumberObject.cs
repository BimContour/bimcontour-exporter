namespace PdfSharp.Pdf;

internal abstract class PdfNumberObject : PdfObject
{
	protected PdfNumberObject()
	{
	}

	protected PdfNumberObject(PdfDocument document)
		: base(document)
	{
	}
}
