using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ColumnClusteredPlotAreaRenderer : ColumnPlotAreaRenderer
{
	internal ColumnClusteredPlotAreaRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected override void CalcColumns()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		if (chartRendererInfo.SeriesRendererInfos.Length == 0)
		{
			return;
		}
		double num = chartRendererInfo.XAxisRendererInfo?.MinimumScale ?? 0.0;
		double num2 = chartRendererInfo.YAxisRendererInfo?.MinimumScale ?? 0.0;
		double num3 = chartRendererInfo.YAxisRendererInfo?.MaximumScale ?? 0.0;
		int num4 = 0;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			num4 += seriesRendererInfo.Series._seriesElements?.Count ?? 0;
		}
		double num5 = chartRendererInfo.XAxisRendererInfo?.MajorTick ?? 0.0;
		double num6 = num5 * 3.0 / 4.0 / (double)chartRendererInfo.SeriesRendererInfos.Length;
		int num7 = 0;
		XPoint[] array = new XPoint[2];
		seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo obj in seriesRendererInfos)
		{
			double num8 = num + num5 / 2.0;
			double num9 = num6 * (double)num7 - num6 / 2.0 * (double)chartRendererInfo.SeriesRendererInfos.Length;
			PointRendererInfo[] pointRendererInfos = obj.PointRendererInfos;
			for (int j = 0; j < pointRendererInfos.Length; j++)
			{
				ColumnRendererInfo columnRendererInfo = (pointRendererInfos[j] as ColumnRendererInfo) ?? throw new InvalidOperationException("ColumnRendererInfo expected.");
				if (columnRendererInfo.Point != null)
				{
					double x = num8 + num9;
					double x2 = num8 + num9 + num6;
					double num10 = num2;
					double num11 = columnRendererInfo.Point.Value;
					if (num10 < 0.0 && num3 >= 0.0)
					{
						num10 = 0.0;
					}
					if (num11 < 0.0 && num11 < num10)
					{
						double num12 = num11;
						num11 = num10;
						num10 = num12;
					}
					array[0].X = x;
					array[0].Y = num11;
					array[1].X = x2;
					array[1].Y = num10;
					chartRendererInfo.PlotAreaRendererInfo.Matrix.TransformPoints(array);
					columnRendererInfo.Rect = new XRect(array[0].X, array[0].Y, array[1].X - array[0].X, array[1].Y - array[0].Y);
				}
				num8++;
			}
			num7++;
		}
	}

	protected override bool IsDataInside(double yMin, double yMax, double yValue)
	{
		if (yValue <= yMax)
		{
			return yValue >= yMin;
		}
		return false;
	}
}
