using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ChartRendererInfo : AreaRendererInfo
{
	public Chart Chart;

	public AxisRendererInfo? XAxisRendererInfo;

	public AxisRendererInfo? YAxisRendererInfo;

	public PlotAreaRendererInfo PlotAreaRendererInfo;

	public LegendRendererInfo? LegendRendererInfo;

	public SeriesRendererInfo[] SeriesRendererInfos;

	private XFont? _defaultFont;

	private XFont? _defaultDataLabelFont;

	public XFont DefaultFont => _defaultFont ?? (_defaultFont = Converter.ToXFont(Chart._font, new XFont("Arial", 12.0, XFontStyleEx.Regular)));

	public XFont DefaultDataLabelFont => _defaultDataLabelFont ?? (_defaultDataLabelFont = Converter.ToXFont(Chart._font, new XFont("Arial", 10.0, XFontStyleEx.Regular)));
}
