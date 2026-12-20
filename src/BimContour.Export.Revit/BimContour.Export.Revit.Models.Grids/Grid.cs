using System.Collections.Generic;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Models.Grids;

public class Grid
{
	public List<Curve> TransformCurves { get; }

	public Document Document { get; }

	public bool IsLink { get; }

	public List<XYZ> Points { get; }

	public string Name { get; }

	public Grid(string name, List<XYZ> points, bool isLink, List<Curve> curves, Document doc)
	{
		TransformCurves = curves;
		Name = name;
		Points = points;
		IsLink = isLink;
		Document = doc;
	}

	public override bool Equals(object obj)
	{
		if (obj is Grid grid)
		{
			if (!(Name == grid.Name))
			{
				return false;
			}
			if (TransformCurves.Count != grid.TransformCurves.Count)
			{
				return false;
			}
			for (int i = 0; i < TransformCurves.Count; i++)
			{
				Curve curve = TransformCurves[i];
				Curve curve2 = grid.TransformCurves[i];
				if (curve is Line line && curve2 is Line line2)
				{
					XYZ direction = line.Direction;
					XYZ direction2 = line2.Direction;
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ endPoint3 = line2.GetEndPoint(0);
					XYZ endPoint4 = line2.GetEndPoint(1);
					if (!GeometryUtils.IsAlmostEqualTo(direction, direction2))
					{
						return false;
					}
					if ((!GeometryUtils.IsAlmostEqualTo(endPoint, endPoint3) || !GeometryUtils.IsAlmostEqualTo(endPoint2, endPoint4)) && (!GeometryUtils.IsAlmostEqualTo(endPoint, endPoint4) || !GeometryUtils.IsAlmostEqualTo(endPoint2, endPoint3)))
					{
						return false;
					}
				}
				else
				{
					if (!(curve is Arc arc) || !(curve2 is Arc arc2))
					{
						return false;
					}
					XYZ endPoint5 = arc.GetEndPoint(0);
					XYZ endPoint6 = arc.GetEndPoint(1);
					XYZ endPoint7 = arc2.GetEndPoint(0);
					XYZ endPoint8 = arc2.GetEndPoint(1);
					if ((!GeometryUtils.IsAlmostEqualTo(endPoint5, endPoint7) || !GeometryUtils.IsAlmostEqualTo(endPoint6, endPoint8)) && (!GeometryUtils.IsAlmostEqualTo(endPoint5, endPoint8) || !GeometryUtils.IsAlmostEqualTo(endPoint6, endPoint7)))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}
}
