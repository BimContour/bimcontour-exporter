using System;
using System.Linq;
using System.Windows.Media;

namespace MaterialDesignColors.ColorManipulation;

internal static class HsbExtensions
{
	public static Color ToColor(this Hsb hsv)
	{
		double num = hsv.Hue;
		double saturation = hsv.Saturation;
		double brightness = hsv.Brightness;
		brightness *= 255.0;
		if (saturation.IsCloseTo(0.0))
		{
			return Color.FromRgb((byte)brightness, (byte)brightness, (byte)brightness);
		}
		if (num.IsCloseTo(360.0))
		{
			num = 0.0;
		}
		while (num > 360.0)
		{
			num -= 360.0;
		}
		for (; num < 0.0; num += 360.0)
		{
		}
		num /= 60.0;
		int num2 = (int)Math.Floor(num);
		double num3 = num - (double)num2;
		double num4 = brightness * (1.0 - saturation);
		double num5 = brightness * (1.0 - saturation * num3);
		double num6 = brightness * (1.0 - saturation * (1.0 - num3));
		return num2 switch
		{
			0 => Color.FromRgb((byte)brightness, (byte)num6, (byte)num4), 
			1 => Color.FromRgb((byte)num5, (byte)brightness, (byte)num4), 
			2 => Color.FromRgb((byte)num4, (byte)brightness, (byte)num6), 
			3 => Color.FromRgb((byte)num4, (byte)num5, (byte)brightness), 
			4 => Color.FromRgb((byte)num6, (byte)num4, (byte)brightness), 
			5 => Color.FromRgb((byte)brightness, (byte)num4, (byte)num5), 
			_ => throw new InvalidOperationException("Invalid HSB values"), 
		};
	}

	public static Hsb ToHsb(this Color color)
	{
		double num = (int)color.R;
		double num2 = (int)color.G;
		double num3 = (int)color.B;
		num /= 255.0;
		num2 /= 255.0;
		num3 /= 255.0;
		double[] source = new double[3] { num, num2, num3 };
		double num4 = source.Max();
		double num5 = source.Min();
		double brightness = num4;
		double num6 = num4;
		double num7 = num4 - num5;
		double saturation = (num4.IsCloseTo(0.0) ? 0.0 : (num7 / num4));
		if (num4.IsCloseTo(num5))
		{
			num6 = 0.0;
		}
		else
		{
			if (num4.IsCloseTo(num))
			{
				num6 = (num2 - num3) / num7 + (double)((num2 < num3) ? 6 : 0);
			}
			else if (num4.IsCloseTo(num2))
			{
				num6 = (num3 - num) / num7 + 2.0;
			}
			else if (num4.IsCloseTo(num3))
			{
				num6 = (num - num2) / num7 + 4.0;
			}
			num6 *= 60.0;
		}
		return new Hsb(num6, saturation, brightness);
	}

	private static bool IsCloseTo(this double value, double target, double tolerance = double.Epsilon)
	{
		return Math.Abs(value - target) < tolerance;
	}
}
