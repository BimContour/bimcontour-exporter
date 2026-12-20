using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class ColumnPlotAreaRenderer : ColumnLikePlotAreaRenderer
{
	internal ColumnPlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		base.Format();
		CalcColumns();
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.PlotAreaRendererInfo.Rect.IsEmpty)
		{
			return;
		}
		XGraphics graphics = _rendererParms.Graphics;
		double x = chartRendererInfo.XAxisRendererInfo?.MinimumScale ?? 0.0;
		double x2 = chartRendererInfo.XAxisRendererInfo?.MaximumScale ?? 0.0;
		double num = chartRendererInfo.YAxisRendererInfo?.MinimumScale ?? 0.0;
		double num2 = chartRendererInfo.YAxisRendererInfo?.MaximumScale ?? 0.0;
		if ((chartRendererInfo.YAxisRendererInfo?.MajorGridlinesLineFormat != null || chartRendererInfo.YAxisRendererInfo?.MinorGridlinesLineFormat != null) && num < 0.0 && num2 > 0.0)
		{
			XPoint[] array = new XPoint[2];
			array[0].X = x;
			array[0].Y = 0.0;
			array[1].X = x2;
			array[1].Y = 0.0;
			chartRendererInfo.PlotAreaRendererInfo.Matrix.TransformPoints(array);
			LineFormatRenderer lineFormatRenderer = ((chartRendererInfo.YAxisRendererInfo.MinorGridlinesLineFormat == null) ? new LineFormatRenderer(graphics, chartRendererInfo.YAxisRendererInfo.MajorGridlinesLineFormat) : new LineFormatRenderer(graphics, chartRendererInfo.YAxisRendererInfo.MinorGridlinesLineFormat));
			lineFormatRenderer.DrawLine(array[0], array[1]);
		}
		XGraphicsState state = graphics.Save();
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		for (int i = 0; i < seriesRendererInfos.Length; i++)
		{
			PointRendererInfo[] pointRendererInfos = seriesRendererInfos[i].PointRendererInfos;
			for (int j = 0; j < pointRendererInfos.Length; j++)
			{
				ColumnRendererInfo columnRendererInfo = (pointRendererInfos[j] as ColumnRendererInfo) ?? throw new InvalidOperationException("ColumnRendererInfo expected.");
				if (IsDataInside(num, num2, columnRendererInfo.Point.Value))
				{
					graphics.DrawRectangle(columnRendererInfo.FillFormat, columnRendererInfo.Rect);
				}
			}
		}
		seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		for (int i = 0; i < seriesRendererInfos.Length; i++)
		{
			PointRendererInfo[] pointRendererInfos = seriesRendererInfos[i].PointRendererInfos;
			for (int j = 0; j < pointRendererInfos.Length; j++)
			{
				ColumnRendererInfo columnRendererInfo2 = (pointRendererInfos[j] as ColumnRendererInfo) ?? throw new InvalidOperationException("ColumnRendererInfo expected.");
				if (IsDataInside(num, num2, columnRendererInfo2.Point.Value) && columnRendererInfo2.LineFormat.Width > 0.0)
				{
					LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, columnRendererInfo2.LineFormat);
					lineFormatRenderer.DrawRectangle(columnRendererInfo2.Rect);
				}
			}
		}
		graphics.Restore(state);
	}

	protected abstract void CalcColumns();

	protected abstract bool IsDataInside(double yMin, double yMax, double yValue);
}
