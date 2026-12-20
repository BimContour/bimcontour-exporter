using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Gltf;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Services;

internal class RevitGltfInstanceNodesList : GltfInstanceNodesList
{
	private readonly ExportElement _exportElement;

	private readonly GeometryElement _geomElement;

	private readonly MEPSystemType _system;

	private const double MIN_REVIT_LENGTH_IN_FOOT = 0.00265748031496063;

	private Document _doc;

	private View _view;

	private static bool ShouldExportEdges()
	{
		if (!SettingsStorage.Instance.Export.OverrideGlobalSettings)
		{
			return AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEdges;
		}
		return SettingsStorage.Instance.Export.ExportEdges;
	}

	public RevitGltfInstanceNodesList(ExportElement exportElement, GeometryElement geomElement, MEPSystemType system, View view)
	{
		_exportElement = exportElement;
		_geomElement = geomElement;
		_system = system;
		_doc = exportElement.Element.Document;
		_view = view;
	}

	public void AddElement(int elIndex, Transform transform)
	{
		Vector3 vector = new Vector3((float)transform.Origin.X, (float)transform.Origin.Z, (float)(0.0 - transform.Origin.Y));
		vector.X = (float)Math.Round(ExporterUtils.FootToMeter(vector.X), 4, MidpointRounding.AwayFromZero);
		vector.Y = (float)Math.Round(ExporterUtils.FootToMeter(vector.Y), 4, MidpointRounding.AwayFromZero);
		vector.Z = (float)Math.Round(ExporterUtils.FootToMeter(vector.Z), 4, MidpointRounding.AwayFromZero);
		Instances.TryAdd(elIndex, new float[16]
		{
			(float)transform.BasisX.X,
			(float)transform.BasisX.Z,
			0f - (float)transform.BasisX.Y,
			0f,
			(float)transform.BasisZ.X,
			(float)transform.BasisZ.Z,
			0f - (float)transform.BasisZ.Y,
			0f,
			0f - (float)transform.BasisY.X,
			0f - (float)transform.BasisY.Z,
			(float)transform.BasisY.Y,
			0f,
			vector.X,
			vector.Y,
			vector.Z,
			1f
		});
	}

	public void ProcessGeometry(double minSolidVolumeToExport)
	{
		GetGeometryFromSolidAndCurve(_geomElement, minSolidVolumeToExport);
	}

	private void GetGeometryFromSolidAndCurve(GeometryElement geometryElement, double minSolidVolumeToExport)
	{
		foreach (GeometryObject item3 in geometryElement)
		{
			List<Solid> list = new List<Solid>();
			List<Curve> list2 = new List<Curve>();
			List<Mesh> list3 = new List<Mesh>();
			if (item3 is GeometryInstance geometryInstance)
			{
				GetGeometryFromSolidAndCurve(geometryInstance.GetSymbolGeometry(geometryInstance.Transform), minSolidVolumeToExport);
			}
			else if (item3 is Solid solid)
			{
				if (RevitExportSettingsReader.ExportOnlyVisibleGeometry && (solid.Faces.IsEmpty || !VisibleGeometryUtils.IsGeometryObjectGraphicStyleVisible(solid, _doc, _view, _exportElement?.Element)))
				{
					continue;
				}
				if (TryGetSolidVolume(solid, out var volume))
				{
					if (volume > minSolidVolumeToExport)
					{
						list.Add(solid);
					}
				}
				else if (!solid.Faces.IsEmpty)
				{
					list.Add(solid);
				}
			}
			else if (item3 is Curve item)
			{
				if (!IsLightFixtureSourceGeometry(item3))
				{
					list2.Add(item);
				}
			}
			else if (item3 is Mesh item2 && !IsLightFixtureSourceGeometry(item3))
			{
				list3.Add(item2);
			}
			foreach (Solid item4 in list)
			{
				ProcessSolid(item4);
			}
			if (list2.Count > 0)
			{
				GltfPrimitive primitiveForLines = GetPrimitiveForLines(_doc);
				foreach (Curve item5 in list2)
				{
					ProcessCurve(item5, primitiveForLines);
				}
			}
			if (list3.Count <= 0)
			{
				continue;
			}
			GltfPrimitive primitiveForLines2 = GetPrimitiveForLines(_doc);
			foreach (Mesh item6 in list3)
			{
				ProcessMesh(item6, primitiveForLines2);
			}
		}
	}

	private bool IsLightFixtureSourceGeometry(GeometryObject obj)
	{
		ElementId graphicsStyleId = obj.GraphicsStyleId;
		if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId)
		{
			GraphicsStyle obj2 = _doc.GetElement(graphicsStyleId) as GraphicsStyle;
			if (obj2 == null)
			{
				return false;
			}
			return obj2.GraphicsStyleCategory?.Id.IntegerValue == -2001121;
		}
		return false;
	}

	private void ProcessMesh(Mesh mesh, GltfPrimitive forcedPrimitive)
	{
		GltfPrimitive gltfPrimitive = forcedPrimitive;
		if (_system != null)
		{
			gltfPrimitive = GetPrimitiveForMepSystem(_system);
		}
		else if (_doc.GetElement(mesh.MaterialElementId) is Material material)
		{
			if (!material.Color.IsValid)
			{
				System.Drawing.Color color = System.Drawing.Color.FromArgb(0, 180, 180, 180);
				gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color);
			}
			else
			{
				System.Drawing.Color color2 = System.Drawing.Color.FromArgb((int)((double)material.Transparency * 2.55), material.Color.Red, material.Color.Green, material.Color.Blue);
				string text = ExportElement.GenerateId(material, _exportElement.RevitLinkInstance);
				gltfPrimitive = GetPrimitiveForMatId(text, text + "-" + material.Name, color2);
			}
		}
		else
		{
			System.Drawing.Color color3 = System.Drawing.Color.FromArgb(0, 180, 180, 180);
			gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color3);
		}
		if (mesh == null)
		{
			return;
		}
		for (int i = 0; i < mesh.NumTriangles; i++)
		{
			MeshTriangle meshTriangle = mesh.get_Triangle(i);
			int[] array = new int[3];
			for (int j = 0; j < 3; j++)
			{
				XYZ xYZ = meshTriangle.get_Vertex(j);
				Vector3 vector = new Vector3((float)xYZ.X, (float)xYZ.Z, (float)(0.0 - xYZ.Y));
				vector.X = (float)Math.Round(ExporterUtils.FootToMeter(vector.X), 4, MidpointRounding.AwayFromZero);
				vector.Y = (float)Math.Round(ExporterUtils.FootToMeter(vector.Y), 4, MidpointRounding.AwayFromZero);
				vector.Z = (float)Math.Round(ExporterUtils.FootToMeter(vector.Z), 4, MidpointRounding.AwayFromZero);
				UniqElementPoint key = new UniqElementPoint(vector, 1);
				int num = (gltfPrimitive.Coords.ContainsKey(key) ? gltfPrimitive.Coords[key] : (-1));
				if (num == -1 || gltfPrimitive.ElementNums[num] != 1)
				{
					gltfPrimitive.LCoords.Add(vector);
					gltfPrimitive.Coords.Add(key, gltfPrimitive.LCoords.Count - 1);
					gltfPrimitive.ElementNums.Add(1);
					array[j] = gltfPrimitive.LCoords.Count - 1;
				}
				else
				{
					array[j] = num;
				}
			}
			gltfPrimitive.Indices.Add(array[0]);
			gltfPrimitive.Indices.Add(array[1]);
			gltfPrimitive.Indices.Add(array[2]);
		}
	}

	private GltfPrimitive GetPrimitiveForLines(Document doc)
	{
		int indexForLines = GltfMaterialGenerator.GetIndexForLines();
		if (Primitives.ContainsKey(indexForLines))
		{
			return Primitives[indexForLines];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = indexForLines,
			Mode = GltfPrimitiveMode.LINES
		};
		Primitives.TryAdd(indexForLines, gltfPrimitive);
		return gltfPrimitive;
	}

	private GltfPrimitive GetPrimitiveForMepSystem(MEPSystemType system)
	{
		System.Drawing.Color color = (system.LineColor.IsValid ? System.Drawing.Color.FromArgb(0, system.LineColor.Red, system.LineColor.Green, system.LineColor.Blue) : System.Drawing.Color.FromArgb(0, 211, 211, 211));
		int indexForMepSystem = GltfMaterialGenerator.GetIndexForMepSystem(system.Name, color);
		if (Primitives.ContainsKey(indexForMepSystem))
		{
			return Primitives[indexForMepSystem];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = indexForMepSystem,
			Mode = GltfPrimitiveMode.TRIANGLES
		};
		Primitives.TryAdd(indexForMepSystem, gltfPrimitive);
		return gltfPrimitive;
	}

	public GltfPrimitive GetPrimitiveForMatId(string matId, string name, System.Drawing.Color color)
	{
		int num = GltfMaterialGenerator.GetIndexById(matId);
		if (num == -1)
		{
			num = ((matId == null) ? GltfMaterialGenerator.Add(new GltfMaterial(matId, "NoMaterial")
			{
				BaseColor = System.Drawing.Color.FromArgb(90, 180, 180, 180)
			}) : GltfMaterialGenerator.Add(new GltfMaterial(matId, name)
			{
				BaseColor = color
			}));
		}
		if (Primitives.ContainsKey(num))
		{
			return Primitives[num];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = num
		};
		Primitives.TryAdd(num, gltfPrimitive);
		return gltfPrimitive;
	}

	private void ProcessCurve(Curve curve, GltfPrimitive primitive)
	{
		int num = 0;
		IList<XYZ> list = curve.Tessellate();
		Vector3 vector = new Vector3((float)list[0].X, (float)list[0].Z, (float)(0.0 - list[0].Y));
		vector.X = (float)Math.Round(ExporterUtils.FootToMeter(vector.X), 4, MidpointRounding.AwayFromZero);
		vector.Y = (float)Math.Round(ExporterUtils.FootToMeter(vector.Y), 4, MidpointRounding.AwayFromZero);
		vector.Z = (float)Math.Round(ExporterUtils.FootToMeter(vector.Z), 4, MidpointRounding.AwayFromZero);
		UniqElementPoint key = new UniqElementPoint(vector, num);
		int num2 = (primitive.Coords.ContainsKey(key) ? primitive.Coords[key] : (-1));
		if (num2 == -1 || primitive.ElementNums[num2] != num)
		{
			primitive.LCoords.Add(vector);
			primitive.Coords.Add(key, primitive.LCoords.Count - 1);
			primitive.ElementNums.Add(num);
			num2 = primitive.LCoords.Count - 1;
		}
		for (int i = 1; i < list.Count; i++)
		{
			vector = new Vector3((float)list[i].X, (float)list[i].Z, (float)(0.0 - list[i].Y));
			vector.X = (float)Math.Round(ExporterUtils.FootToMeter(vector.X), 4, MidpointRounding.AwayFromZero);
			vector.Y = (float)Math.Round(ExporterUtils.FootToMeter(vector.Y), 4, MidpointRounding.AwayFromZero);
			vector.Z = (float)Math.Round(ExporterUtils.FootToMeter(vector.Z), 4, MidpointRounding.AwayFromZero);
			UniqElementPoint key2 = new UniqElementPoint(vector, num);
			int num3 = (primitive.Coords.ContainsKey(key2) ? primitive.Coords[key2] : (-1));
			if (num3 == -1 || primitive.ElementNums[num3] != num)
			{
				primitive.LCoords.Add(vector);
				primitive.Coords.Add(key2, primitive.LCoords.Count - 1);
				primitive.ElementNums.Add(num);
				num3 = primitive.LCoords.Count - 1;
			}
			primitive.Indices.Add(num2);
			primitive.Indices.Add(num3);
			num2 = num3;
		}
	}

	private static bool TryGetSolidVolume(Solid solid, out double volume)
	{
		try
		{
			volume = Math.Abs(solid.Volume);
			return true;
		}
		catch (Autodesk.Revit.Exceptions.InvalidOperationException)
		{
			volume = 0.0;
			return false;
		}
	}

	private void ProcessSolid(Solid solid, GltfPrimitive forcePrimitive = null)
	{
		Solid solid2 = solid;
		bool flag = TryGetSolidVolume(solid, out var volume);
		int size = solid.Faces.Size;
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		Dictionary<Vector3, int> dictionary = new Dictionary<Vector3, int>();
		if (flag && ((SettingsStorage.Instance.Export.OverrideGlobalSettings && SettingsStorage.Instance.Export.SimplifyComplexGeometry) || (!SettingsStorage.Instance.Export.OverrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.SimplifyComplexGeometry)) && ((((volume < 0.5 && size > 20) || (volume < 5.0 && size > 80) || (volume < 10.0 && size > 150)) && !_exportElement.IsIFCElement) || (volume < 1000.0 && size > 150 && _exportElement.IsIFCElement)))
		{
			solid2 = SolidFromBoundingBox(solid.GetBoundingBox());
		}
		foreach (Face face in solid2.Faces)
		{
			GltfPrimitive gltfPrimitive = forcePrimitive;
			if (gltfPrimitive == null)
			{
				if (_system != null)
				{
					gltfPrimitive = GetPrimitiveForMepSystem(_system);
				}
				else if (_doc.GetElement(face.MaterialElementId) is Material material)
				{
					if (!material.Color.IsValid)
					{
						System.Drawing.Color color = System.Drawing.Color.FromArgb(0, 180, 180, 180);
						gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color);
					}
					else
					{
						System.Drawing.Color color2 = System.Drawing.Color.FromArgb((int)((double)material.Transparency * 2.55), material.Color.Red, material.Color.Green, material.Color.Blue);
						string text = ExportElement.GenerateId(material, _exportElement.RevitLinkInstance);
						gltfPrimitive = GetPrimitiveForMatId(text, text + "-" + material.Name, color2);
					}
				}
				else
				{
					System.Drawing.Color color3 = System.Drawing.Color.FromArgb(0, 180, 180, 180);
					gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color3);
				}
			}
			Mesh mesh = face.Triangulate();
			if (mesh == null)
			{
				continue;
			}
			for (int i = 0; i < mesh.NumTriangles; i++)
			{
				MeshTriangle meshTriangle = mesh.get_Triangle(i);
				int[] array = new int[3];
				int[] array2 = new int[3];
				for (int j = 0; j < 3; j++)
				{
					XYZ xYZ = meshTriangle.get_Vertex(j);
					Vector3 vector = new Vector3((float)xYZ.X, (float)xYZ.Z, (float)(0.0 - xYZ.Y));
					vector.X = (float)Math.Round(ExporterUtils.FootToMeter(vector.X), 4, MidpointRounding.AwayFromZero);
					vector.Y = (float)Math.Round(ExporterUtils.FootToMeter(vector.Y), 4, MidpointRounding.AwayFromZero);
					vector.Z = (float)Math.Round(ExporterUtils.FootToMeter(vector.Z), 4, MidpointRounding.AwayFromZero);
					UniqElementPoint key = new UniqElementPoint(vector, 1);
					int num = (gltfPrimitive.Coords.ContainsKey(key) ? gltfPrimitive.Coords[key] : (-1));
					if (num == -1 || gltfPrimitive.ElementNums[num] != 1)
					{
						gltfPrimitive.LCoords.Add(vector);
						gltfPrimitive.Coords.Add(key, gltfPrimitive.LCoords.Count - 1);
						gltfPrimitive.ElementNums.Add(1);
						array[j] = gltfPrimitive.LCoords.Count - 1;
						if (!dictionary.TryGetValue(vector, out var value))
						{
							value = list.Count;
							list.Add(vector);
							dictionary.Add(vector, value);
						}
						array2[j] = value;
					}
					else
					{
						array[j] = num;
						if (!dictionary.TryGetValue(vector, out var value2))
						{
							value2 = list.Count;
							list.Add(vector);
							dictionary.Add(vector, value2);
						}
						array2[j] = value2;
					}
				}
				list2.Add(array2[0]);
				list2.Add(array2[1]);
				list2.Add(array2[2]);
				new List<int>
				{
					array[0],
					array[1],
					array[2]
				};
				gltfPrimitive.Indices.Add(array[0]);
				gltfPrimitive.Indices.Add(array[1]);
				gltfPrimitive.Indices.Add(array[2]);
			}
		}
		if (ShouldExportEdges())
		{
			generateEdgesGeometry(list, list2);
		}
	}

	private void generateEdgesGeometry(List<Vector3> vertices, List<int> indices)
	{
		float[] array = new float[vertices.Count * 3];
		for (int i = 0; i < vertices.Count; i++)
		{
			array[i * 3] = vertices[i].X;
			array[i * 3 + 1] = vertices[i].Y;
			array[i * 3 + 2] = vertices[i].Z;
		}
		EdgesGeometry edgesGeometry = new EdgesGeometry(array, indices.ToArray());
		System.Drawing.Color color = System.Drawing.Color.FromArgb(0, 0, 0, 0);
		GltfPrimitive primitiveForMatId = GetPrimitiveForMatId("Edges", "Edges", color);
		primitiveForMatId.Mode = GltfPrimitiveMode.LINES;
		int count = primitiveForMatId.LCoords.Count;
		for (int j = 0; j < edgesGeometry.Positions.Count; j += 3)
		{
			primitiveForMatId.LCoords.Add(new Vector3(edgesGeometry.Positions[j], edgesGeometry.Positions[j + 1], edgesGeometry.Positions[j + 2]));
			primitiveForMatId.ElementNums.Add(-1);
		}
		for (int k = 0; k < edgesGeometry.Positions.Count / 3; k++)
		{
			primitiveForMatId.Indices.Add(count + k);
		}
	}

	public Solid SolidFromBoundingBox(BoundingBoxXYZ bbox)
	{
		XYZ xYZ = new XYZ(bbox.Min.X, bbox.Min.Y, bbox.Min.Z);
		XYZ xYZ2 = new XYZ(bbox.Max.X, bbox.Min.Y, bbox.Min.Z);
		XYZ xYZ3 = new XYZ(bbox.Max.X, bbox.Max.Y, bbox.Min.Z);
		XYZ xYZ4 = new XYZ(bbox.Min.X, bbox.Max.Y, bbox.Min.Z);
		if (xYZ.DistanceTo(xYZ2) < 0.00265748031496063)
		{
			xYZ = new XYZ(-0.001328740157480315, bbox.Min.Y, bbox.Min.Z);
			xYZ2 = new XYZ(0.001328740157480315, bbox.Min.Y, bbox.Min.Z);
			xYZ3 = new XYZ(0.001328740157480315, bbox.Max.Y, bbox.Min.Z);
			xYZ4 = new XYZ(-0.001328740157480315, bbox.Max.Y, bbox.Min.Z);
		}
		if (xYZ.DistanceTo(xYZ4) < 0.00265748031496063)
		{
			xYZ = new XYZ(xYZ.X, -0.001328740157480315, bbox.Min.Z);
			xYZ2 = new XYZ(xYZ2.X, -0.001328740157480315, bbox.Min.Z);
			xYZ3 = new XYZ(xYZ3.X, 0.001328740157480315, bbox.Min.Z);
			xYZ4 = new XYZ(xYZ4.X, 0.001328740157480315, bbox.Min.Z);
		}
		Line item = Line.CreateBound(xYZ, xYZ2);
		Line item2 = Line.CreateBound(xYZ2, xYZ3);
		Line item3 = Line.CreateBound(xYZ3, xYZ4);
		Line item4 = Line.CreateBound(xYZ4, xYZ);
		List<Curve> curves = new List<Curve> { item, item2, item3, item4 };
		double extrusionDist = ((bbox.Max.Z - bbox.Min.Z < 0.00265748031496063) ? 0.00265748031496063 : (bbox.Max.Z - bbox.Min.Z));
		CurveLoop item5 = CurveLoop.Create(curves);
		return SolidUtils.CreateTransformed(GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item5 }, XYZ.BasisZ, extrusionDist), bbox.Transform);
	}
}
