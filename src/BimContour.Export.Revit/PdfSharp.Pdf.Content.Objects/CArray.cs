using System.Diagnostics;

namespace PdfSharp.Pdf.Content.Objects;

[DebuggerDisplay("(count={Count})")]
internal class CArray : CSequence
{
	public new CArray Clone()
	{
		return (CArray)Copy();
	}

	public override string ToString()
	{
		return "[" + base.ToString() + "]";
	}

	internal override void WriteObject(ContentWriter writer)
	{
		writer.WriteRaw(ToString());
	}
}
