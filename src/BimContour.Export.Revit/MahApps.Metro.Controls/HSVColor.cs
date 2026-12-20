using System;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal struct HSVColor : IEquatable<HSVColor>
{
	public double A { get; }

	public double Hue { get; }

	public double Saturation { get; }

	public double Value { get; }

	public HSVColor(Color color)
	{
		A = (double)(int)color.A / 255.0;
		Hue = 0.0;
		Saturation = 0.0;
		Value = 0.0;
		byte b = Math.Max(color.R, Math.Max(color.G, color.B));
		byte b2 = Math.Min(color.R, Math.Min(color.G, color.B));
		int num = b - b2;
		if (num != 0)
		{
			if (b == color.R)
			{
				Hue = 60.0 * ((double)(color.G - color.B) / (double)num % 6.0);
			}
			else if (b == color.G)
			{
				Hue = 60.0 * (2.0 + (double)(color.B - color.R) / (double)num);
			}
			else if (b == color.B)
			{
				Hue = 60.0 * (4.0 + (double)(color.R - color.G) / (double)num);
			}
		}
		if (Hue < 0.0)
		{
			Hue += 360.0;
		}
		if (b == 0)
		{
			Saturation = 0.0;
		}
		else
		{
			Saturation = (double)num / (double)(int)b;
		}
		Value = (double)(int)b / 255.0;
	}

	public HSVColor(double hue, double saturation, double value)
	{
		A = 1.0;
		Hue = hue;
		Saturation = saturation;
		Value = value;
	}

	public HSVColor(double a, double hue, double saturation, double value)
	{
		A = a;
		Hue = hue;
		Saturation = saturation;
		Value = value;
	}

	public Color ToColor()
	{
		return Color.FromArgb((byte)Math.Round(A * 255.0), GetColorComponent(5), GetColorComponent(3), GetColorComponent(1));
	}

	private byte GetColorComponent(int n)
	{
		double num = ((double)n + Hue / 60.0) % 6.0;
		return (byte)Math.Round((Value - Value * Saturation * Math.Max(0.0, Math.Min(num, Math.Min(4.0 - num, 1.0)))) * 255.0);
	}

	public bool Equals(HSVColor other)
	{
		if (Hue.IsCloseTo(other.Hue) && A.IsCloseTo(other.A) && Saturation.IsCloseTo(other.Saturation))
		{
			return Value.IsCloseTo(other.Value);
		}
		return false;
	}
}
