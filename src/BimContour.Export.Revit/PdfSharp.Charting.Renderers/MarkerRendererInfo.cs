using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class MarkerRendererInfo : RendererInfo
{
	public XUnit MarkerSize;

	public MarkerStyle MarkerStyle;

	public XColor MarkerForegroundColor;

	public XColor MarkerBackgroundColor;
}
