using PdfSharp.Drawing;
using PdfSharp.Internal;

namespace PdfSharp.Charting.Renderers;

internal static class Converter
{
	internal static XFont ToXFont(Font? font, XFont defaultFont)
	{
		XFont result = defaultFont;
		if (font != null)
		{
			string name = font.Name;
			if (name == "")
			{
				name = defaultFont.FontFamily.Name;
			}
			XFontStyleEx xFontStyleEx = defaultFont.Style;
			if (font.Bold)
			{
				xFontStyleEx |= XFontStyleEx.Bold;
			}
			if (font.Italic)
			{
				xFontStyleEx |= XFontStyleEx.Italic;
			}
			double num = font.Size.Point;
			if (DoubleUtil.IsZero(num))
			{
				num = defaultFont.Size;
			}
			result = new XFont(name, num, xFontStyleEx);
		}
		return result;
	}

	internal static XPen ToXPen(LineFormat? lineFormat, XPen defaultPen)
	{
		return ToXPen(lineFormat, defaultPen.Color, defaultPen.Width, defaultPen.DashStyle);
	}

	internal static XPen ToXPen(LineFormat? lineFormat, XColor defaultColor, double defaultWidth, XDashStyle defaultDashStyle = XDashStyle.Solid)
	{
		if (lineFormat == null)
		{
			return new XPen(defaultColor, defaultWidth)
			{
				DashStyle = defaultDashStyle
			};
		}
		XColor color = defaultColor;
		if (!lineFormat.Color.IsEmpty)
		{
			color = lineFormat.Color;
		}
		double num = lineFormat.Width.Point;
		if (!lineFormat.Visible)
		{
			num = 0.0;
		}
		if (lineFormat.Visible && DoubleUtil.IsZero(num))
		{
			num = defaultWidth;
		}
		return new XPen(color, num)
		{
			DashStyle = lineFormat.DashStyle,
			DashOffset = 10.0 * num
		};
	}

	internal static XBrush ToXBrush(FillFormat? fillFormat, XColor defaultColor)
	{
		if (fillFormat == null || fillFormat.Color.IsEmpty)
		{
			return new XSolidBrush(defaultColor);
		}
		return new XSolidBrush(fillFormat.Color);
	}

	internal static XBrush ToXBrush(Font? font, XColor defaultColor)
	{
		if (font == null || font.Color.IsEmpty)
		{
			return new XSolidBrush(defaultColor);
		}
		return new XSolidBrush(font.Color);
	}
}
