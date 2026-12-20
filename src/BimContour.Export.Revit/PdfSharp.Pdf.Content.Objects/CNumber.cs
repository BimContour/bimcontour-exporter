namespace PdfSharp.Pdf.Content.Objects;

internal abstract class CNumber : CObject
{
	public new CNumber Clone()
	{
		return (CNumber)Copy();
	}
}
