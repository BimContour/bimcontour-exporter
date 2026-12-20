using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class LegendEntryRendererInfo : AreaRendererInfo
{
	public SeriesRendererInfo SeriesRendererInfo;

	public LegendRendererInfo LegendRendererInfo;

	public string EntryText;

	public XSize MarkerSize;

	public XPen MarkerPen;

	public XBrush MarkerBrush;

	public XSize MarkerArea;

	public XSize TextSize;
}
