using System;
using System.Windows.Media;
using ControlzEx.Standard;

namespace ControlzEx.Theming;

internal struct HSLColor
{
	public double A { get; set; }

	public double H { get; set; }

	public double S { get; set; }

	public double L { get; set; }

	public HSLColor(Color color)
	{
		A = 0.0;
		H = 0.0;
		L = 0.0;
		S = 0.0;
		byte r = color.R;
		byte g = color.G;
		byte b = color.B;
		byte a = color.A;
		byte b2 = Math.Min(r, Math.Min(g, b));
		byte b3 = Math.Max(r, Math.Max(g, b));
		int num = b3 - b2;
		if (num == 0)
		{
			H = 0.0;
		}
		else if (r == b3)
		{
			H = 60.0 * ((double)(g - b) / (double)num % 6.0);
		}
		else if (g == b3)
		{
			H = 60.0 * ((double)(b - r) / (double)num + 2.0);
		}
		else if (b == b3)
		{
			H = 60.0 * ((double)(r - g) / (double)num + 4.0);
		}
		if (H < 0.0)
		{
			H += 360.0;
		}
		L = 0.5 * (double)(b3 + b2) / 255.0;
		if (DoubleUtilities.AreClose(L, 0.0) || DoubleUtilities.AreClose(L, 1.0))
		{
			S = 0.0;
		}
		else
		{
			S = (double)num / (255.0 * (1.0 - Math.Abs(2.0 * L - 1.0)));
		}
		A = (double)(int)a / 255.0;
	}

	public HSLColor(double a, double h, double s, double l)
	{
		A = a;
		H = h;
		S = s;
		L = l;
	}

	public Color ToColor()
	{
		byte colorComponent = GetColorComponent(0);
		byte colorComponent2 = GetColorComponent(8);
		byte colorComponent3 = GetColorComponent(4);
		return Color.FromArgb((byte)Math.Round(A * 255.0), colorComponent, colorComponent2, colorComponent3);
	}

	public Color GetTintedColor(double tint)
	{
		double num = L * 255.0;
		num = ((!(tint < 0.0)) ? (num * (1.0 - tint) + (255.0 - 255.0 * (1.0 - tint))) : (num * (1.0 + tint)));
		return new HSLColor(A, H, S, num / 255.0).ToColor();
	}

	public static Color GetTintedColor(Color color, double tint)
	{
		return new HSLColor(color).GetTintedColor(tint);
	}

	private byte GetColorComponent(int n)
	{
		double num = S * Math.Min(L, 1.0 - L);
		double num2 = ((double)n + H / 30.0) % 12.0;
		return (byte)Math.Round(255.0 * (L - num * Math.Max(-1.0, Math.Min(num2 - 3.0, Math.Min(9.0 - num2, 1.0)))));
	}
}
