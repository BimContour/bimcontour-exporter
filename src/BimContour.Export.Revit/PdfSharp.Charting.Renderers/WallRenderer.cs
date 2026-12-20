using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class WallRenderer : Renderer
{
	internal WallRenderer(RendererParameters parameters)
		: base(parameters)
	{
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.PlotAreaRendererInfo.FillFormat != null)
		{
			XRect rect = chartRendererInfo.PlotAreaRendererInfo.Rect;
			if (!rect.IsEmpty)
			{
				_rendererParms.Graphics.DrawRectangle(chartRendererInfo.PlotAreaRendererInfo.FillFormat, rect);
			}
		}
	}
}
