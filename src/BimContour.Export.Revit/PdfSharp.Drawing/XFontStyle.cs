using System;
using System.Diagnostics;

namespace PdfSharp.Drawing;

[DebuggerDisplay("'{_style}'")]
internal readonly struct XFontStyle : IFormattable
{
	private readonly XFontStyleValue _style;

	internal XFontStyle(XFontStyleValue style)
	{
		_style = style;
	}

	public static bool operator ==(XFontStyle left, XFontStyle right)
	{
		return left._style == right._style;
	}

	public static bool operator !=(XFontStyle left, XFontStyle right)
	{
		return !(left == right);
	}

	public bool Equals(XFontStyle obj)
	{
		return this == obj;
	}

	public override bool Equals(object? obj)
	{
		if (obj is XFontStyle xFontStyle)
		{
			return this == xFontStyle;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)_style;
	}

	public override string ToString()
	{
		return ConvertToString(null, null);
	}

	string IFormattable.ToString(string? format, IFormatProvider? provider)
	{
		return ConvertToString(format, provider);
	}

	internal int GetStyleForInternalConstruction()
	{
		return (int)_style;
	}

	private string ConvertToString(string? format, IFormatProvider? provider)
	{
		return _style switch
		{
			XFontStyleValue.Normal => "Normal", 
			XFontStyleValue.Oblique => "Oblique", 
			XFontStyleValue.Italic => "Italic", 
			_ => throw new InvalidOperationException(FormattableString.Invariant($"Invalid style value '{(int)_style}'.")), 
		};
	}

	internal static XFontStyle FromGdiFontStyle(XFontStyleEx style)
	{
		return (style & XFontStyleEx.BoldItalic) switch
		{
			XFontStyleEx.Regular => XFontStyles.Normal, 
			XFontStyleEx.Bold => XFontStyles.Normal, 
			XFontStyleEx.Italic => XFontStyles.Italic, 
			XFontStyleEx.BoldItalic => XFontStyles.Italic, 
			_ => XFontStyles.Normal, 
		};
	}
}
