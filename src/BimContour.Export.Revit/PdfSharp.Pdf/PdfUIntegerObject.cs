using System;
using System.Diagnostics;
using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
[Obsolete("This class is deprecated and will be removed.")]
internal sealed class PdfUIntegerObject : PdfNumberObject
{
	public uint Value { get; }

	public PdfUIntegerObject()
	{
	}

	public PdfUIntegerObject(uint value)
	{
		Value = value;
	}

	public PdfUIntegerObject(PdfDocument document, uint value)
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
