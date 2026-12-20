using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class RendererParameters
{
	public XGraphics Graphics { get; set; }

	public object DrawingItem { get; set; }

	public XRect Box { get; set; }

	public RendererInfo RendererInfo { get; set; }

	public RendererParameters()
	{
	}

	public RendererParameters(XGraphics gfx, double x, double y, double width, double height)
	{
		Graphics = gfx;
		Box = new XRect(x, y, width, height);
	}

	public RendererParameters(XGraphics gfx, XRect boundingBox)
	{
		Graphics = gfx;
		Box = boundingBox;
	}
}
