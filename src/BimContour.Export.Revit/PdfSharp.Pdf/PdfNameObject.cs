using System;
using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfNameObject : PdfObject
{
	public string Value { get; set; }

	public PdfNameObject()
	{
		Value = "/";
	}

	public PdfNameObject(PdfDocument document, string value)
		: base(document)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value.Length == 0 || value[0] != '/')
		{
			throw new ArgumentException(PSSR.NameMustStartWithSlash);
		}
		Value = value;
	}

	public override bool Equals(object? obj)
	{
		return Value.Equals(obj);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public override string ToString()
	{
		return Value;
	}

	public static bool operator ==(PdfNameObject? name, string? str)
	{
		if ((object)name == null)
		{
			return str == null;
		}
		return name.Value == str;
	}

	public static bool operator !=(PdfNameObject? name, string? str)
	{
		return !(name == str);
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteBeginObject(this);
		writer.Write(new PdfName(Value));
		writer.WriteEndObject();
	}
}
