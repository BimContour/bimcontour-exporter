using PdfSharp.Drawing;

namespace PdfSharp.Fonts.Internal;

internal class FontResolvingOptions
{
	public XFontStyle Style { get; }

	public XFontWeight Weight { get; }

	public XFontStretch Stretch { get; }

	public bool IsBold => Weight >= XFontWeights.Bold;

	public bool IsItalic => (Style == XFontStyles.Italic) | (Style == XFontStyles.Oblique);

	public bool IsBoldItalic => (FontStyle & XFontStyleEx.BoldItalic) == XFontStyleEx.BoldItalic;

	public bool MustSimulateBold => (StyleSimulations & XStyleSimulations.BoldSimulation) == XStyleSimulations.BoldSimulation;

	public bool MustSimulateItalic => (StyleSimulations & XStyleSimulations.ItalicSimulation) == XStyleSimulations.ItalicSimulation;

	public XFontStyleEx FontStyle { get; }

	public bool OverrideStyleSimulations { get; }

	public XStyleSimulations StyleSimulations { get; }

	public FontResolvingOptions(XFontStyleEx fontStyle)
	{
		FontStyle = fontStyle;
		Style = (((fontStyle & XFontStyleEx.Italic) != 0) ? XFontStyles.Italic : XFontStyles.Normal);
		Weight = (((fontStyle & XFontStyleEx.Bold) != 0) ? XFontWeights.Bold : XFontWeights.Normal);
		Stretch = XFontStretches.Normal;
	}

	public FontResolvingOptions(XFontStyleEx fontStyle, XStyleSimulations styleSimulations)
		: this(fontStyle)
	{
		OverrideStyleSimulations = true;
		StyleSimulations = styleSimulations;
	}

	public FontResolvingOptions(XFontStyle style, XFontWeight weight, XFontStretch stretch, XStyleSimulations? styleSimulations = null)
	{
		FontStyle = (XFontStyleEx)(((style == XFontStyles.Italic || style == XFontStyles.Oblique) ? 2 : 0) | ((weight >= XFontWeights.Bold) ? 1 : 0));
		Style = style;
		Weight = weight;
		Stretch = stretch;
		OverrideStyleSimulations = styleSimulations.HasValue;
		StyleSimulations = styleSimulations.GetValueOrDefault();
	}
}
