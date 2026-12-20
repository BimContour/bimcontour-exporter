using System.Diagnostics;
using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfLongIntegerObject : PdfNumberObject
{
	public long Value { get; }

	public PdfLongIntegerObject()
	{
	}

	public PdfLongIntegerObject(long value)
	{
		Value = value;
	}

	public PdfLongIntegerObject(PdfDocument document, long value)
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
