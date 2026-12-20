using System.Numerics;

namespace BimContour.Export.Domain.GeometryData;

public class BoundingBoxData
{
	public double[] Min { get; private set; }

	public double[] Max { get; private set; }

	public BoundingBoxData()
	{
		Vector3 vector = default;
	}

	public BoundingBoxData(double[] min, double[] max)
	{
		Max = max;
		Min = min;
	}

	public void AddMaxVector(double x, double y, double z)
	{
		Max[0] = x;
		Max[1] = y;
		Max[2] = z;
	}

	public void AddMinVector(double x, double y, double z)
	{
		Min[0] = x;
		Min[1] = y;
		Min[2] = z;
	}
}
