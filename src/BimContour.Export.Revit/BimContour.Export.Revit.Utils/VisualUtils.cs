using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils;

public static class VisualUtils
{
	public static void Plane(XYZ origin, XYZ normal, Document doc, bool inTransaction = false)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(doc, "temp"))
			{
				transaction.Start();
				Plane plane = Autodesk.Revit.DB.Plane.CreateByNormalAndOrigin(normal, origin);
				SketchPlane sketchPlane = SketchPlane.Create(doc, plane);
				doc.ActiveView.SketchPlane = sketchPlane;
				doc.ActiveView.ShowActiveWorkPlane();
				transaction.Commit();
				return;
			}
		}
		Plane plane2 = Autodesk.Revit.DB.Plane.CreateByNormalAndOrigin(normal, origin);
		SketchPlane sketchPlane2 = SketchPlane.Create(doc, plane2);
		doc.ActiveView.SketchPlane = sketchPlane2;
		doc.ActiveView.ShowActiveWorkPlane();
	}

	public static DirectShape Transform(Transform transform, Document doc, bool inTransaction = false, string value = "", Element element = null)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(doc, "temp"))
			{
				transaction.Start();
				DirectShape result = Transform(transform, doc, value, element);
				transaction.Commit();
				return result;
			}
		}
		return Transform(transform, doc, value, element);
	}

	public static DirectShape View(View view, bool inTransaction = false, string value = "")
	{
		Document document = view.Document;
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(document, "temp"))
			{
				transaction.Start();
				DirectShape result = View(view, value);
				transaction.Commit();
				return result;
			}
		}
		return View(view, value);
	}

	public static DirectShape Line(Document doc, XYZ start, XYZ end, bool inTransaction = false, string value = "", Element element = null, double a = 2.0)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(doc, "temp"))
			{
				transaction.Start();
				Solid solid = CreateSolidLine(start, end, a);
				DirectShape directShape = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
				directShape.SetShape(new GeometryObject[1] { solid });
				SetInfo(directShape, value, element);
				transaction.Commit();
				return directShape;
			}
		}
		Solid solid2 = CreateSolidLine(start, end, a);
		DirectShape directShape2 = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape2.SetShape(new GeometryObject[1] { solid2 });
		SetInfo(directShape2, value, element);
		return directShape2;
	}

	public static DirectShape Solid(Element element, Solid solid, bool inTransaction = false, string value = "")
	{
		Document document = element.Document;
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(document, "temp"))
			{
				transaction.Start();
				ElementId categoryId = new ElementId(BuiltInCategory.OST_GenericModel);
				DirectShape directShape = DirectShape.CreateElement(document, categoryId);
				directShape.SetShape(new GeometryObject[1] { solid });
				SetInfo(directShape, value, element);
				transaction.Commit();
				return directShape;
			}
		}
		ElementId categoryId2 = new ElementId(BuiltInCategory.OST_GenericModel);
		DirectShape directShape2 = DirectShape.CreateElement(document, categoryId2);
		directShape2.SetShape(new GeometryObject[1] { solid });
		SetInfo(directShape2, value, element);
		return directShape2;
	}

	public static DirectShape Point(Document doc, XYZ point, Element element, bool inTransaction = false, string value = "", double radius = 15.0, int round = 3)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(doc, "temp"))
			{
				transaction.Start();
				DirectShape result = Point(doc, element, point, value, radius, round);
				transaction.Commit();
				return result;
			}
		}
		return Point(doc, element, point, value, radius, round);
	}

	public static DirectShape Point(Element element, XYZ point, Document document, bool inTransaction = false, string value = "", double radius = 15.0, int round = 3)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction((document == null) ? element.Document : document, "temp"))
			{
				transaction.Start();
				DirectShape result = Point(element, point, value, radius, round, document);
				transaction.Commit();
				return result;
			}
		}
		return Point(element, point, value, radius, round, document);
	}

	public static DirectShape BoundingBox(BoundingBoxXYZ bb, Document doc, bool inTransaction = false, string value = "", Element element = null)
	{
		if (inTransaction)
		{
			using (Transaction transaction = new Transaction(doc, "temp"))
			{
				transaction.Start();
				DirectShape result = BoundingBox(bb, doc, value, element);
				transaction.Commit();
				return result;
			}
		}
		return BoundingBox(bb, doc, value, element);
	}

	private static DirectShape BoundingBox(BoundingBoxXYZ bb, Document doc, string value, Element element)
	{
		XYZ min = bb.Min;
		XYZ max = bb.Max;
		XYZ xYZ = new XYZ(min.X, min.Y, min.Z);
		XYZ xYZ2 = new XYZ(max.X, min.Y, min.Z);
		XYZ xYZ3 = new XYZ(min.X, max.Y, min.Z);
		XYZ xYZ4 = new XYZ(max.X, max.Y, min.Z);
		XYZ xYZ5 = new XYZ(min.X, min.Y, max.Z);
		XYZ xYZ6 = new XYZ(max.X, min.Y, max.Z);
		XYZ xYZ7 = new XYZ(min.X, max.Y, max.Z);
		XYZ xYZ8 = new XYZ(max.X, max.Y, max.Z);
		int num = 2;
		Solid solid = CreateSolidLine(xYZ, xYZ2, num);
		Solid solid2 = CreateSolidLine(xYZ2, xYZ4, num);
		Solid solid3 = CreateSolidLine(xYZ4, xYZ3, num);
		Solid solid4 = CreateSolidLine(xYZ3, xYZ, num);
		Solid solid5 = CreateSolidLine(xYZ5, xYZ6, num);
		Solid solid6 = CreateSolidLine(xYZ6, xYZ8, num);
		Solid solid7 = CreateSolidLine(xYZ8, xYZ7, num);
		Solid solid8 = CreateSolidLine(xYZ7, xYZ5, num);
		Solid solid9 = CreateSolidLine(xYZ, xYZ5, num);
		Solid solid10 = CreateSolidLine(xYZ2, xYZ6, num);
		Solid solid11 = CreateSolidLine(xYZ4, xYZ8, num);
		Solid solid12 = CreateSolidLine(xYZ3, xYZ7, num);
		DirectShape directShape = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.SetShape(new GeometryObject[12]
		{
			solid, solid2, solid3, solid4, solid5, solid6, solid7, solid8, solid9, solid10,
			solid11, solid12
		});
		SetInfo(directShape, value, element);
		return directShape;
	}

	private static void SetInfo(DirectShape ds, string value, Element element)
	{
		ds.LookupParameter("Комментарии").Set(value);
		if (element != null)
		{
			ds.LookupParameter("Марка").Set($"Id: {element.Id.IntegerValue}");
		}
	}

	private static Solid CreateSphere(XYZ point, double radius)
	{
		List<Curve> list = new List<Curve>();
		XYZ xYZ = point + new XYZ(0.0, radius, 0.0);
		XYZ xYZ2 = point - new XYZ(0.0, radius, 0.0);
		list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ, xYZ2));
		list.Add(Arc.Create(xYZ2, xYZ, point + new XYZ(radius, 0.0, 0.0)));
		CurveLoop curveLoop = CurveLoop.Create(list);
		SolidOptions solidOptions = new SolidOptions(ElementId.InvalidElementId, ElementId.InvalidElementId);
		Frame frame = new Frame(point, XYZ.BasisX, -XYZ.BasisZ, XYZ.BasisY);
		if (Frame.CanDefineRevitGeometry(frame))
		{
			return GeometryCreationUtilities.CreateRevolvedGeometry(frame, new CurveLoop[1] { curveLoop }, 0.0, Math.PI * 2.0, solidOptions);
		}
		return null;
	}

	private static Solid CreateSolidLine(XYZ start, XYZ end, double a = 5.0)
	{
		a /= 304.8;
		XYZ xYZ = end - start;
		double length = xYZ.GetLength();
		Plane plane = Autodesk.Revit.DB.Plane.CreateByNormalAndOrigin(xYZ, start);
		XYZ xYZ2 = plane.XVec.Normalize();
		XYZ xYZ3 = plane.YVec.Normalize();
		XYZ xYZ4 = start + xYZ2 * a + xYZ3 * a;
		XYZ xYZ5 = start + xYZ2 * a - xYZ3 * a;
		XYZ xYZ6 = start - xYZ2 * a - xYZ3 * a;
		XYZ xYZ7 = start - xYZ2 * a + xYZ3 * a;
		CurveLoop item = CurveLoop.Create(new List<Curve>
		{
			Autodesk.Revit.DB.Line.CreateBound(xYZ4, xYZ5),
			Autodesk.Revit.DB.Line.CreateBound(xYZ5, xYZ6),
			Autodesk.Revit.DB.Line.CreateBound(xYZ6, xYZ7),
			Autodesk.Revit.DB.Line.CreateBound(xYZ7, xYZ4)
		});
		return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, xYZ, length);
	}

	private static DirectShape Point(Element element, XYZ point, string value, double radius, int round, Document doc)
	{
		radius /= 304.8;
		Solid solid = CreateSphere(point, radius);
		DirectShape directShape = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.SetShape(new GeometryObject[1] { solid });
		SetInfo(directShape, value, element);
		if (!string.IsNullOrWhiteSpace(value))
		{
			directShape.LookupParameter("Комментарии").Set($"({Math.Round(point.X, round)},{Math.Round(point.Y, round)},{Math.Round(point.Z, round)})");
		}
		return directShape;
	}

	private static DirectShape Point(Document doc, Element element, XYZ point, string value, double radius, int round)
	{
		radius /= 304.8;
		Solid solid = CreateSphere(point, radius);
		DirectShape directShape = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.SetShape(new GeometryObject[1] { solid });
		SetInfo(directShape, value, element);
		if (!string.IsNullOrWhiteSpace(value))
		{
			directShape.LookupParameter("Комментарии").Set($"({Math.Round(point.X, round)},{Math.Round(point.Y, round)},{Math.Round(point.Z, round)})");
		}
		return directShape;
	}

	private static DirectShape Transform(Transform transform, Document doc, string value, Element element)
	{
		double radius = 125.0 / 762.0;
		XYZ origin = transform.Origin;
		Solid solid = CreateSphere(origin, radius);
		Solid solid2 = CreateSolidLine(origin, origin + transform.BasisZ * 10.0);
		Solid solid3 = CreateSolidLine(origin, origin + transform.BasisY * 5.0);
		Solid solid4 = CreateSolidLine(origin, origin + transform.BasisX * 1.0);
		DirectShape directShape = DirectShape.CreateElement(doc, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.SetShape(new GeometryObject[4] { solid, solid2, solid3, solid4 });
		SetInfo(directShape, value, element);
		return directShape;
	}

	private static DirectShape View(View view, string value)
	{
		Document document = view.Document;
		double radius = 125.0 / 762.0;
		XYZ origin = view.Origin;
		XYZ xYZ = view.ViewDirection.Normalize();
		XYZ xYZ2 = view.RightDirection.Normalize();
		XYZ xYZ3 = view.UpDirection.Normalize();
		Solid solid = CreateSphere(origin, radius);
		Solid solid2 = CreateSolidLine(origin, origin + xYZ * 6.0);
		Solid solid3 = CreateSolidLine(origin, origin + xYZ2 * 3.0);
		Solid solid4 = CreateSolidLine(origin, origin + xYZ3 * 3.0);
		DirectShape directShape = DirectShape.CreateElement(document, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.SetShape(new GeometryObject[4] { solid, solid2, solid3, solid4 });
		SetInfo(directShape, value, view);
		return directShape;
	}
}
