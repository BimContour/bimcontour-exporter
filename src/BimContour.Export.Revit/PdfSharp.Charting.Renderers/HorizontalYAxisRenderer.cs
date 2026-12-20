using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class HorizontalYAxisRenderer : YAxisRenderer
{
	internal HorizontalYAxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		Chart chart = (Chart)_rendererParms.DrawingItem;
		_ = _rendererParms.Graphics;
		AxisRendererInfo axisRendererInfo = new AxisRendererInfo
		{
			Axis = chart._yAxis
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
				xSize.Width += labelSize.Width;
				xSize.Height = Math.Max(labelSize.Height, xSize.Height);
				val = Math.Max(val, labelSize.Width);
			}
			xSize.Height += yAxisRendererInfo.MajorTickMarkWidth * 1.5;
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
			yAxisRendererInfo.Height = xSize.Height + xSize2.Height;
			yAxisRendererInfo.Width = Math.Max(xSize.Width, xSize2.Width);
			yAxisRendererInfo.InnerRect = yAxisRendererInfo.Rect;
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
		xMatrix.TranslatePrepend(0.0 - minimumScale, 0.0 - yAxisRendererInfo.Y);
		xMatrix.Scale(yAxisRendererInfo.InnerRect.Width / (maximumScale - minimumScale), 1.0, XMatrixOrder.Append);
		xMatrix.Translate(yAxisRendererInfo.X, yAxisRendererInfo.Y, XMatrixOrder.Append);
		double majorTickMarkStart = 0.0;
		double majorTickMarkEnd = 0.0;
		double minorTickMarkStart = 0.0;
		double minorTickMarkEnd = 0.0;
		GetTickMarkPos(yAxisRendererInfo, ref majorTickMarkStart, ref majorTickMarkEnd, ref minorTickMarkStart, ref minorTickMarkEnd);
		XGraphics graphics = _rendererParms.Graphics;
		LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, yAxisRendererInfo.LineFormat);
		XPoint[] array = new XPoint[2];
		if (yAxisRendererInfo.MinorTickMark != TickMarkType.None)
		{
			for (double num = minimumScale + minorTick; num < maximumScale; num += minorTick)
			{
				array[0].X = num;
				array[0].Y = minorTickMarkStart;
				array[1].X = num;
				array[1].Y = minorTickMarkEnd;
				xMatrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		XStringFormat xStringFormat = new XStringFormat();
		xStringFormat.LineAlignment = XLineAlignment.Near;
		int num2 = (int)((maximumScale - minimumScale) / majorTick) + 1;
		for (int i = 0; i < num2; i++)
		{
			double x = minimumScale + majorTick * (double)i;
			string text = x.ToString(yAxisRendererInfo.TickLabelsFormat);
			XSize xSize = graphics.MeasureString(text, yAxisRendererInfo.TickLabelsFont);
			if (yAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				xSize.Height += 1.5 * yAxisRendererInfo.MajorTickMarkWidth;
				array[0].X = x;
				array[0].Y = majorTickMarkStart;
				array[1].X = x;
				array[1].Y = majorTickMarkEnd;
				xMatrix.TransformPoints(array);
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
			XPoint[] array2 = new XPoint[1];
			array2[0].X = x;
			array2[0].Y = yAxisRendererInfo.Y + 1.5 * yAxisRendererInfo.MajorTickMarkWidth;
			xMatrix.TransformPoints(array2);
			array2[0].X -= xSize.Width / 2.0;
			graphics.DrawString(text, yAxisRendererInfo.TickLabelsFont, yAxisRendererInfo.TickLabelsBrush, array2[0], xStringFormat);
		}
		if (yAxisRendererInfo.LineFormat != null)
		{
			array[0].X = minimumScale;
			array[0].Y = yAxisRendererInfo.Y;
			array[1].X = maximumScale;
			array[1].Y = yAxisRendererInfo.Y;
			xMatrix.TransformPoints(array);
			if (yAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				array[0].X -= yAxisRendererInfo.LineFormat.Width / 2.0;
				array[1].X += yAxisRendererInfo.LineFormat.Width / 2.0;
			}
			lineFormatRenderer.DrawLine(array[0], array[1]);
		}
		if (yAxisRendererInfo.AxisTitleRendererInfo != null)
		{
			RendererParameters parms = new RendererParameters
			{
				Graphics = graphics,
				RendererInfo = yAxisRendererInfo
			};
			XRect rect = yAxisRendererInfo.Rect;
			rect.Height = yAxisRendererInfo.AxisTitleRendererInfo.Height;
			rect.Y += yAxisRendererInfo.Rect.Height - rect.Height;
			yAxisRendererInfo.AxisTitleRendererInfo.Rect = rect;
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
		double y = rendererInfo.Rect.Y;
		switch (rendererInfo.MajorTickMark)
		{
		case TickMarkType.Inside:
			majorTickMarkStart = y - majorTickMarkWidth;
			majorTickMarkEnd = y;
			break;
		case TickMarkType.Outside:
			majorTickMarkStart = y;
			majorTickMarkEnd = y + majorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			majorTickMarkStart = y - majorTickMarkWidth;
			majorTickMarkEnd = y + majorTickMarkWidth;
			break;
		default:
			majorTickMarkStart = 0.0;
			majorTickMarkEnd = 0.0;
			break;
		}
		switch (rendererInfo.MinorTickMark)
		{
		case TickMarkType.Inside:
			minorTickMarkStart = y - minorTickMarkWidth;
			minorTickMarkEnd = y;
			break;
		case TickMarkType.Outside:
			minorTickMarkStart = y;
			minorTickMarkEnd = y + minorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			minorTickMarkStart = y - minorTickMarkWidth;
			minorTickMarkEnd = y + minorTickMarkWidth;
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
