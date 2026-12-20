using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PieClosedPlotAreaRenderer : PiePlotAreaRenderer
{
	internal PieClosedPlotAreaRenderer(RendererParameters parms)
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
		double num2 = 270.0;
		PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
		for (int i = 0; i < pointRendererInfos.Length; i++)
		{
			SectorRendererInfo sectorRendererInfo = (SectorRendererInfo)pointRendererInfos[i];
			if (!double.IsNaN(sectorRendererInfo.Point.Value) && sectorRendererInfo.Point.Value != 0.0)
			{
				double num3 = 360.0 / (sumOfPoints / Math.Abs(sectorRendererInfo.Point.Value));
				sectorRendererInfo.Rect = rect;
				sectorRendererInfo.StartAngle = num2;
				sectorRendererInfo.SweepAngle = num3;
				num2 += num3;
			}
			else
			{
				sectorRendererInfo.StartAngle = double.NaN;
				sectorRendererInfo.SweepAngle = double.NaN;
			}
		}
	}
}
