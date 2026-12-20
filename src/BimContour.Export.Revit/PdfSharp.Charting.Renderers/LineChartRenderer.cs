using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class LineChartRenderer : ColumnLikeChartRenderer
{
	internal LineChartRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		ChartRendererInfo chartRendererInfo = new ChartRendererInfo();
		chartRendererInfo.Chart = (Chart)_rendererParms.DrawingItem;
		_rendererParms.RendererInfo = chartRendererInfo;
		InitSeriesRendererInfo();
		LegendRenderer legendRenderer = new ColumnLikeLegendRenderer(_rendererParms);
		chartRendererInfo.LegendRendererInfo = (LegendRendererInfo)legendRenderer.Init();
		AxisRenderer axisRenderer = new HorizontalXAxisRenderer(_rendererParms);
		chartRendererInfo.XAxisRendererInfo = (AxisRendererInfo)axisRenderer.Init();
		AxisRenderer axisRenderer2 = new VerticalYAxisRenderer(_rendererParms);
		chartRendererInfo.YAxisRendererInfo = (AxisRendererInfo)axisRenderer2.Init();
		_ = chartRendererInfo.Chart.PlotArea;
		LinePlotAreaRenderer linePlotAreaRenderer = new LinePlotAreaRenderer(_rendererParms);
		chartRendererInfo.PlotAreaRendererInfo = (PlotAreaRendererInfo)linePlotAreaRenderer.Init();
		return chartRendererInfo;
	}

	internal override void Format()
	{
		_ = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Format();
		new HorizontalXAxisRenderer(_rendererParms).Format();
		new VerticalYAxisRenderer(_rendererParms).Format();
		CalcLayout();
		new LinePlotAreaRenderer(_rendererParms).Format();
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		new ColumnLikeLegendRenderer(_rendererParms).Draw();
		new WallRenderer(_rendererParms).Draw();
		new ColumnLikeGridlinesRenderer(_rendererParms).Draw();
		new PlotAreaBorderRenderer(_rendererParms).Draw();
		new LinePlotAreaRenderer(_rendererParms).Draw();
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
			if (seriesRendererInfo.Series.MarkerBackgroundColor.IsEmpty)
			{
				seriesRendererInfo.LineFormat = Converter.ToXPen(seriesRendererInfo.Series._lineFormat, LineColors.Item(num), ChartRenderer.DefaultSeriesLineWidth);
			}
			else
			{
				seriesRendererInfo.LineFormat = Converter.ToXPen(seriesRendererInfo.Series._lineFormat, seriesRendererInfo.Series.MarkerBackgroundColor, ChartRenderer.DefaultSeriesLineWidth);
			}
			seriesRendererInfo.LineFormat.LineJoin = XLineJoin.Bevel;
			MarkerRendererInfo markerRendererInfo = (seriesRendererInfo.MarkerRendererInfo = new MarkerRendererInfo());
			markerRendererInfo.MarkerForegroundColor = seriesRendererInfo.Series.MarkerForegroundColor;
			if (markerRendererInfo.MarkerForegroundColor.IsEmpty)
			{
				markerRendererInfo.MarkerForegroundColor = XColors.Black;
			}
			markerRendererInfo.MarkerBackgroundColor = seriesRendererInfo.Series.MarkerBackgroundColor;
			if (markerRendererInfo.MarkerBackgroundColor.IsEmpty)
			{
				markerRendererInfo.MarkerBackgroundColor = seriesRendererInfo.LineFormat.Color;
			}
			markerRendererInfo.MarkerSize = seriesRendererInfo.Series.MarkerSize;
			if (markerRendererInfo.MarkerSize.Point == 0.0)
			{
				markerRendererInfo.MarkerSize = XUnit.FromPoint(7.0);
			}
			if (!seriesRendererInfo.Series._markerStyleInitialized)
			{
				markerRendererInfo.MarkerStyle = (MarkerStyle)(num % 9 + 1);
			}
			else
			{
				markerRendererInfo.MarkerStyle = seriesRendererInfo.Series._markerStyle;
			}
			num++;
		}
	}
}
