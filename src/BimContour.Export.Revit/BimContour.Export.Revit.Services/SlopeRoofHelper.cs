using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Services;

public static class SlopeRoofHelper
{
	public static List<BuiltInCategory> ValidCategory { get; } = new List<BuiltInCategory>
	{
		BuiltInCategory.OST_Floors,
		BuiltInCategory.OST_Roofs,
		BuiltInCategory.OST_Ceilings
	};

	public static List<Curve> GetSlopeCurves(Options options, Element element)
	{
		if (element.Category == null)
		{
			return new List<Curve>();
		}
		BuiltInCategory item = (BuiltInCategory)element.Category.GetHashCode();
		if (!ValidCategory.Contains(item))
		{
			return new List<Curve>();
		}
		List<Curve> source = ((!(element is FamilyInstance familyInstance)) ? GetCurvesFromElement(options, element) : GetCurvesFromFamilyInstance(options, familyInstance));
		return (from x in source.Where(IsSlopeCurve)
			select Up(x, 2)).ToList();
	}

	private static List<Curve> GetCurvesFromFamilyInstance(Options options, FamilyInstance familyInstance)
	{
		List<Curve> list = new List<Curve>();
		foreach (GeometryElement item in from GeometryInstance x in from x in ((Element)familyInstance).get_Geometry(options)
				where x is GeometryInstance
				select x
			select x.SymbolGeometry)
		{
			foreach (GeometryObject item2 in item)
			{
				if (!(item2 is Solid solid))
				{
					continue;
				}
				foreach (Edge edge in solid.Edges)
				{
					list.Add(edge.AsCurve());
				}
			}
		}
		return list;
	}

	private static List<Curve> GetCurvesFromElement(Options options, Element element)
	{
		List<Curve> list = new List<Curve>();
		foreach (GeometryObject item in element.get_Geometry(options))
		{
			if (!(item is Solid solid))
			{
				continue;
			}
			foreach (Edge edge in solid.Edges)
			{
				list.Add(edge.AsCurve());
			}
		}
		return list;
	}

	private static bool IsSlopeCurve(Curve curve)
	{
		if (!(curve is Line line))
		{
			return false;
		}
		double z = line.Direction.Z;
		if (!AboutEqual(z, 0.0))
		{
			return !AboutEqual(Math.Abs(z), 1.0);
		}
		return false;
	}

	private static bool AboutEqual(double x, double y)
	{
		return Math.Abs(x - y) <= 1E-05;
	}

	private static Curve Up(Curve curve, int mm)
	{
		double z = (double)mm / 304.8;
		Transform transform = Transform.CreateTranslation(new XYZ(0.0, 0.0, z));
		return curve.CreateTransformed(transform);
	}
}
