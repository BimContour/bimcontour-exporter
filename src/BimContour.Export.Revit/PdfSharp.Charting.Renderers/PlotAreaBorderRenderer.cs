namespace PdfSharp.Charting.Renderers;

internal class PlotAreaBorderRenderer : Renderer
{
	internal PlotAreaBorderRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.PlotAreaRendererInfo.LineFormat != null && chartRendererInfo.PlotAreaRendererInfo.LineFormat.Width > 0.0)
		{
			new LineFormatRenderer(_rendererParms.Graphics, chartRendererInfo.PlotAreaRendererInfo.LineFormat).DrawRectangle(chartRendererInfo.PlotAreaRendererInfo.Rect);
		}
	}
}
