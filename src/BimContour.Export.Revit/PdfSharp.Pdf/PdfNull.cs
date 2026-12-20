using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

internal sealed class PdfNull : PdfItem
{
	public static readonly PdfNull Value = new PdfNull();

	private PdfNull()
	{
	}

	public override string ToString()
	{
		return "null";
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteRaw(" null ");
	}
}
