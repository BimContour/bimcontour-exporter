using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class LegendRendererInfo : AreaRendererInfo
{
	public Legend Legend;

	public XFont Font;

	public XBrush FontColor;

	public XPen BorderPen;

	public LegendEntryRendererInfo[] Entries;
}
