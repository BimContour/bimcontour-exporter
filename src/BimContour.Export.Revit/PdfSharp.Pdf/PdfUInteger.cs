using System;
using System.Diagnostics;
using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
[Obsolete("This class is deprecated and will be removed.")]
internal sealed class PdfUInteger : PdfNumber, IConvertible
{
	public uint Value { get; }

	public PdfUInteger()
	{
		IsInteger = true;
	}

	public PdfUInteger(uint value)
	{
		IsInteger = true;
		Value = value;
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture);
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}

	public ulong ToUInt64(IFormatProvider? provider)
	{
		return Convert.ToUInt64(Value);
	}

	public sbyte ToSByte(IFormatProvider? provider)
	{
		throw new InvalidCastException();
	}

	public double ToDouble(IFormatProvider? provider)
	{
		return Value;
	}

	public DateTime ToDateTime(IFormatProvider? provider)
	{
		return default;
	}

	public float ToSingle(IFormatProvider? provider)
	{
		return Value;
	}

	public bool ToBoolean(IFormatProvider? provider)
	{
		return Convert.ToBoolean(Value);
	}

	public int ToInt32(IFormatProvider? provider)
	{
		return Convert.ToInt32(Value);
	}

	public ushort ToUInt16(IFormatProvider? provider)
	{
		return Convert.ToUInt16(Value);
	}

	public short ToInt16(IFormatProvider? provider)
	{
		return Convert.ToInt16(Value);
	}

	string IConvertible.ToString(IFormatProvider? provider)
	{
		return Value.ToString(provider);
	}

	public byte ToByte(IFormatProvider? provider)
	{
		return Convert.ToByte(Value);
	}

	public char ToChar(IFormatProvider? provider)
	{
		return Convert.ToChar(Value);
	}

	public long ToInt64(IFormatProvider? provider)
	{
		return Value;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Int32;
	}

	public decimal ToDecimal(IFormatProvider? provider)
	{
		return Value;
	}

	public object ToType(Type conversionType, IFormatProvider? provider)
	{
		throw new NotImplementedException("ToType");
	}

	public uint ToUInt32(IFormatProvider? provider)
	{
		return Convert.ToUInt32(Value);
	}
}
