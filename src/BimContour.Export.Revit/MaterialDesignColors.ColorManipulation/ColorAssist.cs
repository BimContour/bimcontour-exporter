using System;
using System.Windows.Media;

namespace MaterialDesignColors.ColorManipulation;

internal static class ColorAssist
{
	public static float RelativeLuminance(this Color color)
	{
		return 0.2126f * Calc((float)(int)color.R / 255f) + 0.7152f * Calc((float)(int)color.G / 255f) + 0.0722f * Calc((float)(int)color.B / 255f);
		static float Calc(float colorValue)
		{
			if (!(colorValue <= 0.03928f))
			{
				return (float)Math.Pow((colorValue + 0.055f) / 1.055f, 2.4);
			}
			return colorValue / 12.92f;
		}
	}

	public static float ContrastRatio(this Color color, Color color2)
	{
		float num = color.RelativeLuminance();
		float num2 = color2.RelativeLuminance();
		if (num2 > num)
		{
			float num3 = num;
			num = num2;
			num2 = num3;
		}
		return (num + 0.05f) / (num2 + 0.05f);
	}

	public static Color EnsureContrastRatio(this Color foreground, Color background, float targetRatio, float tolerance = 0.1f)
	{
		double offset;
		return foreground.EnsureContrastRatio(background, targetRatio, out offset, tolerance);
	}

	public static Color EnsureContrastRatio(this Color foreground, Color background, float targetRatio, out double offset, float tolerance = 0.1f)
	{
		offset = 0.0;
		float num = foreground.ContrastRatio(background);
		if (num > targetRatio)
		{
			return foreground;
		}
		float num2 = background.ContrastRatio(Colors.White);
		bool flag = background.ContrastRatio(Colors.Black) > num2;
		Color color = foreground;
		double? num3 = null;
		while ((num < targetRatio - tolerance || num > targetRatio + tolerance) && color != Colors.White && color != Colors.Black)
		{
			if ((double)(num - targetRatio) < 0.0)
			{
				if (flag)
				{
					if (num3 < 0.0)
					{
						num3 /= -2.0;
					}
					else
					{
						double valueOrDefault = num3.GetValueOrDefault();
						if (!num3.HasValue)
						{
							valueOrDefault = 1.0;
							num3 = valueOrDefault;
						}
					}
				}
				else if (num3 > 0.0)
				{
					num3 /= -2.0;
				}
				else
				{
					double valueOrDefault = num3.GetValueOrDefault();
					if (!num3.HasValue)
					{
						valueOrDefault = -1.0;
						num3 = valueOrDefault;
					}
				}
			}
			else if (flag)
			{
				if (num3 > 0.0)
				{
					num3 /= -2.0;
				}
				else
				{
					double valueOrDefault = num3.GetValueOrDefault();
					if (!num3.HasValue)
					{
						valueOrDefault = -1.0;
						num3 = valueOrDefault;
					}
				}
			}
			else if (num3 < 0.0)
			{
				num3 /= -2.0;
			}
			else
			{
				double valueOrDefault = num3.GetValueOrDefault();
				if (!num3.HasValue)
				{
					valueOrDefault = 1.0;
					num3 = valueOrDefault;
				}
			}
			offset += num3.Value;
			color = foreground.ShiftLightness(offset);
			num = color.ContrastRatio(background);
		}
		return color;
	}

	public static Color ContrastingForegroundColor(this Color color)
	{
		if (!color.IsLightColor())
		{
			return Colors.White;
		}
		return Colors.Black;
	}

	public static bool IsLightColor(this Color color)
	{
		double num = rgb_srgb((int)color.R);
		double num2 = rgb_srgb((int)color.G);
		double num3 = rgb_srgb((int)color.B);
		return 0.2126 * num + 0.7152 * num2 + 0.0722 * num3 > 0.179;
		static double rgb_srgb(double d)
		{
			d /= 255.0;
			if (!(d > 0.03928))
			{
				return d / 12.92;
			}
			return Math.Pow((d + 0.055) / 1.055, 2.4);
		}
	}

	public static bool IsDarkColor(this Color color)
	{
		return !color.IsLightColor();
	}

	public static Color ShiftLightness(this Color color, double amount = 1.0)
	{
		Lab lab = color.ToLab();
		return new Lab(lab.L - 18.0 * amount, lab.A, lab.B).ToColor();
	}

	public static Color ShiftLightness(this Color color, int amount = 1)
	{
		Lab lab = color.ToLab();
		return new Lab(lab.L - 18.0 * (double)amount, lab.A, lab.B).ToColor();
	}

	public static Color Darken(this Color color, int amount = 1)
	{
		return color.ShiftLightness(amount);
	}

	public static Color Lighten(this Color color, int amount = 1)
	{
		return color.ShiftLightness(-amount);
	}
}
