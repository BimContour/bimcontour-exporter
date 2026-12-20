using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class BarGridlinesRenderer : GridlinesRenderer
{
	internal BarGridlinesRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.PlotAreaRendererInfo.Rect.IsEmpty)
		{
			return;
		}
		AxisRendererInfo xAxisRendererInfo = chartRendererInfo.XAxisRendererInfo;
		AxisRendererInfo yAxisRendererInfo = chartRendererInfo.YAxisRendererInfo;
		if (xAxisRendererInfo == null || yAxisRendererInfo == null)
		{
			return;
		}
		double minimumScale = xAxisRendererInfo.MinimumScale;
		double maximumScale = xAxisRendererInfo.MaximumScale;
		double minimumScale2 = yAxisRendererInfo.MinimumScale;
		double maximumScale2 = yAxisRendererInfo.MaximumScale;
		double majorTick = xAxisRendererInfo.MajorTick;
		double majorTick2 = yAxisRendererInfo.MajorTick;
		double minorTick = xAxisRendererInfo.MinorTick;
		double minorTick2 = yAxisRendererInfo.MinorTick;
		_ = xAxisRendererInfo.MajorTick;
		XMatrix matrix = chartRendererInfo.PlotAreaRendererInfo.Matrix;
		XGraphics graphics = _rendererParms.Graphics;
		XPoint[] array = new XPoint[2];
		if (xAxisRendererInfo.MinorGridlinesLineFormat != null)
		{
			LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, xAxisRendererInfo.MinorGridlinesLineFormat);
			for (double num = minimumScale + minorTick; num < maximumScale; num += minorTick)
			{
				array[0].Y = num;
				array[0].X = minimumScale2;
				array[1].Y = num;
				array[1].X = maximumScale2;
				matrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (xAxisRendererInfo.MajorGridlinesLineFormat != null)
		{
			LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, xAxisRendererInfo.MajorGridlinesLineFormat);
			for (double num2 = minimumScale; num2 <= maximumScale; num2 += majorTick)
			{
				array[0].Y = num2;
				array[0].X = minimumScale2;
				array[1].Y = num2;
				array[1].X = maximumScale2;
				matrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (yAxisRendererInfo.MinorGridlinesLineFormat != null)
		{
			LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, yAxisRendererInfo.MinorGridlinesLineFormat);
			for (double num3 = minimumScale2 + minorTick2; num3 < maximumScale2; num3 += minorTick2)
			{
				array[0].Y = minimumScale;
				array[0].X = num3;
				array[1].Y = maximumScale;
				array[1].X = num3;
				matrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (yAxisRendererInfo.MajorGridlinesLineFormat != null)
		{
			LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, yAxisRendererInfo.MajorGridlinesLineFormat);
			for (double num4 = minimumScale2; num4 <= maximumScale2; num4 += majorTick2)
			{
				array[0].Y = minimumScale;
				array[0].X = num4;
				array[1].Y = maximumScale;
				array[1].X = num4;
				matrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
	}
}
