using System;
using PdfSharp.Diagnostics;

namespace PdfSharp.Charting.Renderers;

internal class HorizontalStackedYAxisRenderer : HorizontalYAxisRenderer
{
	internal HorizontalStackedYAxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected override void CalcYAxis(out double yMin, out double yMax)
	{
		yMin = double.MaxValue;
		yMax = double.MinValue;
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		int num = 0;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			num = Math.Max(num, seriesRendererInfo.Series._seriesElements?.Count ?? NRT.ThrowOnNull<int>());
		}
		for (int j = 0; j < num; j++)
		{
			double num2 = 0.0;
			double num3 = 0.0;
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
					if (columnRendererInfo.Point.Value < 0.0)
					{
						num3 += columnRendererInfo.Point.Value;
					}
					else
					{
						num2 += columnRendererInfo.Point.Value;
					}
				}
			}
			yMin = Math.Min(num3, yMin);
			yMax = Math.Max(num2, yMax);
		}
	}
}
