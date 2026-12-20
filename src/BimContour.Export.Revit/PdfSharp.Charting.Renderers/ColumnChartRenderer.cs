using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ColumnChartRenderer : ColumnLikeChartRenderer
{
	internal ColumnChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		ChartRendererInfo chartRendererInfo = new ChartRendererInfo
		{
			Chart = (Chart)_rendererParms.DrawingItem
		};
		_rendererParms.RendererInfo = chartRendererInfo;
		InitSeriesRendererInfo();
		LegendRenderer legendRenderer = new ColumnLikeLegendRenderer(_rendererParms);
		chartRendererInfo.LegendRendererInfo = (LegendRendererInfo)legendRenderer.Init();
		AxisRenderer axisRenderer = new HorizontalXAxisRenderer(_rendererParms);
		chartRendererInfo.XAxisRendererInfo = (AxisRendererInfo)axisRenderer.Init();
		AxisRenderer yAxisRenderer = GetYAxisRenderer();
		chartRendererInfo.YAxisRendererInfo = (AxisRendererInfo)yAxisRenderer.Init();
		_ = chartRendererInfo.Chart.PlotArea;
		PlotAreaRenderer plotAreaRenderer = GetPlotAreaRenderer();
		chartRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)plotAreaRenderer.Init();
		new ColumnDataLabelRenderer(_rendererParms).Init();
		return chartRendererInfo;
	}

	internal override void Format()
	{
		_ = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Format();
		new HorizontalXAxisRenderer(_rendererParms).Format();
		GetYAxisRenderer().Format();
		CalcLayout();
		GetPlotAreaRenderer().Format();
		new ColumnDataLabelRenderer(_rendererParms).Format();
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Draw();
		new WallRenderer(_rendererParms).Draw();
		new ColumnLikeGridlinesRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		GetPlotAreaRenderer().Draw();
		new ColumnDataLabelRenderer(_rendererParms).Draw();
		if (chartRendererInfo.XAxisRendererInfo?.Axis != null)
		{
			new HorizontalXAxisRenderer(_rendererParms).Draw();
		}
		if (chartRendererInfo.YAxisRendererInfo?.Axis != null)
		{
			GetYAxisRenderer().Draw();
		}
	}

	private PlotAreaRenderer GetPlotAreaRenderer()
	{
		return ((Chart)_rendererParms.DrawingItem)._type switch
		{
			ChartType.Column2D => (PlotAreaRenderer)new ColumnClusteredPlotAreaRenderer(_rendererParms), 
			ChartType.ColumnStacked2D => new ColumnStackedPlotAreaRenderer(_rendererParms), 
			_ => throw new InvalidOperationException("Invalid chart type."), 
		};
	}

	private YAxisRenderer GetYAxisRenderer()
	{
		return ((Chart)_rendererParms.DrawingItem)._type switch
		{
			ChartType.Column2D => (YAxisRenderer)new VerticalYAxisRenderer(_rendererParms), 
			ChartType.ColumnStacked2D => new VerticalStackedYAxisRenderer(_rendererParms), 
			_ => throw new InvalidOperationException("Invalid chart type."), 
		};
	}

	private void InitSeriesRendererInfo()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		SeriesCollection seriesCollection = chartRendererInfo.Chart.SeriesCollection;
		chartRendererInfo.SeriesRendererInfos = new SeriesRendererInfo[seriesCollection.Count];
		for (int i = 0; i < seriesCollection.Count; i++)
		{
			SeriesRendererInfo seriesRendererInfo = new SeriesRendererInfo();
			seriesRendererInfo.Series = seriesCollection[i];
			chartRendererInfo.SeriesRendererInfos[i] = seriesRendererInfo;
		}
		InitSeries();
	}

	internal void InitSeries()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		int num = 0;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			seriesRendererInfo.LineFormat = Converter.ToXPen(seriesRendererInfo.Series._lineFormat, XColors.Black, ChartRenderer.DefaultSeriesLineWidth);
			seriesRendererInfo.FillFormat = Converter.ToXBrush(seriesRendererInfo.Series._fillFormat, ColumnColors.Item(num++));
			PointRendererInfo[] pointRendererInfos = new ColumnRendererInfo[seriesRendererInfo.Series._seriesElements?.Count ?? 0];
			seriesRendererInfo.PointRendererInfos = pointRendererInfos;
			for (int j = 0; j < seriesRendererInfo.PointRendererInfos.Length; j++)
			{
				PointRendererInfo pointRendererInfo = new ColumnRendererInfo();
				Point point = (pointRendererInfo.Point = seriesRendererInfo.Series._seriesElements?[j] ?? NRT.ThrowOnNull<Point>());
				if (point != null)
				{
					pointRendererInfo.LineFormat = seriesRendererInfo.LineFormat;
					pointRendererInfo.FillFormat = seriesRendererInfo.FillFormat;
					if (point._lineFormat != null)
					{
						pointRendererInfo.LineFormat = Converter.ToXPen(point._lineFormat, seriesRendererInfo.LineFormat);
					}
					if (point._fillFormat != null && !point._fillFormat.Color.IsEmpty)
					{
						pointRendererInfo.FillFormat = new XSolidBrush(point._fillFormat.Color);
					}
				}
				seriesRendererInfo.PointRendererInfos[j] = pointRendererInfo;
			}
		}
	}
}
