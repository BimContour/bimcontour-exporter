using System;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf.Internal;

internal static class ColorSpaceHelper
{
	public static XColor EnsureColorMode(PdfColorMode colorMode, XColor color)
	{
		if (colorMode == PdfColorMode.Rgb && color.ColorSpace != XColorSpace.Rgb)
		{
			return XColor.FromArgb((int)(color.A * 255.0), color.R, color.G, color.B);
		}
		if (colorMode == PdfColorMode.Cmyk && color.ColorSpace != XColorSpace.Cmyk)
		{
			return XColor.FromCmyk(color.A, color.C, color.M, color.Y, color.K);
		}
		return color;
	}

	public static XColor EnsureColorMode(PdfDocument document, XColor color)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		return EnsureColorMode(document.Options.ColorMode, color);
	}

	public static bool IsEqualCmyk(XColor x, XColor y)
	{
		if (x.ColorSpace != XColorSpace.Cmyk || y.ColorSpace != XColorSpace.Cmyk)
		{
			return false;
		}
		if (x.C.Equals(y.C) && x.M.Equals(y.M) && x.Y.Equals(y.Y))
		{
			return x.K.Equals(y.K);
		}
		return false;
	}
}
