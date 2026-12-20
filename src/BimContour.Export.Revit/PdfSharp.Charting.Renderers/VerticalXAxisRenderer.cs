using System;
using System.Globalization;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class VerticalXAxisRenderer : XAxisRenderer
{
	internal VerticalXAxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		Chart chart = (Chart)_rendererParms.DrawingItem;
		AxisRendererInfo axisRendererInfo = new AxisRendererInfo
		{
			Axis = chart._xAxis
		};
		if (axisRendererInfo.Axis != null)
		{
			ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
			CalculateXAxisValues(axisRendererInfo);
			InitXValues(axisRendererInfo);
			InitAxisTitle(axisRendererInfo, chartRendererInfo.DefaultFont);
			InitTickLabels(axisRendererInfo, chartRendererInfo.DefaultFont);
			InitAxisLineFormat(axisRendererInfo);
			InitGridlines(axisRendererInfo);
		}
		return axisRendererInfo;
	}

	internal override void Format()
	{
		AxisRendererInfo xAxisRendererInfo = ((ChartRendererInfo)_rendererParms.RendererInfo).XAxisRendererInfo;
		if (xAxisRendererInfo?.Axis == null)
		{
			return;
		}
		AxisTitleRendererInfo axisTitleRendererInfo = xAxisRendererInfo.AxisTitleRendererInfo;
		XSize axisTitleSize = new XSize(0.0, 0.0);
		if (axisTitleRendererInfo != null && axisTitleRendererInfo.AxisTitleText != null && axisTitleRendererInfo.AxisTitleText.Length > 0)
		{
			axisTitleSize = _rendererParms.Graphics.MeasureString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont);
		}
		XSize xSize = new XSize(0.0, 0.0);
		if (xAxisRendererInfo.XValues != null)
		{
			foreach (XSeries xValue2 in xAxisRendererInfo.XValues)
			{
				foreach (XValue item in xValue2)
				{
					XSize xSize2 = _rendererParms.Graphics.MeasureString(item.ValueField, xAxisRendererInfo.TickLabelsFont);
					xSize.Height += xSize2.Height;
					xSize.Width = Math.Max(xSize2.Width, xSize.Width);
				}
			}
		}
		if (axisTitleRendererInfo != null)
		{
			axisTitleRendererInfo.AxisTitleSize = axisTitleSize;
		}
		xAxisRendererInfo.TickLabelsHeight = xSize.Height;
		xAxisRendererInfo.Height = xSize.Height;
		xAxisRendererInfo.Width = axisTitleSize.Width + xSize.Width + xAxisRendererInfo.MajorTickMarkWidth;
	}

	internal override void Draw()
	{
		XGraphics graphics = _rendererParms.Graphics;
		AxisRendererInfo xAxisRendererInfo = ((ChartRendererInfo)_rendererParms.RendererInfo).XAxisRendererInfo;
		if (xAxisRendererInfo == null)
		{
			return;
		}
		_ = xAxisRendererInfo.MinimumScale;
		double maximumScale = xAxisRendererInfo.MaximumScale;
		double majorTick = xAxisRendererInfo.MajorTick;
		double minorTick = xAxisRendererInfo.MinorTick;
		_ = xAxisRendererInfo.MajorTick;
		int num = (int)maximumScale;
		double num2 = xAxisRendererInfo.Height / (double)num;
		XPoint xPoint = new XPoint(xAxisRendererInfo.X + xAxisRendererInfo.Width - xAxisRendererInfo.MajorTickMarkWidth, xAxisRendererInfo.Y + num2 / 2.0);
		if (xAxisRendererInfo.XValues != null)
		{
			foreach (XSeries xValue in xAxisRendererInfo.XValues)
			{
				for (int num3 = num - 1; num3 >= 0; num3--)
				{
					string valueField = (xValue[num3] ?? NRT.ThrowOnNull<XValue>()).ValueField;
					XSize xSize = graphics.MeasureString(valueField, xAxisRendererInfo.TickLabelsFont);
					graphics.DrawString(valueField, xAxisRendererInfo.TickLabelsFont, xAxisRendererInfo.TickLabelsBrush, xPoint.X - xSize.Width, xPoint.Y + xSize.Height / 2.0);
					xPoint.Y += num2;
				}
			}
		}
		double majorTickMarkStart = 0.0;
		double majorTickMarkEnd = 0.0;
		double minorTickMarkStart = 0.0;
		double minorTickMarkEnd = 0.0;
		GetTickMarkPos(xAxisRendererInfo, ref majorTickMarkStart, ref majorTickMarkEnd, ref minorTickMarkStart, ref minorTickMarkEnd);
		LineFormatRenderer lineFormatRenderer = new LineFormatRenderer(graphics, xAxisRendererInfo.LineFormat);
		XPoint[] array = new XPoint[2];
		if (xAxisRendererInfo.MinorTickMark != TickMarkType.None)
		{
			int num4 = (int)(maximumScale / minorTick);
			double num5 = xAxisRendererInfo.Height / (double)num4;
			xPoint.Y = xAxisRendererInfo.Y;
			for (int i = 0; i <= num4; i++)
			{
				array[0].X = minorTickMarkStart;
				array[0].Y = xPoint.Y + num5 * (double)i;
				array[1].X = minorTickMarkEnd;
				array[1].Y = array[0].Y;
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (xAxisRendererInfo.MajorTickMark != TickMarkType.None)
		{
			int num6 = (int)(maximumScale / majorTick);
			double num7 = xAxisRendererInfo.Height / (double)num6;
			xPoint.Y = xAxisRendererInfo.Y;
			for (int j = 0; j <= num6; j++)
			{
				array[0].X = majorTickMarkStart;
				array[0].Y = xPoint.Y + num7 * (double)j;
				array[1].X = majorTickMarkEnd;
				array[1].Y = array[0].Y;
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (xAxisRendererInfo.LineFormat != null)
		{
			array[0].X = xAxisRendererInfo.X + xAxisRendererInfo.Width;
			array[0].Y = xAxisRendererInfo.Y;
			array[1].X = xAxisRendererInfo.X + xAxisRendererInfo.Width;
			array[1].Y = xAxisRendererInfo.Y + xAxisRendererInfo.Height;
			if (xAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				array[0].Y -= xAxisRendererInfo.LineFormat.Width / 2.0;
				array[1].Y += xAxisRendererInfo.LineFormat.Width / 2.0;
			}
			lineFormatRenderer.DrawLine(array[0], array[1]);
		}
		AxisTitleRendererInfo axisTitleRendererInfo = xAxisRendererInfo.AxisTitleRendererInfo;
		if (axisTitleRendererInfo != null && axisTitleRendererInfo.AxisTitleText != null && axisTitleRendererInfo.AxisTitleText.Length > 0)
		{
			graphics.DrawString(layoutRectangle: new XRect(xAxisRendererInfo.X, xAxisRendererInfo.Y + xAxisRendererInfo.Height / 2.0, axisTitleRendererInfo.AxisTitleSize.Width, 0.0), s: axisTitleRendererInfo.AxisTitleText, font: axisTitleRendererInfo.AxisTitleFont, brush: axisTitleRendererInfo.AxisTitleBrush);
		}
	}

	private void CalculateXAxisValues(AxisRendererInfo rendererInfo)
	{
		SeriesCollection seriesCollection = ((Chart)(rendererInfo.Axis?.Parent))?._seriesCollection;
		int num = 0;
		if (seriesCollection != null)
		{
			foreach (Series item in seriesCollection)
			{
				num = Math.Max(num, item.Count);
			}
		}
		rendererInfo.MinimumScale = 0.0;
		rendererInfo.MaximumScale = num;
		rendererInfo.MajorTick = 1.0;
		rendererInfo.MinorTick = 0.5;
		rendererInfo.MajorTickMarkWidth = 4.3;
		rendererInfo.MinorTickMarkWidth = 2.8;
	}

	private void InitXValues(AxisRendererInfo rendererInfo)
	{
		rendererInfo.XValues = ((Chart)(rendererInfo.Axis?.Parent))?._xValues ?? NRT.ThrowOnNull<XValues>();
		if (rendererInfo.XValues == null)
		{
			rendererInfo.XValues = new XValues();
			XSeries xSeries = rendererInfo.XValues.AddXSeries();
			for (double num = rendererInfo.MinimumScale + 1.0; num <= rendererInfo.MaximumScale; num++)
			{
				xSeries.Add(num.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	private void GetTickMarkPos(AxisRendererInfo rendererInfo, ref double majorTickMarkStart, ref double majorTickMarkEnd, ref double minorTickMarkStart, ref double minorTickMarkEnd)
	{
		double majorTickMarkWidth = rendererInfo.MajorTickMarkWidth;
		double minorTickMarkWidth = rendererInfo.MinorTickMarkWidth;
		double num = rendererInfo.Rect.X + rendererInfo.Rect.Width;
		switch (rendererInfo.MajorTickMark)
		{
		case TickMarkType.Inside:
			majorTickMarkStart = num;
			majorTickMarkEnd = num + majorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			majorTickMarkStart = num - majorTickMarkWidth;
			majorTickMarkEnd = num;
			break;
		case TickMarkType.Cross:
			majorTickMarkStart = num - majorTickMarkWidth;
			majorTickMarkEnd = num + majorTickMarkWidth;
			break;
		case TickMarkType.None:
			majorTickMarkStart = 0.0;
			majorTickMarkEnd = 0.0;
			break;
		}
		switch (rendererInfo.MinorTickMark)
		{
		case TickMarkType.Inside:
			minorTickMarkStart = num;
			minorTickMarkEnd = num + minorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			minorTickMarkStart = num - minorTickMarkWidth;
			minorTickMarkEnd = num;
			break;
		case TickMarkType.Cross:
			minorTickMarkStart = num - minorTickMarkWidth;
			minorTickMarkEnd = num + minorTickMarkWidth;
			break;
		case TickMarkType.None:
			minorTickMarkStart = 0.0;
			minorTickMarkEnd = 0.0;
			break;
		}
	}
}
