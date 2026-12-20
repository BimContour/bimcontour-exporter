using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ColumnStackedPlotAreaRenderer : ColumnPlotAreaRenderer
{
	internal ColumnStackedPlotAreaRenderer(RendererParameters parms)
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
		double num2 = chartRendererInfo.XAxisRendererInfo?.MajorTick ?? 0.0;
		int num3 = 0;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			num3 = Math.Max(num3, seriesRendererInfo.Series._seriesElements?.Count ?? NRT.ThrowOnNull<int>());
		}
		double num4 = num + num2 / 2.0;
		double num5 = num2 * 0.75 / 2.0;
		XPoint[] array = new XPoint[2];
		for (int j = 0; j < num3; j++)
		{
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double x = num4 - num5;
			double x2 = num4 + num5;
			seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
			foreach (SeriesRendererInfo seriesRendererInfo2 in seriesRendererInfos)
			{
				if (seriesRendererInfo2.PointRendererInfos.Length <= j)
				{
					break;
				}
				ColumnRendererInfo columnRendererInfo = (ColumnRendererInfo)seriesRendererInfo2.PointRendererInfos[j];
				if (columnRendererInfo.Point != null && !double.IsNaN(columnRendererInfo.Point.Value))
				{
					double value = columnRendererInfo.Point.Value;
					if (value < 0.0)
					{
						num8 = num6 + value;
						num9 = num6;
						num6 += value;
					}
					else
					{
						num8 = num7;
						num9 = num7 + value;
						num7 += value;
					}
					array[0].X = x;
					array[0].Y = num9;
					array[1].X = x2;
					array[1].Y = num8;
					chartRendererInfo.PlotAreaRendererInfo.Matrix.TransformPoints(array);
					columnRendererInfo.Rect = new XRect(array[0].X, array[0].Y, array[1].X - array[0].X, array[1].Y - array[0].Y);
				}
			}
			num4++;
		}
	}

	protected override bool IsDataInside(double yMin, double yMax, double yValue)
	{
		return true;
	}
}
