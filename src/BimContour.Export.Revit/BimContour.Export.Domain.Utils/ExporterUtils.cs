using System;
using System.Globalization;

namespace BimContour.Export.Domain.Utils;

public class ExporterUtils
{
	public const double Eps = 1E-09;

	public const double MinimumSlope = 0.3;

	private const double _inchToMm = 25.4;

	private const double _footToMm = 304.79999999999995;

	private const double _footToMeter = 0.30479999999999996;

	private const double _sqfToSqm = 0.09290303999999998;

	public static double MinLineLength => 1E-09;

	public static double TolPointOnPlane => 1E-09;

	public static bool IsZero(double a, double tolerance = 1E-09)
	{
		return tolerance > Math.Abs(a);
	}

	public static bool IsEqual(double a, double b, double tolerance = 1E-09)
	{
		return IsZero(b - a, tolerance);
	}

	public static int Compare(double a, double b, double tolerance = 1E-09)
	{
		return (!IsEqual(a, b, tolerance)) ? ((!(a < b)) ? 1 : (-1)) : 0;
	}

	public static double Max(double[] a)
	{
		double num = a[0];
		for (int i = 1; i <= a.GetUpperBound(0); i++)
		{
			if (num < a[i])
			{
				num = a[i];
			}
		}
		return num;
	}

	public static double FootToMeter(double length)
	{
		return 0.30479999999999996 * length;
	}

	public static double MeterToFoot(float length)
	{
		return (double)(length * 1000f) / 304.8;
	}

	public static double SquareFootToSquareMeter(double area)
	{
		return 0.09290303999999998 * area;
	}

	public static string PluralSuffix(int n)
	{
		return (1 == n) ? "" : "s";
	}

	public static string RealString(double a)
	{
		return a.ToString("0.##");
	}

	public static Guid StringToGuid(string id)
	{
		Guid guid = new Guid(id.Substring(0, 36));
		int num = int.Parse(id.Substring(37), NumberStyles.AllowHexSpecifier);
		int num2 = int.Parse(id.Substring(28, 8), NumberStyles.AllowHexSpecifier);
		string g = id.Substring(0, 28) + (num2 ^ num).ToString("x8");
		return new Guid(g);
	}
}
