using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

internal sealed class PdfRealObject : PdfNumberObject
{
	public double Value { get; set; }

	public PdfRealObject()
	{
	}

	public PdfRealObject(double value)
	{
		Value = value;
	}

	public PdfRealObject(PdfDocument document, double value)
		: base(document)
	{
		Value = value;
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture);
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteBeginObject(this);
		writer.Write(Value);
		writer.WriteEndObject();
	}
}
