using System;
using System.Windows.Media;

namespace MaterialDesignColors.ColorManipulation;

internal static class HslExtensions
{
	public static Color ToColor(this Hsl hsl)
	{
		double num = hsl.H * (1.0 / 360.0);
		double num2 = hsl.S * 0.01;
		double num3 = hsl.L * 0.01;
		double a;
		double a2;
		double a3;
		if (num2 == 0.0)
		{
			a = num3 * 255.0;
			a2 = num3 * 255.0;
			a3 = num3 * 255.0;
		}
		else
		{
			double num4 = ((!(num3 < 0.5)) ? (num3 + num2 - num2 * num3) : (num3 * (1.0 + num2)));
			double v = 2.0 * num3 - num4;
			a = 255.0 * hsv_rbg(v, num4, num + 1.0 / 3.0);
			a2 = 255.0 * hsv_rbg(v, num4, num);
			a3 = 255.0 * hsv_rbg(v, num4, num - 1.0 / 3.0);
		}
		return Color.FromRgb((byte)Math.Round(a), (byte)Math.Round(a2), (byte)Math.Round(a3));
		static double hsv_rbg(double num5, double num6, double vH)
		{
			if (vH < 0.0)
			{
				vH++;
			}
			if (vH > 1.0)
			{
				vH--;
			}
			if (6.0 * vH < 1.0)
			{
				return num5 + (num6 - num5) * 6.0 * vH;
			}
			if (2.0 * vH < 1.0)
			{
				return num6;
			}
			if (3.0 * vH < 2.0)
			{
				return num5 + (num6 - num5) * (2.0 / 3.0 - vH) * 6.0;
			}
			return num5;
		}
	}
}
