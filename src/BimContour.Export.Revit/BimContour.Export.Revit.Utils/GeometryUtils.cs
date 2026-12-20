using System;
using System.Numerics;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Utils;

namespace BimContour.Export.Revit.Utils;

public static class GeometryUtils
{
	public static double[] ConvertOriginToSharedCoordinates(XYZ point)
	{
		double num = ExporterUtils.FootToMeter(point.X);
		double num2 = ExporterUtils.FootToMeter(point.Z);
		double num3 = 0.0 - ExporterUtils.FootToMeter(point.Y);
		return new double[3] { num, num2, num3 };
	}

	public static Vector3 ConvertVertexToSharedCoordinates(XYZ point, Document currentDocument)
	{
		Transform inverse = currentDocument.ActiveProjectLocation.GetTotalTransform().Inverse;
		inverse.Origin = new XYZ();
		XYZ xYZ = inverse.OfPoint(point);
		return new Vector3
		{
			X = (float)ExporterUtils.FootToMeter(xYZ.X),
			Y = (float)ExporterUtils.FootToMeter(xYZ.Z),
			Z = (float)ExporterUtils.FootToMeter(0.0 - xYZ.Y)
		};
	}

	public static Vector3 ConvertDirectionToSharedCoordinates(XYZ direction, Document currentDocument)
	{
		if (direction == null || direction.IsZeroLength())
		{
			return Vector3.Zero;
		}
		Transform inverse = currentDocument.ActiveProjectLocation.GetTotalTransform().Inverse;
		inverse.Origin = new XYZ();
		XYZ xYZ = inverse.OfVector(direction.Normalize());
		Vector3 value = new Vector3((float)xYZ.X, (float)xYZ.Z, (float)(0.0 - xYZ.Y));
		if (value.LengthSquared() < float.Epsilon)
		{
			return Vector3.Zero;
		}
		return Vector3.Normalize(value);
	}

	public static bool IsAlmostEqualTo(XYZ pt1, XYZ pt2)
	{
		if (Math.Round(pt1.X, 8) == Math.Round(pt2.X, 8) && Math.Round(pt1.Y, 8) == Math.Round(pt2.Y, 8))
		{
			return Math.Round(pt1.Z, 8) == Math.Round(pt2.Z, 8);
		}
		return false;
	}
}
