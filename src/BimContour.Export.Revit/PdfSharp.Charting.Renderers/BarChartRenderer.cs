using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class BarChartRenderer : ChartRenderer
{
	internal BarChartRenderer(RendererParameters parms)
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
		LegendRenderer legendRenderer = GetLegendRenderer();
		chartRendererInfo.LegendRendererInfo = (LegendRendererInfo)legendRenderer.Init();
		AxisRenderer axisRenderer = new VerticalXAxisRenderer(_rendererParms);
		chartRendererInfo.XAxisRendererInfo = (AxisRendererInfo)axisRenderer.Init();
		AxisRenderer yAxisRenderer = GetYAxisRenderer();
		chartRendererInfo.YAxisRendererInfo = (AxisRendererInfo)yAxisRenderer.Init();
		_ = chartRendererInfo.Chart.PlotArea;
		PlotAreaRenderer plotAreaRenderer = GetPlotAreaRenderer();
		chartRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)plotAreaRenderer.Init();
		new BarDataLabelRenderer(_rendererParms).Init();
		return chartRendererInfo;
	}

	internal override void Format()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		GetLegendRenderer().Format();
		new VerticalXAxisRenderer(_rendererParms).Format();
		GetYAxisRenderer().Format();
		if (chartRendererInfo.XAxisRendererInfo != null && chartRendererInfo.YAxisRendererInfo != null)
		{
			XRect xRect = LayoutLegend();
			chartRendererInfo.XAxisRendererInfo.X = xRect.Left;
			chartRendererInfo.XAxisRendererInfo.Y = xRect.Top;
			chartRendererInfo.XAxisRendererInfo.Height = xRect.Height - chartRendererInfo.YAxisRendererInfo.Height;
			chartRendererInfo.YAxisRendererInfo.X = xRect.Left + chartRendererInfo.XAxisRendererInfo.Width;
			chartRendererInfo.YAxisRendererInfo.Y = xRect.Bottom - chartRendererInfo.YAxisRendererInfo.Height;
			chartRendererInfo.YAxisRendererInfo.Width = xRect.Width - chartRendererInfo.XAxisRendererInfo.Width;
			chartRendererInfo.PlotAreaRendererInfo.X = chartRendererInfo.YAxisRendererInfo.X;
			chartRendererInfo.PlotAreaRendererInfo.Y = chartRendererInfo.XAxisRendererInfo.Y;
			chartRendererInfo.PlotAreaRendererInfo.Width = chartRendererInfo.YAxisRendererInfo.InnerRect.Width;
			chartRendererInfo.PlotAreaRendererInfo.Height = chartRendererInfo.XAxisRendererInfo.Height;
			GetPlotAreaRenderer().Format();
			new BarDataLabelRenderer(_rendererParms).Format();
		}
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		GetLegendRenderer().Draw();
		new WallRenderer(_rendererParms).Draw();
		new BarGridlinesRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		GetPlotAreaRenderer().Draw();
		new BarDataLabelRenderer(_rendererParms).Draw();
		if (chartRendererInfo.XAxisRendererInfo?.Axis != null)
		{
			new VerticalXAxisRenderer(_rendererParms).Draw();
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
			ChartType.Bar2D => (PlotAreaRenderer)new BarClusteredPlotAreaRenderer(_rendererParms), 
			ChartType.BarStacked2D => new BarStackedPlotAreaRenderer(_rendererParms), 
			_ => throw new InvalidOperationException("Chart type is not valid."), 
		};
	}

	private LegendRenderer GetLegendRenderer()
	{
		return ((Chart)_rendererParms.DrawingItem)._type switch
		{
			ChartType.Bar2D => (LegendRenderer)new BarClusteredLegendRenderer(_rendererParms), 
			ChartType.BarStacked2D => new ColumnLikeLegendRenderer(_rendererParms), 
			_ => throw new InvalidOperationException("Chart type is not valid."), 
		};
	}

	private YAxisRenderer GetYAxisRenderer()
	{
		return ((Chart)_rendererParms.DrawingItem)._type switch
		{
			ChartType.Bar2D => (YAxisRenderer)new HorizontalYAxisRenderer(_rendererParms), 
			ChartType.BarStacked2D => new HorizontalStackedYAxisRenderer(_rendererParms), 
			_ => throw new InvalidOperationException("Chart type is not valid."), 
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
			seriesRendererInfo.LineFormat = Converter.ToXPen(seriesRendererInfo.Series?._lineFormat, XColors.Black, ChartRenderer.DefaultSeriesLineWidth);
			seriesRendererInfo.FillFormat = Converter.ToXBrush(seriesRendererInfo.Series?._fillFormat, ColumnColors.Item(num++));
			PointRendererInfo[] pointRendererInfos = new ColumnRendererInfo[(seriesRendererInfo.Series?._seriesElements?.Count).GetValueOrDefault()];
			seriesRendererInfo.PointRendererInfos = pointRendererInfos;
			for (int j = 0; j < seriesRendererInfo.PointRendererInfos.Length; j++)
			{
				PointRendererInfo pointRendererInfo = new ColumnRendererInfo();
				Point point = seriesRendererInfo.Series?._seriesElements?[j] ?? null;
				pointRendererInfo.Point = point ?? NRT.ThrowOnNull<Point>();
				if (point != null)
				{
					pointRendererInfo.LineFormat = seriesRendererInfo.LineFormat;
					pointRendererInfo.FillFormat = seriesRendererInfo.FillFormat;
					LineFormat lineFormat = point._lineFormat;
					if (lineFormat != null && !lineFormat.Color.IsEmpty)
					{
						pointRendererInfo.LineFormat = Converter.ToXPen(point._lineFormat, seriesRendererInfo.LineFormat);
					}
					FillFormat fillFormat = point._fillFormat;
					if (fillFormat != null && !fillFormat.Color.IsEmpty)
					{
						pointRendererInfo.FillFormat = new XSolidBrush(point._fillFormat.Color);
					}
				}
				seriesRendererInfo.PointRendererInfos[j] = pointRendererInfo;
			}
		}
	}
}
