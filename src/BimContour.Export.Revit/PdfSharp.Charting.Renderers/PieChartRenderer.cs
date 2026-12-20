using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PieChartRenderer : ChartRenderer
{
	internal PieChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		ChartRendererInfo chartRendererInfo = new ChartRendererInfo();
		chartRendererInfo.Chart = (Chart)_rendererParms.DrawingItem;
		_rendererParms.RendererInfo = chartRendererInfo;
		InitSeries(chartRendererInfo);
		LegendRenderer legendRenderer = new PieLegendRenderer(_rendererParms);
		chartRendererInfo.LegendRendererInfo = (LegendRendererInfo)legendRenderer.Init();
		_ = chartRendererInfo.Chart.PlotArea;
		PlotAreaRenderer plotAreaRenderer = GetPlotAreaRenderer();
		chartRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)plotAreaRenderer.Init();
		new PieDataLabelRenderer(_rendererParms).Init();
		return chartRendererInfo;
	}

	internal override void Format()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		new PieLegendRenderer(_rendererParms).Format();
		XRect rect = LayoutLegend();
		chartRendererInfo.PlotAreaRendererInfo.Rect = rect;
		double num = Math.Min(rect.Width, rect.Height);
		chartRendererInfo.PlotAreaRendererInfo.X += (rect.Width - num) / 2.0;
		chartRendererInfo.PlotAreaRendererInfo.Y += (rect.Height - num) / 2.0;
		chartRendererInfo.PlotAreaRendererInfo.Width = num;
		chartRendererInfo.PlotAreaRendererInfo.Height = num;
		PieDataLabelRenderer pieDataLabelRenderer = new PieDataLabelRenderer(_rendererParms);
		pieDataLabelRenderer.Format();
		GetPlotAreaRenderer().Format();
		pieDataLabelRenderer.CalcPositions();
	}

	internal override void Draw()
	{
		new PieLegendRenderer(_rendererParms).Draw();
		new WallRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		GetPlotAreaRenderer().Draw();
		new PieDataLabelRenderer(_rendererParms).Draw();
	}

	private PlotAreaRenderer GetPlotAreaRenderer()
	{
		return ((Chart)_rendererParms.DrawingItem)._type switch
		{
			ChartType.Pie2D => new PieClosedPlotAreaRenderer(_rendererParms), 
			ChartType.PieExploded2D => new PieExplodedPlotAreaRenderer(_rendererParms), 
			_ => NRT.ThrowOnNull<PlotAreaRenderer>(), 
		};
	}

	protected void InitSeries(ChartRendererInfo rendererInfo)
	{
		SeriesCollection seriesCollection = rendererInfo.Chart.SeriesCollection;
		rendererInfo.SeriesRendererInfos = new SeriesRendererInfo[seriesCollection.Count];
		for (int i = 0; i < seriesCollection.Count; i++)
		{
			SeriesRendererInfo seriesRendererInfo = new SeriesRendererInfo();
			rendererInfo.SeriesRendererInfos[i] = seriesRendererInfo;
			seriesRendererInfo.Series = seriesCollection[i];
			seriesRendererInfo.LineFormat = Converter.ToXPen(seriesRendererInfo.Series._lineFormat, XColors.Black, ChartRenderer.DefaultSeriesLineWidth);
			seriesRendererInfo.FillFormat = Converter.ToXBrush(seriesRendererInfo.Series._fillFormat, ColumnColors.Item(i));
			PointRendererInfo[] array = new SectorRendererInfo[seriesRendererInfo.Series._seriesElements?.Count ?? NRT.ThrowOnNull<int>()];
			seriesRendererInfo.PointRendererInfos = array ?? NRT.ThrowOnNull<PointRendererInfo[]>();
			for (int j = 0; j < seriesRendererInfo.PointRendererInfos.Length; j++)
			{
				PointRendererInfo pointRendererInfo = new SectorRendererInfo();
				Point point = (pointRendererInfo.Point = seriesRendererInfo.Series._seriesElements[j]);
				if (point != null)
				{
					pointRendererInfo.LineFormat = seriesRendererInfo.LineFormat;
					if (point._lineFormat != null && !point._lineFormat.Color.IsEmpty)
					{
						pointRendererInfo.LineFormat = new XPen(point._lineFormat.Color);
					}
					if (point._fillFormat != null && !point._fillFormat.Color.IsEmpty)
					{
						pointRendererInfo.FillFormat = new XSolidBrush(point._fillFormat.Color);
					}
					else
					{
						pointRendererInfo.FillFormat = new XSolidBrush(PieColors.Item(j));
					}
					pointRendererInfo.LineFormat.LineJoin = XLineJoin.Round;
				}
				seriesRendererInfo.PointRendererInfos[j] = pointRendererInfo;
			}
		}
	}
}
