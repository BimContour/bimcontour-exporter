using System.Globalization;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PieLegendRenderer : LegendRenderer
{
	internal PieLegendRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo? Init()
	{
		LegendRendererInfo legendRendererInfo = null;
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.Chart._legend != null)
		{
			legendRendererInfo = new LegendRendererInfo
			{
				Legend = chartRendererInfo.Chart._legend
			};
			legendRendererInfo.Font = Converter.ToXFont(legendRendererInfo.Legend._font, chartRendererInfo.DefaultFont);
			legendRendererInfo.FontColor = new XSolidBrush(XColors.Black);
			if (legendRendererInfo.Legend._lineFormat != null)
			{
				legendRendererInfo.BorderPen = Converter.ToXPen(legendRendererInfo.Legend._lineFormat, XColors.Black, 0.14);
			}
			XSeries xSeries = null;
			if (chartRendererInfo.Chart._xValues != null)
			{
				xSeries = chartRendererInfo.Chart._xValues[0];
			}
			int num = 0;
			SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
			legendRendererInfo.Entries = new LegendEntryRendererInfo[seriesRendererInfo.PointRendererInfos.Length];
			PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
			foreach (PointRendererInfo pointRendererInfo in pointRendererInfos)
			{
				LegendEntryRendererInfo legendEntryRendererInfo = new LegendEntryRendererInfo
				{
					SeriesRendererInfo = seriesRendererInfo,
					LegendRendererInfo = legendRendererInfo,
					EntryText = ""
				};
				if (xSeries != null)
				{
					if (xSeries.Count > num)
					{
						legendEntryRendererInfo.EntryText = xSeries[num]?.ValueField ?? NRT.ThrowOnNull<string>();
					}
				}
				else
				{
					legendEntryRendererInfo.EntryText = (num + 1).ToString(CultureInfo.InvariantCulture);
				}
				legendEntryRendererInfo.MarkerPen = pointRendererInfo.LineFormat;
				legendEntryRendererInfo.MarkerBrush = pointRendererInfo.FillFormat;
				legendRendererInfo.Entries[num++] = legendEntryRendererInfo;
			}
		}
		return legendRendererInfo;
	}
}
