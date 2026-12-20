using System.Diagnostics;
using System.Globalization;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal class XTypeface
{
	public XFontFamily Family { get; }

	public XFontStyle Style { get; }

	public XFontWeight Weight { get; }

	public XFontStretch Stretch { get; }

	private string DebuggerDisplay => string.Format(CultureInfo.InvariantCulture, "XTypeface");

	public XTypeface(string typefaceName)
		: this(new XFontFamily(typefaceName), XFontStyles.Normal, XFontWeights.Normal, XFontStretches.Normal)
	{
	}

	public XTypeface(XFontFamily family, XFontStyle style, XFontWeight weight, XFontStretch stretch)
	{
		Family = family;
		Style = style;
		Weight = weight;
		Stretch = stretch;
	}

	public bool TryGetGlyphTypeface(out XGlyphTypeface? glyphTypeface)
	{
		glyphTypeface = null;
		return false;
	}
}
