using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class ColumnLikePlotAreaRenderer : PlotAreaRenderer
{
	internal ColumnLikePlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		double num = chartRendererInfo.XAxisRendererInfo?.MinimumScale ?? 0.0;
		double num2 = chartRendererInfo.XAxisRendererInfo?.MaximumScale ?? 0.0;
		double num3 = chartRendererInfo.YAxisRendererInfo?.MinimumScale ?? 0.0;
		double num4 = chartRendererInfo.YAxisRendererInfo?.MaximumScale ?? 0.0;
		XRect rect = chartRendererInfo.PlotAreaRendererInfo.Rect;
		chartRendererInfo.PlotAreaRendererInfo.Matrix = default;
		chartRendererInfo.PlotAreaRendererInfo.Matrix.TranslatePrepend(0.0 - num, num4);
		chartRendererInfo.PlotAreaRendererInfo.Matrix.Scale(rect.Width / num2, rect.Height / (num4 - num3), XMatrixOrder.Append);
		chartRendererInfo.PlotAreaRendererInfo.Matrix.ScalePrepend(1.0, -1.0);
		chartRendererInfo.PlotAreaRendererInfo.Matrix.Translate(rect.X, rect.Y, XMatrixOrder.Append);
	}
}
