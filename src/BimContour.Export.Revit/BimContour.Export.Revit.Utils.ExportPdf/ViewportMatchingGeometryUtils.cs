using System;
using System.Numerics;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class ViewportMatchingGeometryUtils
{
	public const double ViewportOutlinePaddingFt = 0.01;

	public static XYZ[] GetViewportCornersOnSheet(Viewport viewport)
	{
		Outline boxOutline = viewport.GetBoxOutline();
		double num = Math.Min(boxOutline.MinimumPoint.X, boxOutline.MaximumPoint.X);
		double num2 = Math.Max(boxOutline.MinimumPoint.X, boxOutline.MaximumPoint.X);
		double num3 = Math.Min(boxOutline.MinimumPoint.Y, boxOutline.MaximumPoint.Y);
		double num4 = Math.Max(boxOutline.MinimumPoint.Y, boxOutline.MaximumPoint.Y);
		double x = num + 0.01;
		double x2 = num2 - 0.01;
		double y = num3 + 0.01;
		double y2 = num4 - 0.01;
		return new XYZ[4]
		{
			new XYZ(x, y, 0.0),
			new XYZ(x2, y, 0.0),
			new XYZ(x2, y2, 0.0),
			new XYZ(x, y2, 0.0)
		};
	}

	public static XYZ[] GetViewOutlineCornersInModel(View view)
	{
		BoundingBoxUV outline = view.Outline;
		double u = outline.Min.U;
		double u2 = outline.Max.U;
		double v = outline.Min.V;
		double v2 = outline.Max.V;
		XYZ origin = view.Origin;
		XYZ right = view.RightDirection.Normalize();
		XYZ up = view.UpDirection.Normalize();
		int scale = view.Scale;
		return new XYZ[4]
		{
			ToWorld(u, v),
			ToWorld(u2, v),
			ToWorld(u2, v2),
			ToWorld(u, v2)
		};
		XYZ ToWorld(double num, double num2)
		{
			return origin + right * (num * (double)scale) + up * (num2 * (double)scale);
		}
	}

	public static float[] CreateViewRotation3x3(View view, Document doc)
	{
		Vector3 vector = GeometryUtils.ConvertDirectionToSharedCoordinates(view.RightDirection, doc);
		Vector3 vector2 = GeometryUtils.ConvertDirectionToSharedCoordinates(view.UpDirection, doc);
		Vector3 vector3 = GeometryUtils.ConvertDirectionToSharedCoordinates(view.ViewDirection, doc);
		return new float[9] { vector.X, vector.Y, vector.Z, vector2.X, vector2.Y, vector2.Z, vector3.X, vector3.Y, vector3.Z };
	}
}
