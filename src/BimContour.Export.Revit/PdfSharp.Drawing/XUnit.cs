using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal struct XUnit : IFormattable, IComparable<XUnit>, IComparable
{
	internal const double PointFactor = 1.0;

	internal const double InchFactor = 72.0;

	internal const double MillimeterFactor = 2.834645669291339;

	internal const double CentimeterFactor = 28.346456692913385;

	internal const double PresentationFactor = 0.75;

	internal const double PointFactorWpf = 1.3333333333333333;

	internal const double InchFactorWpf = 96.0;

	internal const double MillimeterFactorWpf = 3.7795275590551185;

	internal const double CentimeterFactorWpf = 37.79527559055118;

	internal const double PresentationFactorWpf = 1.0;

	private double _pointValue;

	public static readonly XUnit Zero;

	public double Value { get; private set; }

	private double PointValue
	{
		readonly get
		{
			return _pointValue;
		}
		set
		{
			_pointValue = value;
		}
	}

	public XGraphicsUnit Type { get; private set; }

	public double Point
	{
		get
		{
			return _pointValue;
		}
		set
		{
			double pointValue = (Value = value);
			PointValue = pointValue;
			Type = XGraphicsUnit.Point;
		}
	}

	public double Inch
	{
		get
		{
			return Type switch
			{
				XGraphicsUnit.Point => Value / 72.0, 
				XGraphicsUnit.Inch => Value, 
				XGraphicsUnit.Millimeter => Value / 25.4, 
				XGraphicsUnit.Centimeter => Value / 2.54, 
				XGraphicsUnit.Presentation => Value / 96.0, 
				_ => throw new InvalidCastException(), 
			};
		}
		set
		{
			Value = value;
			PointValue = value * 72.0;
			Type = XGraphicsUnit.Inch;
		}
	}

	public double Millimeter
	{
		get
		{
			return Type switch
			{
				XGraphicsUnit.Point => Value * 0.35277777777777775, 
				XGraphicsUnit.Inch => Value * 25.4, 
				XGraphicsUnit.Millimeter => Value, 
				XGraphicsUnit.Centimeter => Value * 10.0, 
				XGraphicsUnit.Presentation => Value * (127.0 / 480.0), 
				_ => throw new InvalidCastException(), 
			};
		}
		set
		{
			Value = value;
			PointValue = value * 2.834645669291339;
			Type = XGraphicsUnit.Millimeter;
		}
	}

	public double Centimeter
	{
		get
		{
			return Type switch
			{
				XGraphicsUnit.Point => Value * 0.035277777777777776, 
				XGraphicsUnit.Inch => Value * 2.54, 
				XGraphicsUnit.Millimeter => Value / 10.0, 
				XGraphicsUnit.Centimeter => Value, 
				XGraphicsUnit.Presentation => Value * 0.026458333333333334, 
				_ => throw new InvalidCastException(), 
			};
		}
		set
		{
			Value = value;
			PointValue = value * 28.346456692913385;
			Type = XGraphicsUnit.Centimeter;
		}
	}

	public double Presentation
	{
		get
		{
			return Type switch
			{
				XGraphicsUnit.Point => Value * 1.3333333333333333, 
				XGraphicsUnit.Inch => Value * 96.0, 
				XGraphicsUnit.Millimeter => Value * 3.7795275590551185, 
				XGraphicsUnit.Centimeter => Value * 37.79527559055118, 
				XGraphicsUnit.Presentation => Value, 
				_ => throw new InvalidCastException(), 
			};
		}
		set
		{
			Value = value;
			PointValue = value * 0.75;
			Type = XGraphicsUnit.Presentation;
		}
	}

	private string DebuggerDisplay => FormattableString.Invariant($"{Value:0.######} {GetSuffix()}");

	public XUnit(double point)
	{
		Value = 0.0;
		_pointValue = 0.0;
		Type = XGraphicsUnit.Point;
		double pointValue = (Value = point);
		PointValue = pointValue;
		Type = XGraphicsUnit.Point;
	}

	private XUnit(double inch, double point)
	{
		Value = 0.0;
		_pointValue = 0.0;
		Type = XGraphicsUnit.Point;
		PointValue = point;
		Value = inch;
		Type = XGraphicsUnit.Inch;
	}

	public XUnit(double value, XGraphicsUnit type)
	{
		_pointValue = 0.0;
		if ((type < XGraphicsUnit.Point || type > XGraphicsUnit.Presentation) ? true : false)
		{
			throw new InvalidEnumArgumentException("type", (int)type, typeof(XGraphicsUnit));
		}
		Value = value;
		Type = type;
		PointValue = Type switch
		{
			XGraphicsUnit.Point => Value, 
			XGraphicsUnit.Inch => Value * 72.0, 
			XGraphicsUnit.Millimeter => Value * 2.834645669291339, 
			XGraphicsUnit.Centimeter => Value * 28.346456692913385, 
			XGraphicsUnit.Presentation => Value * 0.75, 
			_ => throw new InvalidEnumArgumentException("type", (int)type, typeof(XGraphicsUnit)), 
		};
	}

	public string ToString(IFormatProvider? formatProvider)
	{
		return Value.ToString(formatProvider) + GetSuffix();
	}

	string IFormattable.ToString(string? format, IFormatProvider? formatProvider)
	{
		return Value.ToString(format, formatProvider) + GetSuffix();
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture) + GetSuffix();
	}

	private string GetSuffix()
	{
		return Type switch
		{
			XGraphicsUnit.Point => "pt", 
			XGraphicsUnit.Inch => "in", 
			XGraphicsUnit.Millimeter => "mm", 
			XGraphicsUnit.Centimeter => "cm", 
			XGraphicsUnit.Presentation => "pu", 
			_ => throw new InvalidCastException(), 
		};
	}

	public static XUnit FromPoint(double value)
	{
		return new XUnit(value);
	}

	public static XUnit FromInch(double value)
	{
		return new XUnit(value, value * 72.0);
	}

	public static XUnit FromMillimeter(double value)
	{
		return new XUnit(value, XGraphicsUnit.Millimeter);
	}

	public static XUnit FromCentimeter(double value)
	{
		return new XUnit(value, XGraphicsUnit.Centimeter);
	}

	public static XUnit FromPresentation(double value)
	{
		return new XUnit(value, XGraphicsUnit.Presentation);
	}

	public static implicit operator XUnit(string value)
	{
		XUnit result = default;
		value = value.Trim();
		value = value.Replace(',', '.');
		int length = value.Length;
		int i;
		for (i = 0; i < length; i++)
		{
			char c = value[i];
			bool flag;
			switch (c)
			{
			case '+':
			case '-':
			case '.':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag && !char.IsNumber(c))
			{
				break;
			}
		}
		try
		{
			result.Value = double.Parse(value.Substring(0, i).Trim(), CultureInfo.InvariantCulture);
		}
		catch (Exception innerException)
		{
			result.Value = 1.0;
			throw new ArgumentException(FormattableString.Invariant($"String '{value}' is not a valid value for structure 'XUnit'."), innerException);
		}
		string text = value.Substring(i).Trim().ToLower();
		result.Type = XGraphicsUnit.Point;
		XGraphicsUnit type;
		switch (text)
		{
		default:
			if (text.Length != 0)
			{
				goto case null;
			}
			goto IL_0134;
		case null:
			if (!(text == "pt"))
			{
				if (text == "pu")
				{
					type = XGraphicsUnit.Presentation;
					break;
				}
				throw new ArgumentException("Unknown unit type: '" + text + "'");
			}
			goto IL_0134;
		case "cm":
			type = XGraphicsUnit.Centimeter;
			break;
		case "in":
			type = XGraphicsUnit.Inch;
			break;
		case "mm":
			{
				type = XGraphicsUnit.Millimeter;
				break;
			}
			IL_0134:
			type = XGraphicsUnit.Point;
			break;
		}
		result.Type = type;
		result.PointValue = result.Type switch
		{
			XGraphicsUnit.Point => result.Value, 
			XGraphicsUnit.Inch => result.Value * 72.0, 
			XGraphicsUnit.Millimeter => result.Value * 2.834645669291339, 
			XGraphicsUnit.Centimeter => result.Value * 28.346456692913385, 
			XGraphicsUnit.Presentation => result.Value * 0.75, 
			_ => throw new InvalidCastException(), 
		};
		return result;
	}

	[Obsolete("In PDFsharp 6.1 implicit conversion from int is marked obsolete, because it led to misunderstandings and unexpected behavior. Provide the unit by XUnit.FromPoint() or use the new class XUnitPt instead.")]
	public static implicit operator XUnit(int value)
	{
		return new XUnit(value);
	}

	[Obsolete("In PDFsharp 6.1 implicit conversion from double is marked obsolete, because it led to misunderstandings and unexpected behavior. Provide the unit by XUnit.FromPoint() or use the new class XUnitPt instead.")]
	public static implicit operator XUnit(double value)
	{
		return new XUnit(value);
	}

	[Obsolete("In PDFsharp 6.1 implicit conversion to double is marked obsolete, because it led to misunderstandings and unexpected behavior. Use the XUnit.Point property instead.")]
	public static implicit operator double(XUnit value)
	{
		return value.PointValue;
	}

	public static bool operator ==(XUnit l, XUnit r)
	{
		if (l.Type == r.Type)
		{
			return l.Value == r.Value;
		}
		return false;
	}

	public static bool operator !=(XUnit l, XUnit r)
	{
		return !(l == r);
	}

	public static bool operator >(XUnit l, XUnit r)
	{
		return l.CompareTo(r) > 0;
	}

	public static bool operator >=(XUnit l, XUnit r)
	{
		return l.CompareTo(r) >= 0;
	}

	public static bool operator <(XUnit l, XUnit r)
	{
		return l.CompareTo(r) < 0;
	}

	public static bool operator <=(XUnit l, XUnit r)
	{
		return l.CompareTo(r) <= 0;
	}

	public static XUnit operator -(XUnit value)
	{
		return new XUnit(0.0 - value.Value, value.Type);
	}

	public static XUnit operator +(XUnit l, XUnit r)
	{
		if (l.Type != r.Type)
		{
			r.ConvertType(l.Type);
		}
		return new XUnit(l.Value + r.Value, l.Type);
	}

	public static XUnit operator +(XUnit l, string r)
	{
		XUnit xUnit = r;
		return l + xUnit;
	}

	public static XUnit operator -(XUnit l, XUnit r)
	{
		if (l.Type != r.Type)
		{
			r.ConvertType(l.Type);
		}
		return new XUnit(l.Value - r.Value, l.Type);
	}

	public static XUnit operator -(XUnit l, string r)
	{
		XUnit xUnit = r;
		return l - xUnit;
	}

	public static XUnit operator *(XUnit l, double r)
	{
		return new XUnit(l.Value * r, l.Type);
	}

	public static XUnit operator /(XUnit l, double r)
	{
		return new XUnit(l.Value / r, l.Type);
	}

	public int CompareTo(XUnit other)
	{
		return Math.Sign(PointValue - other.PointValue);
	}

	public int CompareTo(object? obj)
	{
		if (!(obj is XUnit other))
		{
			return 1;
		}
		return CompareTo(other);
	}

	public bool IsSameValue(XUnit other)
	{
		return Math.Abs(Point - other.Point) <= 1E-05;
	}

	public override bool Equals(object? obj)
	{
		if (obj is XUnit xUnit)
		{
			return this == xUnit;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode() ^ Type.GetHashCode();
	}

	public static XUnit Parse(string value)
	{
		return value;
	}

	public void ConvertType(XGraphicsUnit type)
	{
		if (Type != type)
		{
			switch (type)
			{
			case XGraphicsUnit.Point:
				Value = PointValue;
				Type = XGraphicsUnit.Point;
				break;
			case XGraphicsUnit.Inch:
				Value = Inch;
				PointValue = Value * 72.0;
				Type = XGraphicsUnit.Inch;
				break;
			case XGraphicsUnit.Centimeter:
				Value = Centimeter;
				PointValue = Value * 28.346456692913385;
				Type = XGraphicsUnit.Centimeter;
				break;
			case XGraphicsUnit.Millimeter:
				Value = Millimeter;
				PointValue = Value * 2.834645669291339;
				Type = XGraphicsUnit.Millimeter;
				break;
			case XGraphicsUnit.Presentation:
				Value = Presentation;
				PointValue = Value * 0.75;
				Type = XGraphicsUnit.Presentation;
				break;
			default:
				throw new ArgumentException($"Unknown unit type: '{type}'.");
			}
		}
	}
}
