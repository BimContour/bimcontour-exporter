using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class AreaPlotAreaRenderer : ColumnLikePlotAreaRenderer
{
	internal AreaPlotAreaRenderer(RendererParameters parms)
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
			XPoint[] array = new XPoint[count + 2];
			array[0] = new XPoint(num / 2.0, 0.0);
			for (int j = 0; j < count; j++)
			{
				double num2 = seriesRendererInfo.Series.Elements[j].Value;
				if (double.IsNaN(num2))
				{
					num2 = 0.0;
				}
				array[j + 1] = new XPoint((double)j + num / 2.0, num2);
			}
			array[count + 1] = new XPoint((double)(count - 1) + num / 2.0, 0.0);
			matrix.TransformPoints(array);
			graphics.DrawPolygon(seriesRendererInfo.LineFormat, seriesRendererInfo.FillFormat, array, XFillMode.Winding);
		}
		graphics.Restore(state);
	}
}
