using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf;

internal sealed class PdfLiteral : PdfItem
{
	public string Value { get; } = "";

	public PdfLiteral()
	{
	}

	public PdfLiteral(string value)
	{
		Value = value;
	}

	public PdfLiteral(string format, params object[] args)
	{
		Value = PdfEncoders.Format(format, args);
	}

	public static PdfLiteral FromMatrix(XMatrix matrix)
	{
		return new PdfLiteral("[" + PdfEncoders.ToString(matrix) + "]");
	}

	public override string ToString()
	{
		return Value;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}
}
