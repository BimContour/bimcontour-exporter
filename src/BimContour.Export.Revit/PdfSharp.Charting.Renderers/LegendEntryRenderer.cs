using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class LegendEntryRenderer : Renderer
{
	private const double MarkerWidth = 4.3;

	private const double MaxLegendMarkerWidth = 7.0;

	private const double MaxLegendMarkerHeight = 7.0;

	private const double SpacingBetweenMarkerAndText = 4.3;

	internal LegendEntryRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		XGraphics graphics = _rendererParms.Graphics;
		LegendEntryRendererInfo legendEntryRendererInfo = (LegendEntryRendererInfo)_rendererParms.RendererInfo;
		legendEntryRendererInfo.MarkerArea.Width = 7.0;
		legendEntryRendererInfo.MarkerArea.Height = 7.0;
		legendEntryRendererInfo.MarkerSize = default;
		legendEntryRendererInfo.MarkerSize.Width = legendEntryRendererInfo.MarkerArea.Width;
		legendEntryRendererInfo.MarkerSize.Height = legendEntryRendererInfo.MarkerArea.Height;
		if (legendEntryRendererInfo.SeriesRendererInfo.Series._chartType == ChartType.Line)
		{
			legendEntryRendererInfo.MarkerArea.Width *= 3.0;
		}
		legendEntryRendererInfo.Width = legendEntryRendererInfo.MarkerArea.Width;
		legendEntryRendererInfo.Height = legendEntryRendererInfo.MarkerArea.Height;
		if (legendEntryRendererInfo.EntryText != "")
		{
			legendEntryRendererInfo.TextSize = graphics.MeasureString(legendEntryRendererInfo.EntryText, legendEntryRendererInfo.LegendRendererInfo.Font);
			if (legendEntryRendererInfo.SeriesRendererInfo.Series._chartType == ChartType.Line)
			{
				legendEntryRendererInfo.MarkerSize.Width = legendEntryRendererInfo.SeriesRendererInfo.MarkerRendererInfo.MarkerSize.Value;
				legendEntryRendererInfo.MarkerArea.Width = Math.Max(3.0 * legendEntryRendererInfo.MarkerSize.Width, legendEntryRendererInfo.MarkerArea.Width);
			}
			legendEntryRendererInfo.MarkerArea.Height = Math.Min(legendEntryRendererInfo.MarkerArea.Height, legendEntryRendererInfo.TextSize.Height);
			legendEntryRendererInfo.MarkerSize.Height = Math.Min(legendEntryRendererInfo.MarkerSize.Height, legendEntryRendererInfo.TextSize.Height);
			legendEntryRendererInfo.Width = legendEntryRendererInfo.TextSize.Width + legendEntryRendererInfo.MarkerArea.Width + 4.3;
			legendEntryRendererInfo.Height = legendEntryRendererInfo.TextSize.Height;
		}
	}

	internal override void Draw()
	{
		XGraphics graphics = _rendererParms.Graphics;
		LegendEntryRendererInfo legendEntryRendererInfo = (LegendEntryRendererInfo)_rendererParms.RendererInfo;
		if (legendEntryRendererInfo.SeriesRendererInfo.Series._chartType == ChartType.Line)
		{
			graphics.DrawLine(pt1: new XPoint(legendEntryRendererInfo.X, legendEntryRendererInfo.Y + legendEntryRendererInfo.Height / 2.0), pt2: new XPoint(legendEntryRendererInfo.X + legendEntryRendererInfo.MarkerArea.Width, legendEntryRendererInfo.Y + legendEntryRendererInfo.Height / 2.0), pen: new XPen(((XSolidBrush)legendEntryRendererInfo.MarkerBrush).Color));
			double x = legendEntryRendererInfo.X + legendEntryRendererInfo.MarkerArea.Width / 2.0;
			XPoint pos = new XPoint(x, legendEntryRendererInfo.Y + legendEntryRendererInfo.Height / 2.0);
			MarkerRenderer.Draw(graphics, pos, legendEntryRendererInfo.SeriesRendererInfo.MarkerRendererInfo);
		}
		else
		{
			XRect rect = new XRect(legendEntryRendererInfo.X, legendEntryRendererInfo.Y, legendEntryRendererInfo.MarkerArea.Width, legendEntryRendererInfo.MarkerArea.Height);
			rect.Y += (legendEntryRendererInfo.Height - legendEntryRendererInfo.MarkerArea.Height) / 2.0;
			graphics.DrawRectangle(legendEntryRendererInfo.MarkerPen, legendEntryRendererInfo.MarkerBrush, rect);
		}
		if (legendEntryRendererInfo.EntryText.Length > 0)
		{
			XRect rect = legendEntryRendererInfo.Rect;
			rect.X += legendEntryRendererInfo.MarkerArea.Width + 4.3;
			XStringFormat xStringFormat = new XStringFormat();
			xStringFormat.LineAlignment = XLineAlignment.Near;
			graphics.DrawString(legendEntryRendererInfo.EntryText, legendEntryRendererInfo.LegendRendererInfo.Font, legendEntryRendererInfo.LegendRendererInfo.FontColor, rect, xStringFormat);
		}
	}
}
