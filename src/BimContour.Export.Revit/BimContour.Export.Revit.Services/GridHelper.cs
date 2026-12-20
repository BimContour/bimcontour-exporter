using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Metadata;
using BimContour.Export.Revit.Models.Grids;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Services;

public static class GridHelper
{
	public static List<BimContour.Export.Revit.Models.Grids.Grid> GetGrids(Document doc, Transform linkTransform = null)
	{
		List<BimContour.Export.Revit.Models.Grids.Grid> list = new List<BimContour.Export.Revit.Models.Grids.Grid>();
		bool isLink = linkTransform != null;
		foreach (MultiSegmentGrid multiSegmentGrid in ElementsCollector.GetMultiSegmentGrids(doc))
		{
			List<XYZ> list2 = new List<XYZ>();
			List<Curve> sortedGridCurves = SortedGrids((from id in multiSegmentGrid.GetGridIds()
				select doc.GetElement(id) as Autodesk.Revit.DB.Grid).ToList());
			List<Curve> transformedGrids = GetTransformedGrids(linkTransform, sortedGridCurves);
			foreach (Curve item in transformedGrids)
			{
				List<XYZ> pointsForCurve = GetPointsForCurve(item, doc);
				list2.AddRange(pointsForCurve);
			}
			string name = ((Element)multiSegmentGrid).get_Parameter(BuiltInParameter.DATUM_TEXT).AsString();
			list.Add(new BimContour.Export.Revit.Models.Grids.Grid(name, list2, isLink, transformedGrids, doc));
		}
		foreach (Autodesk.Revit.DB.Grid item2 in ElementsCollector.GetGridsThatAreNotMultiSegment(doc))
		{
			string name2 = ((Element)item2).get_Parameter(BuiltInParameter.DATUM_TEXT).AsString();
			List<Curve> transformedGrids2 = GetTransformedGrids(linkTransform, new List<Curve> { item2.Curve });
			List<XYZ> pointsForCurve2 = GetPointsForCurve(transformedGrids2[0], doc);
			list.Add(new BimContour.Export.Revit.Models.Grids.Grid(name2, pointsForCurve2, isLink, transformedGrids2, doc));
		}
		return list;
	}

	private static List<Curve> GetTransformedGrids(Transform linkTransform, List<Curve> sortedGridCurves)
	{
		if (linkTransform == null)
		{
			return sortedGridCurves;
		}
		List<Curve> list = new List<Curve>();
		foreach (Curve sortedGridCurf in sortedGridCurves)
		{
			Curve item = sortedGridCurf.CreateTransformed(linkTransform);
			list.Add(item);
		}
		return list;
	}

	private static List<Curve> SortedGrids(List<Autodesk.Revit.DB.Grid> grids)
	{
		List<Curve> list = grids.Select((Autodesk.Revit.DB.Grid g) => g.Curve).ToList();
		(XYZ, Curve) firstElement = GetFirstElement(list);
		List<Curve> list2 = new List<Curve>();
		if (GeometryUtils.IsAlmostEqualTo(firstElement.Item2.GetEndPoint(0), firstElement.Item1))
		{
			list2.Add(firstElement.Item2);
		}
		else
		{
			list2.Add(firstElement.Item2.CreateReversed());
		}
		list.Remove(firstElement.Item2);
		XYZ endPoint = list2.First().GetEndPoint(1);
		while (list.Any())
		{
			Curve curve = null;
			foreach (Curve item in list)
			{
				if (GeometryUtils.IsAlmostEqualTo(endPoint, item.GetEndPoint(0)))
				{
					curve = item;
					list2.Add(item);
					endPoint = item.GetEndPoint(1);
					break;
				}
				if (GeometryUtils.IsAlmostEqualTo(endPoint, item.GetEndPoint(1)))
				{
					curve = item;
					list2.Add(item.CreateReversed());
					endPoint = item.CreateReversed().GetEndPoint(1);
					break;
				}
			}
			if (!(curve != null))
			{
				break;
			}
			list.Remove(curve);
		}
		return list2;
	}

	private static (XYZ firstPoint, Curve curve) GetFirstElement(List<Curve> curves)
	{
		List<(XYZ, Curve)> list = new List<(XYZ, Curve)>();
		foreach (Curve curf in curves)
		{
			list.Add((curf.GetEndPoint(0), curf));
			list.Add((curf.GetEndPoint(1), curf));
		}
		return list.GroupBy(((XYZ point, Curve curve) el) => (X: Math.Round(el.point.X, 8), Y: Math.Round(el.point.Y, 8), Z: Math.Round(el.point.Z, 8))).First((IGrouping<(double X, double Y, double Z), (XYZ point, Curve curve)> gr) => gr.Count() == 1).First();
	}

	private static List<XYZ> GetPointsForCurve(Curve curve, Document doc)
	{
		List<XYZ> list = new List<XYZ>();
		if (curve is Line line)
		{
			list.Add(line.GetEndPoint(0));
			list.Add(line.GetEndPoint(1));
		}
		else if (curve is Arc arc)
		{
			double num = 125.0 / 762.0;
			double length = arc.Length;
			int num2 = (int)(length / num);
			list.Add(arc.GetEndPoint(0));
			if (num2 > 2)
			{
				double endParameter = arc.GetEndParameter(0);
				double endParameter2 = arc.GetEndParameter(1);
				for (int i = 1; i < num2; i++)
				{
					double num3 = endParameter + (endParameter2 - endParameter) * num / length * (double)i;
					if (arc.IsInside(num3))
					{
						double parameter = arc.ComputeNormalizedParameter(num3);
						list.Add(arc.Evaluate(parameter, normalized: true));
					}
				}
			}
			list.Add(arc.GetEndPoint(1));
		}
		return list;
	}

	public static MetaModelGrid ConvertToMetaModelGrid(BimContour.Export.Revit.Models.Grids.Grid g, Document doc)
	{
		return new MetaModelGrid(g.Name, (from p in g.Points
			select GeometryUtils.ConvertVertexToSharedCoordinates(p, doc) into v
			select new List<double> { v.X, v.Z }).SelectMany((List<double> v) => v.ToList()).ToList());
	}
}
