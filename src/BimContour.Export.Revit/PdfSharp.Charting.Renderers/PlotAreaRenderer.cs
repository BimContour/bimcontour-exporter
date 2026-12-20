using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class PlotAreaRenderer : Renderer
{
	protected const double DefaultLineWidth = 0.15;

	internal PlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		PlotAreaRendererInfo plotAreaRendererInfo = new PlotAreaRendererInfo
		{
			PlotArea = (((ChartRendererInfo)_rendererParms.RendererInfo).Chart._plotArea ?? NRT.ThrowOnNull<PlotArea>())
		};
		InitLineFormat(plotAreaRendererInfo);
		InitFillFormat(plotAreaRendererInfo);
		return plotAreaRendererInfo;
	}

	protected void InitLineFormat(PlotAreaRendererInfo rendererInfo)
	{
		if (rendererInfo.PlotArea._lineFormat != null)
		{
			rendererInfo.LineFormat = Converter.ToXPen(rendererInfo.PlotArea._lineFormat, XColors.Black, 0.15);
		}
	}

	protected void InitFillFormat(PlotAreaRendererInfo rendererInfo)
	{
		if (rendererInfo.PlotArea._fillFormat != null)
		{
			rendererInfo.FillFormat = Converter.ToXBrush(rendererInfo.PlotArea._fillFormat, XColors.White);
		}
	}
}
