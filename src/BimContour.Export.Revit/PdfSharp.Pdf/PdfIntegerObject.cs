using System.Diagnostics;
using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfIntegerObject : PdfNumberObject
{
	public int Value { get; }

	public PdfIntegerObject()
	{
	}

	public PdfIntegerObject(int value)
	{
		Value = value;
	}

	public PdfIntegerObject(PdfDocument document, int value)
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
