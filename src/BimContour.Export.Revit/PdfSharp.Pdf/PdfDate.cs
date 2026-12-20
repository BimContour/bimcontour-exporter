using System;
using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfDate : PdfItem
{
	public DateTime Value { get; }

	public PdfDate()
	{
	}

	public PdfDate(string value)
	{
		Value = Parser.ParseDateTime(value, DateTime.MinValue);
	}

	public PdfDate(DateTime value)
	{
		Value = value;
	}

	public override string ToString()
	{
		string arg = Value.ToString("zzz").Replace(':', '\'');
		return $"D:{Value:yyyyMMddHHmmss}{arg}'";
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteDocString(ToString());
	}
}
