using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class ColumnLikeChartRenderer : ChartRenderer
{
	internal ColumnLikeChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal void CalcLayout()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.XAxisRendererInfo != null && chartRendererInfo.YAxisRendererInfo != null)
		{
			XRect xRect = LayoutLegend();
			chartRendererInfo.XAxisRendererInfo.X = xRect.Left + chartRendererInfo.YAxisRendererInfo.Width;
			chartRendererInfo.XAxisRendererInfo.Y = xRect.Bottom - chartRendererInfo.XAxisRendererInfo.Height;
			chartRendererInfo.XAxisRendererInfo.Width = xRect.Width - chartRendererInfo.YAxisRendererInfo.Width;
			chartRendererInfo.YAxisRendererInfo.X = xRect.Left;
			chartRendererInfo.YAxisRendererInfo.Y = xRect.Top;
			chartRendererInfo.YAxisRendererInfo.Height = chartRendererInfo.XAxisRendererInfo.Y - xRect.Top;
			chartRendererInfo.PlotAreaRendererInfo.X = chartRendererInfo.XAxisRendererInfo.X;
			chartRendererInfo.PlotAreaRendererInfo.Y = chartRendererInfo.YAxisRendererInfo.InnerRect.Y;
			chartRendererInfo.PlotAreaRendererInfo.Width = chartRendererInfo.XAxisRendererInfo.Width;
			chartRendererInfo.PlotAreaRendererInfo.Height = chartRendererInfo.YAxisRendererInfo.InnerRect.Height;
		}
	}
}
