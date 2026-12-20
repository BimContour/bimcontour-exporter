using System;
using System.Collections.Generic;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class CombinationChartRenderer : ChartRenderer
{
	internal CombinationChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		CombinationRendererInfo combinationRendererInfo = new CombinationRendererInfo();
		combinationRendererInfo.Chart = (Chart)_rendererParms.DrawingItem;
		_rendererParms.RendererInfo = combinationRendererInfo;
		InitSeriesRendererInfo();
		DistributeSeries();
		if (combinationRendererInfo.AreaSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.AreaSeriesRendererInfos;
			new AreaChartRenderer(_rendererParms).InitSeries();
		}
		if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
			new ColumnChartRenderer(_rendererParms).InitSeries();
		}
		if (combinationRendererInfo.LineSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.LineSeriesRendererInfos;
			new LineChartRenderer(_rendererParms).InitSeries();
		}
		combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.CommonSeriesRendererInfos;
		LegendRenderer legendRenderer = new ColumnLikeLegendRenderer(_rendererParms);
		combinationRendererInfo.LegendRendererInfo = (LegendRendererInfo)legendRenderer.Init();
		AxisRenderer axisRenderer = new HorizontalXAxisRenderer(_rendererParms);
		combinationRendererInfo.XAxisRendererInfo = (AxisRendererInfo)axisRenderer.Init();
		AxisRenderer axisRenderer2 = new VerticalYAxisRenderer(_rendererParms);
		combinationRendererInfo.YAxisRendererInfo = (AxisRendererInfo)axisRenderer2.Init();
		_ = combinationRendererInfo.Chart.PlotArea;
		PlotAreaRenderer plotAreaRenderer = new AreaPlotAreaRenderer(_rendererParms);
		combinationRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)plotAreaRenderer.Init();
		if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
			new ColumnDataLabelRenderer(_rendererParms).Init();
		}
		return combinationRendererInfo;
	}

	internal override void Format()
	{
		CombinationRendererInfo combinationRendererInfo = (CombinationRendererInfo)_rendererParms.RendererInfo;
		combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.CommonSeriesRendererInfos;
		new ColumnLikeLegendRenderer(_rendererParms).Format();
		new HorizontalXAxisRenderer(_rendererParms).Format();
		new VerticalYAxisRenderer(_rendererParms).Format();
		if (combinationRendererInfo.XAxisRendererInfo != null && combinationRendererInfo.YAxisRendererInfo != null)
		{
			XRect xRect = LayoutLegend();
			combinationRendererInfo.XAxisRendererInfo.X = xRect.Left + combinationRendererInfo.YAxisRendererInfo.Width;
			combinationRendererInfo.XAxisRendererInfo.Y = xRect.Bottom - combinationRendererInfo.XAxisRendererInfo.Height;
			combinationRendererInfo.XAxisRendererInfo.Width = xRect.Width - combinationRendererInfo.YAxisRendererInfo.Width;
			combinationRendererInfo.YAxisRendererInfo.X = xRect.Left;
			combinationRendererInfo.YAxisRendererInfo.Y = xRect.Top;
			combinationRendererInfo.YAxisRendererInfo.Height = xRect.Height - combinationRendererInfo.XAxisRendererInfo.Height;
			combinationRendererInfo.PlotAreaRendererInfo.X = combinationRendererInfo.XAxisRendererInfo.X;
			combinationRendererInfo.PlotAreaRendererInfo.Y = combinationRendererInfo.YAxisRendererInfo.InnerRect.Y;
			combinationRendererInfo.PlotAreaRendererInfo.Width = combinationRendererInfo.XAxisRendererInfo.Width;
			combinationRendererInfo.PlotAreaRendererInfo.Height = combinationRendererInfo.YAxisRendererInfo.InnerRect.Height;
			if (combinationRendererInfo.AreaSeriesRendererInfos != null)
			{
				combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.AreaSeriesRendererInfos;
				new AreaPlotAreaRenderer(_rendererParms).Format();
			}
			if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
			{
				combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
				new ColumnClusteredPlotAreaRenderer(_rendererParms).Format();
			}
			if (combinationRendererInfo.LineSeriesRendererInfos != null)
			{
				combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.LineSeriesRendererInfos;
				new LinePlotAreaRenderer(_rendererParms).Format();
			}
			if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
			{
				combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
				new ColumnDataLabelRenderer(_rendererParms).Format();
			}
		}
	}

	internal override void Draw()
	{
		CombinationRendererInfo combinationRendererInfo = (CombinationRendererInfo)_rendererParms.RendererInfo;
		combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.CommonSeriesRendererInfos;
		new ColumnLikeLegendRenderer(_rendererParms).Draw();
		new WallRenderer(_rendererParms).Draw();
		new ColumnLikeGridlinesRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		if (combinationRendererInfo.AreaSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.AreaSeriesRendererInfos;
			new AreaPlotAreaRenderer(_rendererParms).Draw();
		}
		if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
			new ColumnClusteredPlotAreaRenderer(_rendererParms).Draw();
		}
		if (combinationRendererInfo.LineSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.LineSeriesRendererInfos;
			new LinePlotAreaRenderer(_rendererParms).Draw();
		}
		if (combinationRendererInfo.ColumnSeriesRendererInfos != null)
		{
			combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.ColumnSeriesRendererInfos;
			new ColumnDataLabelRenderer(_rendererParms).Draw();
		}
		combinationRendererInfo.SeriesRendererInfos = combinationRendererInfo.CommonSeriesRendererInfos;
		if (combinationRendererInfo.XAxisRendererInfo?.Axis != null)
		{
			new HorizontalXAxisRenderer(_rendererParms).Draw();
		}
		if (combinationRendererInfo.YAxisRendererInfo?.Axis != null)
		{
			new VerticalYAxisRenderer(_rendererParms).Draw();
		}
	}

	private void InitSeriesRendererInfo()
	{
		CombinationRendererInfo combinationRendererInfo = (CombinationRendererInfo)_rendererParms.RendererInfo;
		SeriesCollection seriesCollection = combinationRendererInfo.Chart.SeriesCollection;
		combinationRendererInfo.SeriesRendererInfos = new SeriesRendererInfo[seriesCollection.Count];
		for (int i = 0; i < seriesCollection.Count; i++)
		{
			SeriesRendererInfo seriesRendererInfo = new SeriesRendererInfo();
			seriesRendererInfo.Series = seriesCollection[i];
			combinationRendererInfo.SeriesRendererInfos[i] = seriesRendererInfo;
		}
	}

	private void DistributeSeries()
	{
		CombinationRendererInfo combinationRendererInfo = (CombinationRendererInfo)_rendererParms.RendererInfo;
		List<SeriesRendererInfo> list = new List<SeriesRendererInfo>();
		List<SeriesRendererInfo> list2 = new List<SeriesRendererInfo>();
		List<SeriesRendererInfo> list3 = new List<SeriesRendererInfo>();
		SeriesRendererInfo[] seriesRendererInfos = combinationRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			switch (seriesRendererInfo.Series._chartType)
			{
			case ChartType.Area2D:
				list.Add(seriesRendererInfo);
				break;
			case ChartType.Column2D:
				list2.Add(seriesRendererInfo);
				break;
			case ChartType.Line:
				list3.Add(seriesRendererInfo);
				break;
			default:
				throw new InvalidOperationException(PSCSR.InvalidChartTypeForCombination(seriesRendererInfo.Series._chartType));
			}
		}
		combinationRendererInfo.CommonSeriesRendererInfos = combinationRendererInfo.SeriesRendererInfos;
		if (list.Count > 0)
		{
			combinationRendererInfo.AreaSeriesRendererInfos = new SeriesRendererInfo[list.Count];
			list.CopyTo(combinationRendererInfo.AreaSeriesRendererInfos);
		}
		if (list2.Count > 0)
		{
			combinationRendererInfo.ColumnSeriesRendererInfos = new SeriesRendererInfo[list2.Count];
			list2.CopyTo(combinationRendererInfo.ColumnSeriesRendererInfos);
		}
		if (list3.Count > 0)
		{
			combinationRendererInfo.LineSeriesRendererInfos = new SeriesRendererInfo[list3.Count];
			list3.CopyTo(combinationRendererInfo.LineSeriesRendererInfos);
		}
	}
}
