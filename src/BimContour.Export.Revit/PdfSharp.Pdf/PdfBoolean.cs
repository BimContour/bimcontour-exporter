using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfBoolean : PdfItem
{
	public static readonly PdfBoolean True = new PdfBoolean(value: true);

	public static readonly PdfBoolean False = new PdfBoolean(value: false);

	public bool Value { get; }

	public PdfBoolean()
	{
	}

	public PdfBoolean(bool value)
	{
		Value = value;
	}

	public override string ToString()
	{
		if (!Value)
		{
			return bool.FalseString;
		}
		return bool.TrueString;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}
}
