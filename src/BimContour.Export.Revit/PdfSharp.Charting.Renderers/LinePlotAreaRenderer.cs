using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class LinePlotAreaRenderer : ColumnLikePlotAreaRenderer
{
	internal LinePlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		XRect rect = chartRendererInfo.PlotAreaRendererInfo.Rect;
		if (rect.IsEmpty)
		{
			return;
		}
		XGraphics graphics = _rendererParms.Graphics;
		XGraphicsState state = graphics.Save();
		graphics.IntersectClip(rect);
		XMatrix matrix = chartRendererInfo.PlotAreaRendererInfo.Matrix;
		double num = chartRendererInfo.XAxisRendererInfo?.MajorTick ?? 0.0;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			int count = seriesRendererInfo.Series.Elements.Count;
			XPoint[] array = new XPoint[count];
			for (int j = 0; j < count; j++)
			{
				double num2 = seriesRendererInfo.Series.Elements[j].Value;
				if (double.IsNaN(num2))
				{
					num2 = 0.0;
				}
				array[j] = new XPoint((double)j + num / 2.0, num2);
			}
			matrix.TransformPoints(array);
			graphics.DrawLines(seriesRendererInfo.LineFormat, array);
			DrawMarker(graphics, array, seriesRendererInfo);
		}
		graphics.Restore(state);
	}

	private void DrawMarker(XGraphics graphics, XPoint[] points, SeriesRendererInfo rendererInfo)
	{
		foreach (XPoint pos in points)
		{
			MarkerRenderer.Draw(graphics, pos, rendererInfo.MarkerRendererInfo);
		}
	}
}
