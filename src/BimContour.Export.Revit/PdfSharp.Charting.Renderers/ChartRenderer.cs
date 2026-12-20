using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class ChartRenderer : Renderer
{
	private const double LegendSpacing = 0.0;

	protected static readonly double DefaultSeriesLineWidth = 0.15;

	internal ChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected XRect LayoutLegend()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		XRect box = _rendererParms.Box;
		if (chartRendererInfo.LegendRendererInfo != null)
		{
			switch (chartRendererInfo.LegendRendererInfo.Legend.Docking)
			{
			case DockingType.Left:
			{
				chartRendererInfo.LegendRendererInfo.X = box.Left;
				chartRendererInfo.LegendRendererInfo.Y = box.Height / 2.0 - chartRendererInfo.LegendRendererInfo.Height / 2.0;
				double num2 = chartRendererInfo.LegendRendererInfo.Width + 0.0;
				box.X += num2;
				box.Width -= num2;
				break;
			}
			case DockingType.Right:
				chartRendererInfo.LegendRendererInfo.X = box.Right - chartRendererInfo.LegendRendererInfo.Width;
				chartRendererInfo.LegendRendererInfo.Y = box.Height / 2.0 - chartRendererInfo.LegendRendererInfo.Height / 2.0;
				box.Width -= chartRendererInfo.LegendRendererInfo.Width + 0.0;
				break;
			case DockingType.Top:
			{
				chartRendererInfo.LegendRendererInfo.X = box.Width / 2.0 - chartRendererInfo.LegendRendererInfo.Width / 2.0;
				chartRendererInfo.LegendRendererInfo.Y = box.Top;
				double num = chartRendererInfo.LegendRendererInfo.Height + 0.0;
				box.Y += num;
				box.Height -= num;
				break;
			}
			case DockingType.Bottom:
				chartRendererInfo.LegendRendererInfo.X = box.Width / 2.0 - chartRendererInfo.LegendRendererInfo.Width / 2.0;
				chartRendererInfo.LegendRendererInfo.Y = box.Bottom - chartRendererInfo.LegendRendererInfo.Height;
				box.Height -= chartRendererInfo.LegendRendererInfo.Height + 0.0;
				break;
			}
		}
		return box;
	}
}
