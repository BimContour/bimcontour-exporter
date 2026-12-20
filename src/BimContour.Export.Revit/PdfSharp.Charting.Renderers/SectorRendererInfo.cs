using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class SectorRendererInfo : PointRendererInfo
{
	public XRect Rect;

	public double StartAngle;

	public double SweepAngle;

	public new void Check()
	{
		base.Check();
	}
}
