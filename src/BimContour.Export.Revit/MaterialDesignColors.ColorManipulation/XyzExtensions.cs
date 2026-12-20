using System;
using System.Windows.Media;

namespace MaterialDesignColors.ColorManipulation;

internal static class XyzExtensions
{
	public static Color ToColor(this Xyz xyz)
	{
		double d = xyz_rgb(3.2404542 * xyz.X - 1.5371385 * xyz.Y - 0.4985314 * xyz.Z);
		double d2 = xyz_rgb(-0.969266 * xyz.X + 1.8760108 * xyz.Y + 0.041556 * xyz.Z);
		return Color.FromRgb(b: clip(xyz_rgb(0.0556434 * xyz.X - 0.2040259 * xyz.Y + 1.0572252 * xyz.Z)), r: clip(d), g: clip(d2));
		static byte clip(double num)
		{
			if (num < 0.0)
			{
				return 0;
			}
			if (num > 255.0)
			{
				return byte.MaxValue;
			}
			return (byte)Math.Round(num);
		}
		static double xyz_rgb(double num)
		{
			if (num > 0.0031308)
			{
				return 255.0 * (1.055 * Math.Pow(num, 5.0 / 12.0) - 0.055);
			}
			return 255.0 * (12.92 * num);
		}
	}

	public static Xyz ToXyz(this Color c)
	{
		double num = rgb_xyz((int)c.R);
		double num2 = rgb_xyz((int)c.G);
		double num3 = rgb_xyz((int)c.B);
		double x = 0.4124564 * num + 0.3575761 * num2 + 0.1804375 * num3;
		double y = 0.2126729 * num + 0.7151522 * num2 + 0.072175 * num3;
		double z = 0.0193339 * num + 0.119192 * num2 + 0.9503041 * num3;
		return new Xyz(x, y, z);
		static double rgb_xyz(double v)
		{
			v /= 255.0;
			if (v > 0.04045)
			{
				return Math.Pow((v + 0.055) / 1.055, 2.4);
			}
			return v / 12.92;
		}
	}

	public static Xyz ToXyz(this Lab lab)
	{
		double num = (lab.L + 16.0) / 116.0;
		double d = (double.IsNaN(lab.A) ? num : (num + lab.A / 500.0));
		double d2 = (double.IsNaN(lab.B) ? num : (num - lab.B / 200.0));
		num = 1.0 * lab_xyz(num);
		d = 0.95047 * lab_xyz(d);
		d2 = 1.08883 * lab_xyz(d2);
		return new Xyz(d, num, d2);
		static double lab_xyz(double num2)
		{
			if (num2 > LabConstants.eCubedRoot)
			{
				return num2 * num2 * num2;
			}
			return (116.0 * num2 - 16.0) / 903.2962962962963;
		}
	}
}
