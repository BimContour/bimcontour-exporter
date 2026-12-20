using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class VerticalYAxisRenderer : YAxisRenderer
{
	internal VerticalYAxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		Chart chart = (Chart)_rendererParms.DrawingItem;
		_ = _rendererParms.Graphics;
		AxisRendererInfo axisRendererInfo = new AxisRendererInfo
		{
			Axis = (chart._yAxis ?? NRT.ThrowOnNull<Axis>())
		};
		InitScale(axisRendererInfo);
		if (axisRendererInfo.Axis != null)
		{
			ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
			InitTickLabels(axisRendererInfo, chartRendererInfo.DefaultFont);
			InitAxisTitle(axisRendererInfo, chartRendererInfo.DefaultFont);
			InitAxisLineFormat(axisRendererInfo);
			InitGridlines(axisRendererInfo);
		}
		return axisRendererInfo;
	}

	internal override void Format()
	{
		AxisRendererInfo yAxisRendererInfo = ((ChartRendererInfo)_rendererParms.RendererInfo).YAxisRendererInfo;
		if (yAxisRendererInfo?.Axis != null)
		{
			XGraphics graphics = _rendererParms.Graphics;
			XSize xSize = new XSize(0.0, 0.0);
			double minimumScale = yAxisRendererInfo.MinimumScale;
			double maximumScale = yAxisRendererInfo.MaximumScale;
			double majorTick = yAxisRendererInfo.MajorTick;
			double val = double.MinValue;
			XSize labelSize = new XSize(0.0, 0.0);
			for (double num = minimumScale; num <= maximumScale; num += majorTick)
			{
				string text = num.ToString(yAxisRendererInfo.TickLabelsFormat);
				labelSize = graphics.MeasureString(text, yAxisRendererInfo.TickLabelsFont);
				xSize.Height += labelSize.Height;
				xSize.Width = Math.Max(xSize.Width, labelSize.Width);
				val = Math.Max(val, labelSize.Height);
			}
			xSize.Width += yAxisRendererInfo.MajorTickMarkWidth * 1.5;
			XSize xSize2 = new XSize(0.0, 0.0);
			if (yAxisRendererInfo.AxisTitleRendererInfo != null)
			{
				RendererParameters rendererParameters = new RendererParameters();
				rendererParameters.Graphics = graphics;
				rendererParameters.RendererInfo = yAxisRendererInfo;
				new AxisTitleRenderer(rendererParameters).Format();
				xSize2.Height = yAxisRendererInfo.AxisTitleRendererInfo.Height;
				xSize2.Width = yAxisRendererInfo.AxisTitleRendererInfo.Width;
			}
			yAxisRendererInfo.Height = Math.Max(xSize.Height, xSize2.Height);
			yAxisRendererInfo.Width = xSize.Width + xSize2.Width;
			yAxisRendererInfo.InnerRect = yAxisRendererInfo.Rect;
			yAxisRendererInfo.InnerRect.Y += yAxisRendererInfo.TickLabelsFont.Height / 2;
			yAxisRendererInfo.LabelSize = labelSize;
		}
	}

	internal override void Draw()
	{
		AxisRendererInfo yAxisRendererInfo = ((ChartRendererInfo)_rendererParms.RendererInfo).YAxisRendererInfo;
		if (yAxisRendererInfo == null)
		{
			return;
		}
		double minimumScale = yAxisRendererInfo.MinimumScale;
		double maximumScale = yAxisRendererInfo.MaximumScale;
		double majorTick = yAxisRendererInfo.MajorTick;
		double minorTick = yAxisRendererInfo.MinorTick;
		XMatrix xMatrix = default;
		xMatrix.TranslatePrepend(0.0 - yAxisRendererInfo.InnerRect.X, maximumScale);
		xMatrix.Scale(1.0, yAxisRendererInfo.InnerRect.Height / (maximumScale - minimumScale), XMatrixOrder.Append);
		xMatrix.ScalePrepend(1.0, -1.0);
		xMatrix.Translate(yAxisRendererInfo.InnerRect.X, yAxisRendererInfo.InnerRect.Y, XMatrixOrder.Append);
		double majorTickMarkStart = 0.0;
		double majorTickMarkEnd = 0.0;
		double minorTickMarkStart = 0.0;
		double minorTickMarkEnd = 0.0;
		GetTickMarkPos(yAxisRendererInfo, ref majorTickMarkStart, ref majorTickMarkEnd, ref minorTickMarkStart, ref minorTickMarkEnd);
		XGraphics graphics = _rendererParms.Graphics;
		LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, yAxisRendererInfo.LineFormat);
		LineFormatRenderer lineFormatRenderer2 = new LineFormatRenderer(graphics, yAxisRendererInfo.MinorTickMarkLineFormat);
		LineFormatRenderer lineFormatRenderer3 = new LineFormatRenderer(graphics, yAxisRendererInfo.MajorTickMarkLineFormat);
		XPoint[] array = new XPoint[2];
		if (yAxisRendererInfo.MinorTickMark != TickMarkType.None)
		{
			for (double num = minimumScale + minorTick; num < maximumScale; num += minorTick)
			{
				array[0].X = minorTickMarkStart;
				array[0].Y = num;
				array[1].X = minorTickMarkEnd;
				array[1].Y = num;
				xMatrix.TransformPoints(array);
				lineFormatRenderer2.DrawLine(array[0], array[1]);
			}
		}
		double height = yAxisRendererInfo.TickLabelsFont.GetHeight();
		int lineSpacing = yAxisRendererInfo.TickLabelsFont.FontFamily.GetLineSpacing(yAxisRendererInfo.TickLabelsFont.Style);
		double num2 = yAxisRendererInfo.TickLabelsFont.Metrics.XHeight;
		XSize xSize = new XSize(0.0, 0.0);
		xSize.Height = height * num2 / (double)lineSpacing;
		int num3 = (int)((maximumScale - minimumScale) / majorTick) + 1;
		for (int i = 0; i < num3; i++)
		{
			double y = minimumScale + majorTick * (double)i;
			string text = y.ToString(yAxisRendererInfo.TickLabelsFormat);
			xSize.Width = graphics.MeasureString(text, yAxisRendererInfo.TickLabelsFont).Width;
			if (yAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				xSize.Width += yAxisRendererInfo.MajorTickMarkWidth * 1.5;
				array[0].X = majorTickMarkStart;
				array[0].Y = y;
				array[1].X = majorTickMarkEnd;
				array[1].Y = y;
				xMatrix.TransformPoints(array);
				lineFormatRenderer3.DrawLine(array[0], array[1]);
			}
			else
			{
				xSize.Width += 2.1;
			}
			XPoint[] array2 = new XPoint[1];
			array2[0].X = yAxisRendererInfo.InnerRect.X + yAxisRendererInfo.InnerRect.Width - xSize.Width;
			array2[0].Y = y;
			xMatrix.TransformPoints(array2);
			array2[0].Y += xSize.Height / 2.0;
			graphics.DrawString(text, yAxisRendererInfo.TickLabelsFont, yAxisRendererInfo.TickLabelsBrush, array2[0]);
		}
		if (yAxisRendererInfo.LineFormat != null && yAxisRendererInfo.LineFormat.Width > 0.0)
		{
			array[0].X = yAxisRendererInfo.InnerRect.X + yAxisRendererInfo.InnerRect.Width;
			array[0].Y = minimumScale;
			array[1].X = yAxisRendererInfo.InnerRect.X + yAxisRendererInfo.InnerRect.Width;
			array[1].Y = maximumScale;
			xMatrix.TransformPoints(array);
			if (yAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				array[1].Y -= yAxisRendererInfo.LineFormat.Width / 2.0;
				array[0].Y += yAxisRendererInfo.LineFormat.Width / 2.0;
			}
			lineFormatRenderer.DrawLine(array[0], array[1]);
		}
		if (yAxisRendererInfo.AxisTitleRendererInfo != null && yAxisRendererInfo.AxisTitleRendererInfo.AxisTitleText != "")
		{
			RendererParameters parms = new RendererParameters
			{
				Graphics = graphics,
				RendererInfo = yAxisRendererInfo
			};
			double width = yAxisRendererInfo.AxisTitleRendererInfo.Width;
			yAxisRendererInfo.AxisTitleRendererInfo.Rect = yAxisRendererInfo.InnerRect;
			yAxisRendererInfo.AxisTitleRendererInfo.Width = width;
			new AxisTitleRenderer(parms).Draw();
		}
	}

	private void InitScale(AxisRendererInfo rendererInfo)
	{
		CalcYAxis(out var yMin, out var yMax);
		FineTuneYAxis(rendererInfo, yMin, yMax);
		rendererInfo.MajorTickMarkWidth = 4.3;
		rendererInfo.MinorTickMarkWidth = 2.8;
	}

	private void GetTickMarkPos(AxisRendererInfo rendererInfo, ref double majorTickMarkStart, ref double majorTickMarkEnd, ref double minorTickMarkStart, ref double minorTickMarkEnd)
	{
		double majorTickMarkWidth = rendererInfo.MajorTickMarkWidth;
		double minorTickMarkWidth = rendererInfo.MinorTickMarkWidth;
		XRect rect = rendererInfo.Rect;
		switch (rendererInfo.MajorTickMark)
		{
		case TickMarkType.Inside:
			majorTickMarkStart = rect.X + rect.Width;
			majorTickMarkEnd = rect.X + rect.Width + majorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			majorTickMarkStart = rect.X + rect.Width;
			majorTickMarkEnd = rect.X + rect.Width - majorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			majorTickMarkStart = rect.X + rect.Width - majorTickMarkWidth;
			majorTickMarkEnd = rect.X + rect.Width + majorTickMarkWidth;
			break;
		default:
			majorTickMarkStart = 0.0;
			majorTickMarkEnd = 0.0;
			break;
		}
		switch (rendererInfo.MinorTickMark)
		{
		case TickMarkType.Inside:
			minorTickMarkStart = rect.X + rect.Width;
			minorTickMarkEnd = rect.X + rect.Width + minorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			minorTickMarkStart = rect.X + rect.Width;
			minorTickMarkEnd = rect.X + rect.Width - minorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			minorTickMarkStart = rect.X + rect.Width - minorTickMarkWidth;
			minorTickMarkEnd = rect.X + rect.Width + minorTickMarkWidth;
			break;
		default:
			minorTickMarkStart = 0.0;
			minorTickMarkEnd = 0.0;
			break;
		}
	}

	protected virtual void CalcYAxis(out double yMin, out double yMax)
	{
		yMin = double.MaxValue;
		yMax = double.MinValue;
		foreach (Series item in ((Chart)_rendererParms.DrawingItem).SeriesCollection)
		{
			foreach (Point element in item.Elements)
			{
				if (!double.IsNaN(element.Value))
				{
					yMin = Math.Min(yMin, element.Value);
					yMax = Math.Max(yMax, element.Value);
				}
			}
		}
	}
}
