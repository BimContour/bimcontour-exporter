using System;
using System.Windows.Media;

namespace MaterialDesignColors.ColorManipulation;

internal static class LabExtensions
{
	public static Lab ToLab(this Color c)
	{
		return c.ToXyz().ToLab();
	}

	public static Lab ToLab(this Xyz xyz)
	{
		double num = xyz_lab(xyz.X / 0.95047);
		double num2 = xyz_lab(xyz.Y / 1.0);
		double num3 = xyz_lab(xyz.Z / 1.08883);
		double l = 116.0 * num2 - 16.0;
		double a = 500.0 * (num - num2);
		double b = 200.0 * (num2 - num3);
		return new Lab(l, a, b);
		static double xyz_lab(double v)
		{
			if (v > 0.008856451679035631)
			{
				return Math.Pow(v, 1.0 / 3.0);
			}
			return (v * 903.2962962962963 + 16.0) / 116.0;
		}
	}

	public static Color ToColor(this Lab lab)
	{
		return lab.ToXyz().ToColor();
	}
}
