namespace PdfSharp.Drawing;

internal sealed class XFontMetrics
{
	public string Name { get; }

	public int UnitsPerEm { get; }

	public int Ascent { get; }

	public int Descent { get; }

	public int AverageWidth { get; }

	public int CapHeight { get; }

	public int Leading { get; }

	public int LineSpacing { get; }

	public int MaxWidth { get; }

	public int StemH { get; }

	public int StemV { get; }

	public int XHeight { get; }

	public int UnderlinePosition { get; }

	public int UnderlineThickness { get; }

	public int StrikethroughPosition { get; }

	public int StrikethroughThickness { get; }

	internal XFontMetrics(string name, int unitsPerEm, int ascent, int descent, int leading, int lineSpacing, int capHeight, int xHeight, int stemV, int stemH, int averageWidth, int maxWidth, int underlinePosition, int underlineThickness, int strikethroughPosition, int strikethroughThickness)
	{
		Name = name;
		UnitsPerEm = unitsPerEm;
		Ascent = ascent;
		Descent = descent;
		Leading = leading;
		LineSpacing = lineSpacing;
		CapHeight = capHeight;
		XHeight = xHeight;
		StemV = stemV;
		StemH = stemH;
		AverageWidth = averageWidth;
		MaxWidth = maxWidth;
		UnderlinePosition = underlinePosition;
		UnderlineThickness = underlineThickness;
		StrikethroughPosition = strikethroughPosition;
		StrikethroughThickness = strikethroughThickness;
	}
}
