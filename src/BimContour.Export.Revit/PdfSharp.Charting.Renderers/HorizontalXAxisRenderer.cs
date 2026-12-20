using System;
using System.Linq;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class HorizontalXAxisRenderer : XAxisRenderer
{
	internal HorizontalXAxisRenderer(RendererParameters parms)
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
			InitTickLabels(axisRendererInfo, chartRendererInfo.DefaultFont);
			InitXValues(axisRendererInfo);
			InitAxisTitle(axisRendererInfo, chartRendererInfo.DefaultFont);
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
		XSize xSize = new XSize(0.0, 0.0);
		if (axisTitleRendererInfo != null && axisTitleRendererInfo.AxisTitleText != null && axisTitleRendererInfo.AxisTitleText.Length > 0)
		{
			xSize = (axisTitleRendererInfo.AxisTitleSize = _rendererParms.Graphics.MeasureString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont));
		}
		XSize xSize2 = new XSize(0.0, 0.0);
		XValues? xValues = xAxisRendererInfo.XValues;
		if (xValues != null && xValues.Count > 0)
		{
			foreach (XValue item in xAxisRendererInfo.XValues[0])
			{
				if (item != null)
				{
					string valueField = item.ValueField;
					XSize xSize3 = _rendererParms.Graphics.MeasureString(valueField, xAxisRendererInfo.TickLabelsFont);
					xSize2.Height = Math.Max(xSize3.Height, xSize2.Height);
					xSize2.Width += xSize3.Width;
				}
			}
		}
		xAxisRendererInfo.TickLabelsHeight = xSize2.Height;
		xAxisRendererInfo.Height = xSize.Height + xSize2.Height + xAxisRendererInfo.MajorTickMarkWidth;
		xAxisRendererInfo.Width = Math.Max(xSize.Width, xSize2.Width);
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
		double num2 = xAxisRendererInfo.Width;
		if (num != 0)
		{
			num2 = xAxisRendererInfo.Width / (double)num;
		}
		XPoint xPoint = new XPoint(xAxisRendererInfo.X + num2 / 2.0, xAxisRendererInfo.Y + xAxisRendererInfo.TickLabelsHeight);
		if (xAxisRendererInfo.MajorTickMark != TickMarkType.None)
		{
			xPoint.Y += xAxisRendererInfo.MajorTickMarkWidth;
		}
		foreach (XSeries item in (xAxisRendererInfo.XValues ?? throw new InvalidOperationException()).Cast<XSeries>())
		{
			for (int i = 0; i < num && i < item.Count; i++)
			{
				XValue xValue = item[i];
				if (xValue != null)
				{
					string valueField = xValue.ValueField;
					XSize xSize = graphics.MeasureString(valueField, xAxisRendererInfo.TickLabelsFont);
					graphics.DrawString(valueField, xAxisRendererInfo.TickLabelsFont, xAxisRendererInfo.TickLabelsBrush, xPoint.X - xSize.Width / 2.0, xPoint.Y);
				}
				xPoint.X += num2;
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
			int num3 = (int)(maximumScale / minorTick);
			double num4 = xAxisRendererInfo.Width / (double)num3;
			xPoint.X = xAxisRendererInfo.X;
			for (int j = 0; j <= num3; j++)
			{
				array[0].X = xPoint.X + num4 * (double)j;
				array[0].Y = minorTickMarkStart;
				array[1].X = array[0].X;
				array[1].Y = minorTickMarkEnd;
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (xAxisRendererInfo.MajorTickMark != TickMarkType.None)
		{
			int num5 = (int)(maximumScale / majorTick);
			double num6 = xAxisRendererInfo.Width;
			if (num5 != 0)
			{
				num6 = xAxisRendererInfo.Width / (double)num5;
			}
			xPoint.X = xAxisRendererInfo.X;
			for (int k = 0; k <= num5; k++)
			{
				array[0].X = xPoint.X + num6 * (double)k;
				array[0].Y = majorTickMarkStart;
				array[1].X = array[0].X;
				array[1].Y = majorTickMarkEnd;
				lineFormatRenderer.DrawLine(array[0], array[1]);
			}
		}
		if (xAxisRendererInfo.LineFormat != null)
		{
			array[0].X = xAxisRendererInfo.X;
			array[0].Y = xAxisRendererInfo.Y;
			array[1].X = xAxisRendererInfo.X + xAxisRendererInfo.Width;
			array[1].Y = xAxisRendererInfo.Y;
			if (xAxisRendererInfo.MajorTickMark != TickMarkType.None)
			{
				array[0].X -= xAxisRendererInfo.LineFormat.Width / 2.0;
				array[1].X += xAxisRendererInfo.LineFormat.Width / 2.0;
			}
			lineFormatRenderer.DrawLine(array[0], array[1]);
		}
		AxisTitleRendererInfo axisTitleRendererInfo = xAxisRendererInfo.AxisTitleRendererInfo;
		if (axisTitleRendererInfo != null && axisTitleRendererInfo.AxisTitleText != null && axisTitleRendererInfo.AxisTitleText.Length > 0)
		{
			XRect layoutRectangle = new XRect(xAxisRendererInfo.Rect.Right / 2.0 - axisTitleRendererInfo.AxisTitleSize.Width / 2.0, xAxisRendererInfo.Rect.Bottom, axisTitleRendererInfo.AxisTitleSize.Width, 0.0);
			graphics.DrawString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont, axisTitleRendererInfo.AxisTitleBrush, layoutRectangle);
		}
	}

	private void CalculateXAxisValues(AxisRendererInfo rendererInfo)
	{
		SeriesCollection? obj = ((Chart)(rendererInfo.Axis?.Parent))?._seriesCollection ?? NRT.ThrowOnNull<SeriesCollection>();
		int num = 0;
		foreach (Series item in obj)
		{
			num = Math.Max(num, item.Count);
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
		rendererInfo.XValues = ((Chart)(rendererInfo.Axis?.Parent))?._xValues;
		if (rendererInfo.XValues == null)
		{
			rendererInfo.XValues = new XValues();
			XSeries xSeries = rendererInfo.XValues.AddXSeries();
			for (double num = rendererInfo.MinimumScale + 1.0; num <= rendererInfo.MaximumScale; num++)
			{
				xSeries.Add(num.ToString(rendererInfo.TickLabelsFormat));
			}
		}
	}

	private void GetTickMarkPos(AxisRendererInfo rendererInfo, ref double majorTickMarkStart, ref double majorTickMarkEnd, ref double minorTickMarkStart, ref double minorTickMarkEnd)
	{
		double majorTickMarkWidth = rendererInfo.MajorTickMarkWidth;
		double minorTickMarkWidth = rendererInfo.MinorTickMarkWidth;
		XRect rect = rendererInfo.Rect;
		switch (rendererInfo.MajorTickMark)
		{
		case TickMarkType.Inside:
			majorTickMarkStart = rect.Y;
			majorTickMarkEnd = rect.Y - majorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			majorTickMarkStart = rect.Y;
			majorTickMarkEnd = rect.Y + majorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			majorTickMarkStart = rect.Y + majorTickMarkWidth;
			majorTickMarkEnd = rect.Y - majorTickMarkWidth;
			break;
		case TickMarkType.None:
			majorTickMarkStart = 0.0;
			majorTickMarkEnd = 0.0;
			break;
		}
		switch (rendererInfo.MinorTickMark)
		{
		case TickMarkType.Inside:
			minorTickMarkStart = rect.Y;
			minorTickMarkEnd = rect.Y - minorTickMarkWidth;
			break;
		case TickMarkType.Outside:
			minorTickMarkStart = rect.Y;
			minorTickMarkEnd = rect.Y + minorTickMarkWidth;
			break;
		case TickMarkType.Cross:
			minorTickMarkStart = rect.Y + minorTickMarkWidth;
			minorTickMarkEnd = rect.Y - minorTickMarkWidth;
			break;
		case TickMarkType.None:
			minorTickMarkStart = 0.0;
			minorTickMarkEnd = 0.0;
			break;
		}
	}
}
