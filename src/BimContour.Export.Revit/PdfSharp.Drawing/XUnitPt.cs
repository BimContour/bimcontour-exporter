using System;
using System.Diagnostics;
using System.Globalization;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal struct XUnitPt(double value) : IFormattable, IComparable<XUnitPt>, IComparable
{
	public static readonly XUnitPt Zero;

	public double Value { get; set; } = value;

	public double Point
	{
		get
		{
			return Value;
		}
		set
		{
			Value = value;
		}
	}

	public double Inch
	{
		get
		{
			return Value / 72.0;
		}
		set
		{
			Value = value * 72.0;
		}
	}

	public double Millimeter
	{
		get
		{
			return Value * 0.35277777777777775;
		}
		set
		{
			Value = value * 2.834645669291339;
		}
	}

	public double Centimeter
	{
		get
		{
			return Value * 0.035277777777777776;
		}
		set
		{
			Value = value * 28.346456692913385;
		}
	}

	public double Presentation
	{
		get
		{
			return Value * 1.3333333333333333;
		}
		set
		{
			Value = value * 0.75;
		}
	}

	private string DebuggerDisplay => FormattableString.Invariant($"{Value:0.######} pt");

	public string ToString(IFormatProvider? formatProvider)
	{
		return Value.ToString(formatProvider) + "pt";
	}

	string IFormattable.ToString(string? format, IFormatProvider? formatProvider)
	{
		return Value.ToString(format, formatProvider) + "pt";
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture) + "pt";
	}

	public static XUnitPt FromPoint(double value)
	{
		return new XUnitPt(value);
	}

	public static XUnitPt FromInch(double value)
	{
		return new XUnitPt(value * 72.0);
	}

	public static XUnitPt FromMillimeter(double value)
	{
		return new XUnitPt(value * 2.834645669291339);
	}

	public static XUnitPt FromCentimeter(double value)
	{
		return new XUnitPt(value * 28.346456692913385);
	}

	public static XUnitPt FromPresentation(double value)
	{
		return new XUnitPt(value * 0.75);
	}

	public static implicit operator XUnitPt(string value)
	{
		return ((XUnit)value).Point;
	}

	public static implicit operator XUnitPt(int value)
	{
		return new XUnitPt(value);
	}

	public static implicit operator XUnitPt(double value)
	{
		return new XUnitPt(value);
	}

	public static implicit operator double(XUnitPt value)
	{
		return value.Point;
	}

	public static implicit operator XUnitPt(XUnit value)
	{
		return value.Point;
	}

	public static implicit operator XUnit(XUnitPt value)
	{
		return XUnit.FromPoint(value);
	}

	public static bool operator ==(XUnitPt l, XUnitPt r)
	{
		return l.Value == r.Value;
	}

	public static bool operator !=(XUnitPt l, XUnitPt r)
	{
		return l.Value != r.Value;
	}

	public static bool operator >(XUnitPt l, XUnitPt r)
	{
		return l.CompareTo(r) > 0;
	}

	public static bool operator >=(XUnitPt l, XUnitPt r)
	{
		return l.CompareTo(r) >= 0;
	}

	public static bool operator <(XUnitPt l, XUnitPt r)
	{
		return l.CompareTo(r) < 0;
	}

	public static bool operator <=(XUnitPt l, XUnitPt r)
	{
		return l.CompareTo(r) <= 0;
	}

	public static XUnitPt operator -(XUnitPt value)
	{
		return new XUnitPt(0.0 - value.Point);
	}

	public static XUnitPt operator +(XUnitPt l, XUnitPt r)
	{
		return new XUnitPt(l.Value + r.Value);
	}

	public static XUnitPt operator +(XUnitPt l, string r)
	{
		return new XUnitPt(l.Value + ((XUnitPt)r).Value);
	}

	public static XUnitPt operator -(XUnitPt l, XUnitPt r)
	{
		return new XUnitPt(l.Value - r.Value);
	}

	public static XUnitPt operator -(XUnitPt l, string r)
	{
		return new XUnitPt(l.Value - ((XUnitPt)r).Value);
	}

	public static XUnitPt operator *(XUnitPt l, double r)
	{
		return new XUnitPt(l.Value * r);
	}

	public static XUnitPt operator /(XUnitPt l, double r)
	{
		return new XUnitPt(l.Value / r);
	}

	public int CompareTo(XUnitPt other)
	{
		return Math.Sign(Value - other.Value);
	}

	public int CompareTo(object? obj)
	{
		if (!(obj is XUnitPt other))
		{
			return 1;
		}
		return CompareTo(other);
	}

	public bool IsSameValue(XUnitPt other)
	{
		return Math.Abs(Value - other.Value) <= 1E-05;
	}

	public override bool Equals(object? obj)
	{
		if (obj is XUnitPt xUnitPt)
		{
			return this == xUnitPt;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}
}
