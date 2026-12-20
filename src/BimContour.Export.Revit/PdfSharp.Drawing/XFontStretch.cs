using System;

namespace PdfSharp.Drawing;

internal readonly struct XFontStretch : IFormattable
{
	private readonly int _stretch;

	private int RealStretch => _stretch + 5;

	internal XFontStretch(XFontStretchValue stretch)
	{
		_stretch = (int)(stretch - 5);
	}

	public static XFontStretch FromOpenTypeStretch(int stretchValue)
	{
		if ((stretchValue < 1 || stretchValue > 9) ? true : false)
		{
			throw new ArgumentOutOfRangeException("stretchValue", "Parameter must be between 1 and 9.");
		}
		return new XFontStretch((XFontStretchValue)stretchValue);
	}

	public int ToOpenTypeStretch()
	{
		return RealStretch;
	}

	public static int Compare(XFontStretch left, XFontStretch right)
	{
		return left._stretch - right._stretch;
	}

	public static bool operator <(XFontStretch left, XFontStretch right)
	{
		return Compare(left, right) < 0;
	}

	public static bool operator <=(XFontStretch left, XFontStretch right)
	{
		return Compare(left, right) <= 0;
	}

	public static bool operator >(XFontStretch left, XFontStretch right)
	{
		return Compare(left, right) > 0;
	}

	public static bool operator >=(XFontStretch left, XFontStretch right)
	{
		return Compare(left, right) >= 0;
	}

	public static bool operator ==(XFontStretch left, XFontStretch right)
	{
		return Compare(left, right) == 0;
	}

	public static bool operator !=(XFontStretch left, XFontStretch right)
	{
		return !(left == right);
	}

	public bool Equals(XFontStretch obj)
	{
		return this == obj;
	}

	public override bool Equals(object? obj)
	{
		if (obj is XFontStretch xFontStretch)
		{
			return this == xFontStretch;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return RealStretch;
	}

	public override string ToString()
	{
		return ConvertToString(null, null);
	}

	string IFormattable.ToString(string? format, IFormatProvider? provider)
	{
		return ConvertToString(format, provider);
	}

	private string ConvertToString(string? format, IFormatProvider? provider)
	{
		XFontStretches.XFontStretchToString((XFontStretchValue)RealStretch, out string convertedValue);
		return convertedValue ?? "";
	}
}
