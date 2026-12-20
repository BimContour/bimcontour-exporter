using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfStringObject : PdfObject
{
	private PdfStringFlags _flags;

	private string _value = "";

	public int Length
	{
		get
		{
			if (_value != null)
			{
				return _value.Length;
			}
			return 0;
		}
	}

	public PdfStringEncoding Encoding
	{
		get
		{
			return (PdfStringEncoding)(_flags & PdfStringFlags.EncodingMask);
		}
		set
		{
			_flags = (PdfStringFlags)((int)(_flags & ~PdfStringFlags.EncodingMask) | (int)(value & (PdfStringEncoding)0xF));
		}
	}

	public bool HexLiteral
	{
		get
		{
			return (_flags & PdfStringFlags.HexLiteral) != 0;
		}
		set
		{
			_flags = (value ? (_flags | PdfStringFlags.HexLiteral) : (_flags & ~PdfStringFlags.HexLiteral));
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value ?? "";
		}
	}

	public PdfStringObject()
	{
		_flags = PdfStringFlags.RawEncoding;
	}

	public PdfStringObject(PdfDocument document, string value)
		: base(document)
	{
		_value = value;
		_flags = PdfStringFlags.RawEncoding;
	}

	public PdfStringObject(string value, PdfStringEncoding encoding)
	{
		_value = value;
		_flags = (PdfStringFlags)encoding;
	}

	internal PdfStringObject(string value, PdfStringFlags flags)
	{
		_value = value;
		_flags = flags;
	}

	internal byte[] GetRawBytes()
	{
		return PdfString.ToRawBytes(_value);
	}

	internal void SetRawBytes(byte[] value, PdfStringEncoding? encoding = null)
	{
		_value = PdfString.FromRawBytes(value, ref _flags, encoding);
	}

	internal bool TryRereadAsUnicode()
	{
		return PdfString.TryRereadAsUnicode(ref _value, ref _flags);
	}

	public override string ToString()
	{
		return Value;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteBeginObject(this);
		writer.Write(new PdfString(_value, _flags));
		writer.WriteEndObject();
	}
}
