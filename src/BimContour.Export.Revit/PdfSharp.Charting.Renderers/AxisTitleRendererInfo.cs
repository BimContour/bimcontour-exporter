using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class AxisTitleRendererInfo : AreaRendererInfo
{
	public AxisTitle AxisTitle;

	public string AxisTitleText;

	public XFont AxisTitleFont;

	public XBrush AxisTitleBrush;

	public double AxisTitleOrientation;

	public HorizontalAlignment AxisTitleAlignment;

	public VerticalAlignment AxisTitleVerticalAlignment;

	public XSize AxisTitleSize;
}
