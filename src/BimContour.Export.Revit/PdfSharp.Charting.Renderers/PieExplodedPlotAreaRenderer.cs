using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PieExplodedPlotAreaRenderer : PiePlotAreaRenderer
{
	internal PieExplodedPlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected override void CalcSectors()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		SeriesRendererInfo seriesRendererInfo = chartRendererInfo.SeriesRendererInfos[0];
		double sumOfPoints = seriesRendererInfo.SumOfPoints;
		if (sumOfPoints == 0.0)
		{
			return;
		}
		double num = 0.0;
		if (seriesRendererInfo.DataLabelRendererInfo != null && seriesRendererInfo.DataLabelRendererInfo.Position == DataLabelPosition.OutsideEnd)
		{
			DataLabelEntryRendererInfo[] entries = seriesRendererInfo.DataLabelRendererInfo.Entries;
			foreach (DataLabelEntryRendererInfo dataLabelEntryRendererInfo in entries)
			{
				num = Math.Max(num, dataLabelEntryRendererInfo.Width);
				num = Math.Max(num, dataLabelEntryRendererInfo.Height);
			}
		}
		XRect rect = chartRendererInfo.PlotAreaRendererInfo.Rect;
		if (num != 0.0)
		{
			rect.X += num;
			rect.Y += num;
			rect.Width -= 2.0 * num;
			rect.Height -= 2.0 * num;
		}
		XPoint xPoint = new XPoint(rect.X + rect.Width / 2.0, rect.Y + rect.Height / 2.0);
		XRect rect2 = default;
		XPoint xPoint2 = default;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 2.0;
		double num6 = 270.0;
		double num7 = 0.0;
		double num8 = rect.Width / 15.0;
		double num9 = rect.Width / 2.0;
		PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		for (int i = 0; i < pointRendererInfos.Length; i++)
		{
			SectorRendererInfo sectorRendererInfo = (pointRendererInfos[i] as SectorRendererInfo) ?? throw new InvalidOperationException("SectorRendererInfo expected.");
			sectorRendererInfo.Check();
			if (!double.IsNaN(sectorRendererInfo.Point.Value) && sectorRendererInfo.Point.Value != 0.0)
			{
				num7 = 360.0 / (sumOfPoints / Math.Abs(sectorRendererInfo.Point.Value));
				num2 = num6 + num7 / 2.0;
				num3 = Math.Max(0.0, num6 + num5);
				num4 = Math.Max(num7, num7 - num5);
				xPoint2.X = xPoint.X + num8 * Math.Cos(num2 / 180.0 * Math.PI);
				xPoint2.Y = xPoint.Y + num8 * Math.Sin(num2 / 180.0 * Math.PI);
				rect2.X = xPoint2.X - num9 + num8;
				rect2.Y = xPoint2.Y - num9 + num8;
				rect2.Width = (num9 - num8) * 2.0;
				rect2.Height = rect2.Width;
				sectorRendererInfo.Rect = rect2;
				sectorRendererInfo.StartAngle = num3;
				sectorRendererInfo.SweepAngle = num4;
				num6 += num7;
			}
			else
			{
				sectorRendererInfo.StartAngle = double.NaN;
				sectorRendererInfo.SweepAngle = double.NaN;
			}
		}
	}
}
