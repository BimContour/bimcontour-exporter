using System;

namespace PdfSharp.Charting.Renderers;

internal abstract class YAxisRenderer : AxisRenderer
{
	internal YAxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected void FineTuneYAxis(AxisRendererInfo rendererInfo, double yMin, double yMax)
	{
		if (yMin.Equals(double.MaxValue) && yMax.Equals(double.MinValue))
		{
			yMin = 0.0;
			yMax = 0.8999999761581421;
		}
		if (yMin == yMax)
		{
			if (yMin == 0.0)
			{
				yMax = 0.8999999761581421;
			}
			else if (yMin < 0.0)
			{
				yMax = 0.0;
			}
			else if (yMin > 0.0)
			{
				yMax = yMin + 1.0;
			}
		}
		if (yMin != 0.0)
		{
			if (yMin < 0.0 && yMax < 0.0)
			{
				if (yMin / yMax >= 1.2)
				{
					yMax = 0.0;
				}
			}
			else if (yMax / yMin >= 1.2)
			{
				yMin = 0.0;
			}
		}
		double num = yMax - yMin;
		int num2 = (int)(Math.Log(num, 10.0) + 1.0);
		double num3 = num / Math.Pow(10.0, num2) * 10.0;
		double num4 = 1.0;
		if (num3 < 2.0)
		{
			num4 = 0.20000000298023224;
		}
		else if (num3 < 5.0)
		{
			num4 = 0.5;
		}
		double num5 = num4 * Math.Pow(10.0, (double)num2 - 1.0);
		if (rendererInfo.Axis == null || double.IsNaN(rendererInfo.Axis.MajorTick))
		{
			rendererInfo.MajorTick = num5;
		}
		else
		{
			rendererInfo.MajorTick = rendererInfo.Axis.MajorTick;
		}
		double num6 = num5 * 0.5;
		if (rendererInfo.Axis == null || double.IsNaN(rendererInfo.Axis.MinimumScale))
		{
			double num7 = ((yMin != 0.0) ? (yMin / Math.Abs(yMin)) : 0.0);
			rendererInfo.MinimumScale = (double)(int)(Math.Abs((yMin - num6) / num5) - 1.0 * num7) * num5 * num7;
		}
		else
		{
			rendererInfo.MinimumScale = rendererInfo.Axis.MinimumScale;
		}
		if (rendererInfo.Axis == null || double.IsNaN(rendererInfo.Axis.MaximumScale))
		{
			double num8 = ((yMax != 0.0) ? (yMax / Math.Abs(yMax)) : 0.0);
			rendererInfo.MaximumScale = (double)(int)(Math.Abs((yMax + num6) / num5) + 1.0 * num8) * num5 * num8;
		}
		else
		{
			rendererInfo.MaximumScale = rendererInfo.Axis.MaximumScale;
		}
		if (rendererInfo.Axis == null || double.IsNaN(rendererInfo.Axis.MinorTick))
		{
			rendererInfo.MinorTick = rendererInfo.MajorTick / 5.0;
		}
		else
		{
			rendererInfo.MinorTick = rendererInfo.Axis.MinorTick;
		}
	}

	protected override string GetDefaultTickLabelsFormat()
	{
		return "0.0";
	}
}
