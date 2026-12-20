using System;
using System.Diagnostics;
using System.Globalization;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfReal : PdfNumber, IConvertible
{
	public double Value { get; }

	public PdfReal()
	{
		IsReal = true;
	}

	public PdfReal(double value)
	{
		if (value < -3.4028234663852886E+38 || value > 3.4028234663852886E+38)
		{
			bool flag = true;
		}
		else
		{
			bool flag = false;
		}
		IsReal = true;
		Value = value;
	}

	public override string ToString()
	{
		return Value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}

	ulong IConvertible.ToUInt64(IFormatProvider? provider)
	{
		return Convert.ToUInt64(Value);
	}

	sbyte IConvertible.ToSByte(IFormatProvider? provider)
	{
		throw new InvalidCastException();
	}

	double IConvertible.ToDouble(IFormatProvider? provider)
	{
		return Value;
	}

	DateTime IConvertible.ToDateTime(IFormatProvider? provider)
	{
		throw new InvalidCastException();
	}

	float IConvertible.ToSingle(IFormatProvider? provider)
	{
		return Convert.ToSingle(Value);
	}

	bool IConvertible.ToBoolean(IFormatProvider? provider)
	{
		return Convert.ToBoolean(Value);
	}

	int IConvertible.ToInt32(IFormatProvider? provider)
	{
		return Convert.ToInt32(Value);
	}

	ushort IConvertible.ToUInt16(IFormatProvider? provider)
	{
		return Convert.ToUInt16(Value);
	}

	short IConvertible.ToInt16(IFormatProvider? provider)
	{
		return Convert.ToInt16(Value);
	}

	string IConvertible.ToString(IFormatProvider? provider)
	{
		return Value.ToString(provider);
	}

	byte IConvertible.ToByte(IFormatProvider? provider)
	{
		return Convert.ToByte(Value);
	}

	char IConvertible.ToChar(IFormatProvider? provider)
	{
		return Convert.ToChar(Value);
	}

	long IConvertible.ToInt64(IFormatProvider? provider)
	{
		return Convert.ToInt64(Value);
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Double;
	}

	decimal IConvertible.ToDecimal(IFormatProvider? provider)
	{
		return Convert.ToDecimal(Value);
	}

	object IConvertible.ToType(Type conversionType, IFormatProvider? provider)
	{
		return null;
	}

	uint IConvertible.ToUInt32(IFormatProvider? provider)
	{
		return Convert.ToUInt32(Value);
	}
}
