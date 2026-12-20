using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class PiePlotAreaRenderer : PlotAreaRenderer
{
	internal PiePlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		CalcSectors();
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.PlotAreaRendererInfo.Rect.IsEmpty || chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		XGraphics graphics = _rendererParms.Graphics;
		XGraphicsState state = graphics.Save();
		SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
		PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		for (int i = 0; i < pointRendererInfos.Length; i++)
		{
			SectorRendererInfo sectorRendererInfo = (SectorRendererInfo)pointRendererInfos[i];
			if (!double.IsNaN(sectorRendererInfo.StartAngle) && !double.IsNaN(sectorRendererInfo.SweepAngle))
			{
				graphics.DrawPie(sectorRendererInfo.FillFormat, sectorRendererInfo.Rect, sectorRendererInfo.StartAngle, sectorRendererInfo.SweepAngle);
			}
		}
		pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		for (int i = 0; i < pointRendererInfos.Length; i++)
		{
			SectorRendererInfo sectorRendererInfo2 = (SectorRendererInfo)pointRendererInfos[i];
			if (!double.IsNaN(sectorRendererInfo2.StartAngle) && !double.IsNaN(sectorRendererInfo2.SweepAngle))
			{
				graphics.DrawPie(sectorRendererInfo2.LineFormat, sectorRendererInfo2.Rect, sectorRendererInfo2.StartAngle, sectorRendererInfo2.SweepAngle);
			}
		}
		graphics.Restore(state);
	}

	protected abstract void CalcSectors();
}
