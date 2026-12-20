using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class AreaChartRenderer : ColumnLikeChartRenderer
{
	internal AreaChartRenderer(RendererParameters parms)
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
		AxisRenderer axisRenderer2 = new VerticalYAxisRenderer(_rendererParms);
		chartRendererInfo.YAxisRendererInfo = (AxisRendererInfo)axisRenderer2.Init();
		_ = chartRendererInfo.Chart.PlotArea;
		PlotAreaRenderer plotAreaRenderer = new AreaPlotAreaRenderer(_rendererParms);
		chartRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)plotAreaRenderer.Init();
		return chartRendererInfo;
	}

	internal override void Format()
	{
		_ = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Format();
		new HorizontalXAxisRenderer(_rendererParms).Format();
		new VerticalYAxisRenderer(_rendererParms).Format();
		CalcLayout();
		new AreaPlotAreaRenderer(_rendererParms).Format();
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Draw();
		new WallRenderer(_rendererParms).Draw();
		new ColumnLikeGridlinesRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		new AreaPlotAreaRenderer(_rendererParms).Draw();
		if (chartRendererInfo.XAxisRendererInfo?.Axis != null)
		{
			new HorizontalXAxisRenderer(_rendererParms).Draw();
		}
		if (chartRendererInfo.YAxisRendererInfo?.Axis != null)
		{
			new VerticalYAxisRenderer(_rendererParms).Draw();
		}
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
			SeriesElements seriesElements = seriesRendererInfo.Series._seriesElements;
			if (seriesElements == null)
			{
				continue;
			}
			seriesRendererInfo.PointRendererInfos = new PointRendererInfo[seriesElements.Count];
			for (int j = 0; j < seriesRendererInfo.PointRendererInfos.Length; j++)
			{
				PointRendererInfo pointRendererInfo = new PointRendererInfo();
				Point point = (pointRendererInfo.Point = seriesElements[j]);
				if (point != null)
				{
					pointRendererInfo.LineFormat = seriesRendererInfo.LineFormat;
					pointRendererInfo.FillFormat = seriesRendererInfo.FillFormat;
					if (point._lineFormat != null && !point._lineFormat.Color.IsEmpty)
					{
						pointRendererInfo.LineFormat = new XPen(point._lineFormat.Color, point._lineFormat.Width.Point);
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
