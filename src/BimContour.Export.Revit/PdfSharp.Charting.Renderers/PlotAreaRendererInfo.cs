using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PlotAreaRendererInfo : AreaRendererInfo
{
	public PlotArea PlotArea;

	public XMatrix Matrix;

	public XPen LineFormat;

	public XBrush FillFormat;
}
