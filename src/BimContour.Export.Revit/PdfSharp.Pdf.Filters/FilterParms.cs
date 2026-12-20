namespace PdfSharp.Pdf.Filters;

internal class FilterParms
{
	public PdfDictionary? DecodeParms { get; private set; }

	public FilterParms(PdfDictionary? decodeParms)
	{
		DecodeParms = decodeParms;
	}
}
