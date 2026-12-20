using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PieDataLabelRenderer : DataLabelRenderer
{
	internal PieDataLabelRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
		if (seriesRendererInfo.DataLabelRendererInfo == null)
		{
			return;
		}
		double sumOfPoints = seriesRendererInfo.SumOfPoints;
		XGraphics graphics = _rendererParms.Graphics;
		seriesRendererInfo.DataLabelRendererInfo.Entries = new DataLabelEntryRendererInfo[seriesRendererInfo.PointRendererInfos.Length];
		int num = 0;
		PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		foreach (PointRendererInfo pointRendererInfo in pointRendererInfos)
		{
			pointRendererInfo.Check();
			DataLabelEntryRendererInfo dataLabelEntryRendererInfo = new DataLabelEntryRendererInfo();
			if (seriesRendererInfo.DataLabelRendererInfo.Type != DataLabelType.None)
			{
				if (seriesRendererInfo.DataLabelRendererInfo.Type == DataLabelType.Percent)
				{
					dataLabelEntryRendererInfo.Text = (100.0 / (sumOfPoints / Math.Abs(pointRendererInfo.Point.Value))).ToString(seriesRendererInfo.DataLabelRendererInfo.Format) + "%";
				}
				else if (seriesRendererInfo.DataLabelRendererInfo.Type == DataLabelType.Value)
				{
					dataLabelEntryRendererInfo.Text = pointRendererInfo.Point.Value.ToString(seriesRendererInfo.DataLabelRendererInfo.Format);
				}
				if (dataLabelEntryRendererInfo.Text.Length > 0)
				{
					dataLabelEntryRendererInfo.Size = graphics.MeasureString(dataLabelEntryRendererInfo.Text, seriesRendererInfo.DataLabelRendererInfo.Font);
				}
			}
			seriesRendererInfo.DataLabelRendererInfo.Entries[num++] = dataLabelEntryRendererInfo;
		}
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
		if (seriesRendererInfo == null || seriesRendererInfo.DataLabelRendererInfo == null)
		{
			return;
		}
		XGraphics graphics = _rendererParms.Graphics;
		XFont font = seriesRendererInfo.DataLabelRendererInfo.Font;
		XBrush fontColor = seriesRendererInfo.DataLabelRendererInfo.FontColor;
		XStringFormat center = XStringFormats.Center;
		center.LineAlignment = XLineAlignment.Center;
		DataLabelEntryRendererInfo[] entries = seriesRendererInfo.DataLabelRendererInfo.Entries;
		foreach (DataLabelEntryRendererInfo dataLabelEntryRendererInfo in entries)
		{
			if (dataLabelEntryRendererInfo.Text != null)
			{
				graphics.DrawString(dataLabelEntryRendererInfo.Text, font, fontColor, dataLabelEntryRendererInfo.Rect, center);
			}
		}
	}

	internal override void CalcPositions()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		_ = _rendererParms.Graphics;
		if (chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
		if (seriesRendererInfo == null || seriesRendererInfo.DataLabelRendererInfo == null)
		{
			return;
		}
		int num = 0;
		PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		for (int i = 0; i < pointRendererInfos.Length; i++)
		{
			SectorRendererInfo sectorRendererInfo = (SectorRendererInfo)pointRendererInfos[i];
			double num2 = (sectorRendererInfo.StartAngle + sectorRendererInfo.SweepAngle / 2.0) / 180.0 * Math.PI;
			XPoint xPoint = new XPoint(sectorRendererInfo.Rect.X + sectorRendererInfo.Rect.Width / 2.0, sectorRendererInfo.Rect.Y + sectorRendererInfo.Rect.Height / 2.0);
			double num3 = sectorRendererInfo.Rect.Width / 2.0;
			double num4 = num3 / 2.0;
			DataLabelEntryRendererInfo dataLabelEntryRendererInfo = seriesRendererInfo.DataLabelRendererInfo.Entries[num++];
			switch (seriesRendererInfo.DataLabelRendererInfo.Position)
			{
			case DataLabelPosition.OutsideEnd:
				dataLabelEntryRendererInfo.X = xPoint.X + num3 * Math.Cos(num2);
				dataLabelEntryRendererInfo.Y = xPoint.Y + num3 * Math.Sin(num2);
				if (dataLabelEntryRendererInfo.X < xPoint.X)
				{
					dataLabelEntryRendererInfo.X -= dataLabelEntryRendererInfo.Width;
				}
				if (dataLabelEntryRendererInfo.Y < xPoint.Y)
				{
					dataLabelEntryRendererInfo.Y -= dataLabelEntryRendererInfo.Height;
				}
				break;
			case DataLabelPosition.InsideEnd:
				dataLabelEntryRendererInfo.X = xPoint.X + num3 * Math.Cos(num2);
				dataLabelEntryRendererInfo.Y = xPoint.Y + num3 * Math.Sin(num2);
				if (dataLabelEntryRendererInfo.X > xPoint.X)
				{
					dataLabelEntryRendererInfo.X -= dataLabelEntryRendererInfo.Width;
				}
				if (dataLabelEntryRendererInfo.Y > xPoint.Y)
				{
					dataLabelEntryRendererInfo.Y -= dataLabelEntryRendererInfo.Height;
				}
				break;
			case DataLabelPosition.Center:
				dataLabelEntryRendererInfo.X = xPoint.X + num4 * Math.Cos(num2);
				dataLabelEntryRendererInfo.Y = xPoint.Y + num4 * Math.Sin(num2);
				dataLabelEntryRendererInfo.X -= dataLabelEntryRendererInfo.Width / 2.0;
				dataLabelEntryRendererInfo.Y -= dataLabelEntryRendererInfo.Height / 2.0;
				break;
			case DataLabelPosition.InsideBase:
				dataLabelEntryRendererInfo.X = xPoint.X;
				dataLabelEntryRendererInfo.Y = xPoint.Y;
				if (dataLabelEntryRendererInfo.X < xPoint.X)
				{
					dataLabelEntryRendererInfo.X -= dataLabelEntryRendererInfo.Width;
				}
				if (dataLabelEntryRendererInfo.Y < xPoint.Y)
				{
					dataLabelEntryRendererInfo.Y -= dataLabelEntryRendererInfo.Height;
				}
				break;
			}
		}
	}
}
