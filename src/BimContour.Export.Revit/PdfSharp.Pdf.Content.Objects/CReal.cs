using System.Diagnostics;
using System.Globalization;

namespace PdfSharp.Pdf.Content.Objects;

[DebuggerDisplay("({Value})")]
internal class CReal : CNumber
{
	public double Value { get; set; }

	public new CReal Clone()
	{
		return (CReal)Copy();
	}

	public override string ToString()
	{
		return Value.ToString("0.0#########", CultureInfo.InvariantCulture);
	}

	internal override void WriteObject(ContentWriter writer)
	{
		writer.WriteRaw(ToString() + " ");
	}
}
