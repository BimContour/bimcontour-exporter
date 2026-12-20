namespace BimContourCore.Domain.Shared.PdfFiles;

internal class PointForMatching
{
	public Vector3 Point3d { get; set; }

	public Vector2 Point2d { get; set; }

	public PointForMatching()
	{
	}

	public PointForMatching(Vector3 point3d, Vector2 point2d)
	{
		Point3d = point3d;
		Point2d = point2d;
	}
}
