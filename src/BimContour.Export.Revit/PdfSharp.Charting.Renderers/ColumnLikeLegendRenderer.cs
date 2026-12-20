using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ColumnLikeLegendRenderer : LegendRenderer
{
	internal ColumnLikeLegendRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		LegendRendererInfo legendRendererInfo = null;
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.Chart._legend != null)
		{
			legendRendererInfo = new LegendRendererInfo();
			legendRendererInfo.Legend = chartRendererInfo.Chart._legend;
			legendRendererInfo.Font = Converter.ToXFont(legendRendererInfo.Legend._font, chartRendererInfo.DefaultFont);
			legendRendererInfo.FontColor = new XSolidBrush(XColors.Black);
			if (legendRendererInfo.Legend._lineFormat != null)
			{
				legendRendererInfo.BorderPen = Converter.ToXPen(legendRendererInfo.Legend._lineFormat, XColors.Black, 0.14);
			}
			legendRendererInfo.Entries = new LegendEntryRendererInfo[chartRendererInfo.SeriesRendererInfos.Length];
			int num = 0;
			SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
			foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
			{
				LegendEntryRendererInfo legendEntryRendererInfo = new LegendEntryRendererInfo
				{
					SeriesRendererInfo = seriesRendererInfo,
					LegendRendererInfo = legendRendererInfo,
					EntryText = seriesRendererInfo.Series.Name
				};
				if (seriesRendererInfo.MarkerRendererInfo != null)
				{
					ref XSize markerSize = ref legendEntryRendererInfo.MarkerSize;
					double width = (legendEntryRendererInfo.MarkerSize.Height = seriesRendererInfo.MarkerRendererInfo.MarkerSize.Point);
					markerSize.Width = width;
					legendEntryRendererInfo.MarkerPen = new XPen(seriesRendererInfo.MarkerRendererInfo.MarkerForegroundColor);
					legendEntryRendererInfo.MarkerBrush = new XSolidBrush(seriesRendererInfo.MarkerRendererInfo.MarkerBackgroundColor);
				}
				else
				{
					legendEntryRendererInfo.MarkerPen = seriesRendererInfo.LineFormat;
					legendEntryRendererInfo.MarkerBrush = seriesRendererInfo.FillFormat;
				}
				if (chartRendererInfo.Chart._type == ChartType.ColumnStacked2D)
				{
					legendRendererInfo.Entries[chartRendererInfo.SeriesRendererInfos.Length - num++ - 1] = legendEntryRendererInfo;
				}
				else
				{
					legendRendererInfo.Entries[num++] = legendEntryRendererInfo;
				}
			}
		}
		return legendRendererInfo;
	}
}
