namespace PdfSharp.Charting.Renderers;

internal class CombinationRendererInfo : ChartRendererInfo
{
	public SeriesRendererInfo[] CommonSeriesRendererInfos;

	public SeriesRendererInfo[]? AreaSeriesRendererInfos;

	public SeriesRendererInfo[]? ColumnSeriesRendererInfos;

	public SeriesRendererInfo[]? LineSeriesRendererInfos;
}
