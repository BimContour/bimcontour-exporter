using System;
using System.Diagnostics;
using System.Globalization;

namespace PdfSharp.Drawing;

[DebuggerDisplay("'{Weight}'")]
internal readonly struct XFontWeight : IFormattable
{
	public int Weight { get; }

	internal XFontWeight(int weight)
	{
		Weight = weight;
	}

	public static int Compare(XFontWeight left, XFontWeight right)
	{
		return left.Weight - right.Weight;
	}

	public static bool operator <(XFontWeight left, XFontWeight right)
	{
		return Compare(left, right) < 0;
	}

	public static bool operator <=(XFontWeight left, XFontWeight right)
	{
		return Compare(left, right) <= 0;
	}

	public static bool operator >(XFontWeight left, XFontWeight right)
	{
		return Compare(left, right) > 0;
	}

	public static bool operator >=(XFontWeight left, XFontWeight right)
	{
		return Compare(left, right) >= 0;
	}

	public static bool operator ==(XFontWeight left, XFontWeight right)
	{
		return Compare(left, right) == 0;
	}

	public static bool operator !=(XFontWeight left, XFontWeight right)
	{
		return !(left == right);
	}

	public bool Equals(XFontWeight obj)
	{
		return this == obj;
	}

	public override bool Equals(object? obj)
	{
		if (obj is XFontWeight xFontWeight)
		{
			return this == xFontWeight;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Weight;
	}

	public override string ToString()
	{
		return ConvertToString(null, null);
	}

	string IFormattable.ToString(string? format, IFormatProvider? provider)
	{
		return ConvertToString(format, provider);
	}

	internal string ConvertToString(string? format, IFormatProvider? provider)
	{
		if (provider == null)
		{
			provider = CultureInfo.InvariantCulture;
		}
		if (!XFontWeights.FontWeightToString(Weight, out string convertedValue))
		{
			return Weight.ToString(format, provider);
		}
		return convertedValue;
	}

	internal static XFontWeight FromGdiFontStyle(XFontStyleEx style)
	{
		return (style & XFontStyleEx.BoldItalic) switch
		{
			XFontStyleEx.Regular => XFontWeights.Normal, 
			XFontStyleEx.Bold => XFontWeights.Bold, 
			XFontStyleEx.Italic => XFontWeights.Normal, 
			XFontStyleEx.BoldItalic => XFontWeights.Bold, 
			_ => XFontWeights.Normal, 
		};
	}
}
