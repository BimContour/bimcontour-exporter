using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Electrical;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Structure;
using BimContour.Export.Domain.GeometryData;
using BimContour.Export.Domain.Metadata;
using BimContour.Export.Domain.Services;
using BimContour.Export.Domain.Units;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Gltf;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.Grids;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Services;

public class GeometryFactory : GltfFactory, IGeometryFactory
{
	private static readonly int CameraCategoryId = -2000500;

	private static readonly int LevelCategoryId = -2000240;

	private bool _exportEdges;

	private double _minSolidVolumeToExport;

	private bool _exportOnlyVisibleGeometry;

	private bool _exportMepHighDetail;

	private IUnitConverter _unitConverter;

	private readonly Document _doc;

	private readonly View _view;

	private readonly ViewDetailLevel _detailLevel;

	private Dictionary<int, GeometryElementData> _geometryElementDatas;

	public GeometryFactory(Document doc)
	{
		_doc = doc;
		_view = doc.ActiveView as View3D;
		if (_view == null)
		{
			_view = GetExport3DView(_doc);
		}
		if (_view == null)
		{
			_view = CreateDefault3DView(_doc);
		}
		_detailLevel = ResolveDetailLevel(doc);
		InitializeAfterViewResolved();
	}

	public GeometryFactory(Document doc, View3D exportView3D)
	{
		_doc = doc;
		_view = exportView3D;
		_detailLevel = exportView3D.DetailLevel;
		InitializeAfterViewResolved();
	}

	private static ViewDetailLevel ResolveDetailLevel(Document doc)
	{
		View3D export3DView = GetExport3DView(doc);
		if (export3DView != null)
		{
			return export3DView.DetailLevel;
		}
		if (doc.ActiveView is View3D view3D)
		{
			return view3D.DetailLevel;
		}
		return ViewDetailLevel.Medium;
	}

	private Options CreateViewGeometryOptions()
	{
		return new Options
		{
			View = _view
		};
	}

	private Options CreateElementGeometryOptions(Element element)
	{
		if (!_exportMepHighDetail || !MepViewGeometryHelper.UsesMepViewGeometry(element))
		{
			return new Options
			{
				DetailLevel = _detailLevel
			};
		}
		return CreateViewGeometryOptions();
	}

	private void InitializeAfterViewResolved()
	{
		LoadCommonLib();
		double value = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.MinSolidVolumeToExport : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.MinSolidVolumeToExport);
		_minSolidVolumeToExport = _unitConverter.ConvertToInternalUnits(value, BimContourExportDisplayUnitType.CubicMeters);
		_exportOnlyVisibleGeometry = RevitExportSettingsReader.ExportOnlyVisibleGeometry;
		_exportEdges = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportEdges : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEdges);
		_exportMepHighDetail = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportMepHighDetail : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportMepHighDetail);
		_geometryElementDatas = new Dictionary<int, GeometryElementData>();
		GC.Collect();
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), _doc.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "UnitConverter" && f.IsClass)) is IUnitConverter unitConverter)
		{
			_unitConverter = unitConverter;
		}
	}

	public IDictionary<int, GeometryElementData> FinishAndGetGeometryData(IList<object> elements)
	{
		Dictionary<string, int> els = new Dictionary<string, int>();
		for (int i = 0; i < elements.Count; i++)
		{
			if (elements[i] is ExportElement exportElement)
			{
				els.Add(exportElement.Id, i);
			}
		}
		foreach (KeyValuePair<int, GeometryElementData> geometryElementData in _geometryElementDatas)
		{
			geometryElementData.Value.SubElements = (from x in geometryElementData.Value.GetSubElementGuids()
				where els.ContainsKey(x)
				select els[x]).ToArray();
			int[] subElements = geometryElementData.Value.SubElements;
			foreach (int key in subElements)
			{
				if (_geometryElementDatas.ContainsKey(key))
				{
					_geometryElementDatas[key].Parent = geometryElementData.Key;
				}
			}
		}
		return _geometryElementDatas;
	}

	public void ExtractGeometryFromFile(IList<object> objects)
	{
		throw new NotImplementedException();
	}

	public void FetchElementGeometry(object el, int elIndex)
	{
		if (!(el is ExportElement { Element: var element } exportElement))
		{
			return;
		}
		GeometryElementData geometryElementData = new GeometryElementData();
		FetchBoundingBoxData(exportElement, geometryElementData);
		FetchSubElementsData(exportElement, geometryElementData);
		bool overrideGlobalSettings = SettingsStorage.Instance.Export.OverrideGlobalSettings;
		bool flag = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportCurveRebar) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportCurveRebar);
		bool flag2 = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportSolidRebar) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportSolidRebar);
		if (element is Rebar rebar)
		{
			if (flag2)
			{
				GeometryElement fullGeometryForView = rebar.GetFullGeometryForView(_view);
				GltfNode.CoordinatesBegin = GltfCoords.Count;
				GltfNode.TriIndsBegin = GltfIndices.Count;
				ProcessElementGeometry(exportElement, elIndex, fullGeometryForView, geometryElementData);
			}
		}
		else if (element is RebarInSystem rebarInSystem)
		{
			if (flag)
			{
				List<Curve> list = new List<Curve>();
				foreach (Curve centerlineCurf in rebarInSystem.GetCenterlineCurves(adjustForSelfIntersection: true, suppressHooks: true, suppressBendRadius: true))
				{
					for (int i = 0; i < rebarInSystem.NumberOfBarPositions; i++)
					{
						Transform barPositionTransform = rebarInSystem.GetBarPositionTransform(i);
						Curve curve = centerlineCurf.CreateTransformed(barPositionTransform);
						if (exportElement.IsLinkElement)
						{
							Transform transform = exportElement.RevitLinkInstance.GetTransform();
							Curve item = curve.CreateTransformed(transform);
							list.Add(item);
						}
						else
						{
							list.Add(curve);
						}
					}
				}
				GltfNode.CoordinatesBegin = GltfCoords.Count;
				GltfNode.TriIndsBegin = GltfIndices.Count;
				ProcessElementGeometry(elIndex, list);
			}
		}
		else if (element is ElectricalSystem electricalSystem)
		{
			IList<XYZ> circuitPath = electricalSystem.GetCircuitPath();
			List<Curve> list2 = new List<Curve>();
			if (circuitPath != null)
			{
				for (int j = 0; j < circuitPath.Count - 1; j++)
				{
					XYZ xYZ = circuitPath[j];
					XYZ xYZ2 = circuitPath[j + 1];
					if (!(xYZ.DistanceTo(xYZ2) < _doc.Application.ShortCurveTolerance))
					{
						Line line = Line.CreateBound(xYZ, xYZ2);
						if (exportElement.IsLinkElement)
						{
							Transform transform2 = exportElement.RevitLinkInstance.GetTransform();
							Curve item2 = line.CreateTransformed(transform2);
							list2.Add(item2);
						}
						else
						{
							list2.Add(line);
						}
					}
				}
			}
			GltfNode.CoordinatesBegin = GltfCoords.Count;
			GltfNode.TriIndsBegin = GltfIndices.Count;
			ProcessElementGeometry(elIndex, list2);
		}
		else if (element.GetType().FullName == "Autodesk.Revit.DB.Steel.SteelProxyElement" || element is StructuralConnectionHandler)
		{
			GeometryElement fullGeometryForView = element.get_Geometry(new Options
			{
				View = _view
			});
			GltfNode.CoordinatesBegin = GltfCoords.Count;
			GltfNode.TriIndsBegin = GltfIndices.Count;
			ProcessElementGeometry(exportElement, elIndex, fullGeometryForView, geometryElementData);
		}
		else if (element is FamilyInstance familyInstance)
		{
			if ((long)familyInstance.Category.Id.IntegerValue == -2009000 && !flag2)
			{
				return;
			}
			GeometryElement fullGeometryForView = element.get_Geometry(CreateElementGeometryOptions(element));
			ProcessElementGeometry(exportElement, elIndex, fullGeometryForView, geometryElementData);
		}
		else
		{
			GeometryElement fullGeometryForView = element.get_Geometry(CreateElementGeometryOptions(element));
			GltfNode.CoordinatesBegin = GltfCoords.Count;
			GltfNode.TriIndsBegin = GltfIndices.Count;
			ProcessElementGeometry(exportElement, elIndex, fullGeometryForView, geometryElementData);
		}
		FetchSlopeCurves(exportElement, elIndex);
		_geometryElementDatas.Add(elIndex, geometryElementData);
	}

	private void FetchSubElementsData(ExportElement expElement, GeometryElementData geomData)
	{
		Element element = expElement.Element;
		Document doc = expElement.Document;
		if (element is Wall { CurtainGrid: not null } wall)
		{
			ICollection<ElementId> panelIds = wall.CurtainGrid.GetPanelIds();
			ICollection<ElementId> mullionIds = wall.CurtainGrid.GetMullionIds();
			geomData.AddSubElementsGuids(panelIds.Select((ElementId x) => ExportElement.GenerateId(doc.GetElement(x), expElement.RevitLinkInstance)));
			geomData.AddSubElementsGuids(mullionIds.Select((ElementId x) => ExportElement.GenerateId(doc.GetElement(x), expElement.RevitLinkInstance)));
		}
		else if (element is FamilyInstance fi)
		{
			ProcessSubComponentsRecursive(doc, fi, expElement.RevitLinkInstance, geomData);
		}
		else if (element is MultistoryStairs)
		{
			ElementMulticlassFilter filter = new ElementMulticlassFilter(new List<Type>
			{
				typeof(Railing),
				typeof(Stairs),
				typeof(TopRail),
				typeof(HandRail)
			});
			List<string> guids = (from id in element.GetDependentElements(filter)
				select ExportElement.GenerateId(doc.GetElement(id), expElement.RevitLinkInstance)).ToList();
			geomData.AddSubElementsGuids(guids);
		}
	}

	private void ProcessSubComponentsRecursive(Document doc, FamilyInstance fi, RevitLinkInstance revitLinkInstance, GeometryElementData geomData)
	{
		foreach (ElementId subComponentId in fi.GetSubComponentIds())
		{
			Element element = doc.GetElement(subComponentId);
			if (element != null)
			{
				string text = ExportElement.GenerateId(element, revitLinkInstance);
				geomData.AddSubElementsGuids(new string[1] { text });
				if (element is FamilyInstance fi2)
				{
					ProcessSubComponentsRecursive(doc, fi2, revitLinkInstance, geomData);
				}
			}
		}
	}

	public void FetchInstancesGeometry()
	{
		foreach (KeyValuePair<InstanceGeomId, GltfInstanceNodesList> instanceNode in InstanceNodes)
		{
			if (instanceNode.Value is RevitGltfInstanceNodesList revitGltfInstanceNodesList)
			{
				revitGltfInstanceNodesList.ProcessGeometry(_minSolidVolumeToExport);
			}
		}
	}

	private void FetchBoundingBoxData(ExportElement exportElement, GeometryElementData geometryElementData)
	{
		Element element = exportElement.Element;
		BoundingBoxXYZ boundingBoxXYZ;
		if (element.Category != null && (element.Category.Id.IntegerValue == CameraCategoryId || element.Category.Id.IntegerValue == LevelCategoryId))
		{
			boundingBoxXYZ = null;
		}
		else if (element is ElectricalSystem electricalSystem)
		{
			IList<XYZ> circuitPath = electricalSystem.GetCircuitPath();
			if (circuitPath != null && circuitPath.Count != 0)
			{
				boundingBoxXYZ = new BoundingBoxXYZ();
				boundingBoxXYZ.Min = new XYZ(circuitPath.Select((XYZ p) => p.X).Min(), circuitPath.Select((XYZ p) => p.Y).Min(), circuitPath.Select((XYZ p) => p.Z).Min());
				boundingBoxXYZ.Max = new XYZ(circuitPath.Select((XYZ p) => p.X).Max(), circuitPath.Select((XYZ p) => p.Y).Max(), circuitPath.Select((XYZ p) => p.Z).Max());
			}
			else
			{
				boundingBoxXYZ = null;
			}
		}
		else
		{
			boundingBoxXYZ = element.get_BoundingBox(_view);
		}
		if (boundingBoxXYZ != null)
		{
			if (exportElement.IsLinkElement)
			{
				Transform transform = exportElement.RevitLinkInstance.GetTransform();
				boundingBoxXYZ = TransformBoundingBox(boundingBoxXYZ, transform);
			}
			Vector3[] source = new Vector3[8]
			{
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z), _doc),
				GeometryUtils.ConvertVertexToSharedCoordinates(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z), _doc)
			};
			Vector3 vector = new Vector3(source.Min((Vector3 p) => p.X), source.Min((Vector3 p) => p.Y), source.Min((Vector3 p) => p.Z));
			Vector3 vector2 = new Vector3(source.Max((Vector3 p) => p.X), source.Max((Vector3 p) => p.Y), source.Max((Vector3 p) => p.Z));
			geometryElementData.BoundingBox = new double[6] { vector.X, vector.Y, vector.Z, vector2.X, vector2.Y, vector2.Z };
		}
		else
		{
			geometryElementData.BoundingBox = null;
		}
	}

	public static BoundingBoxXYZ TransformBoundingBox(BoundingBoxXYZ box, Transform transform)
	{
		XYZ min = box.Min;
		XYZ max = box.Max;
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		double[] array = new double[2] { min.X, max.X };
		foreach (double x in array)
		{
			double[] array2 = new double[2] { min.Y, max.Y };
			foreach (double y in array2)
			{
				double[] array3 = new double[2] { min.Z, max.Z };
				foreach (double z in array3)
				{
					XYZ xYZ = transform.OfPoint(new XYZ(x, y, z));
					num = Math.Min(num, xYZ.X);
					num2 = Math.Min(num2, xYZ.Y);
					num3 = Math.Min(num3, xYZ.Z);
					num4 = Math.Max(num4, xYZ.X);
					num5 = Math.Max(num5, xYZ.Y);
					num6 = Math.Max(num6, xYZ.Z);
				}
			}
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num, num2, num3),
			Max = new XYZ(num4, num5, num6)
		};
	}

	private GltfPrimitive GetPrimitiveForMepSystem(MEPSystemType system)
	{
		int indexForMepSystem = GltfMaterialGenerator.GetIndexForMepSystem(system.Name, System.Drawing.Color.FromArgb(0, system.LineColor.Red, system.LineColor.Green, system.LineColor.Blue));
		if (GltfNode.Primitives.ContainsKey(indexForMepSystem))
		{
			return GltfNode.Primitives[indexForMepSystem];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = indexForMepSystem,
			Mode = GltfPrimitiveMode.TRIANGLES
		};
		GltfNode.Primitives.TryAdd(indexForMepSystem, gltfPrimitive);
		return gltfPrimitive;
	}

	private GltfPrimitive GetPrimitiveForLines(Document doc)
	{
		int indexForLines = GltfMaterialGenerator.GetIndexForLines();
		if (GltfNode.Primitives.ContainsKey(indexForLines))
		{
			return GltfNode.Primitives[indexForLines];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = indexForLines,
			Mode = GltfPrimitiveMode.LINES
		};
		GltfNode.Primitives.TryAdd(indexForLines, gltfPrimitive);
		return gltfPrimitive;
	}

	private bool ProcessElementGeometry(ExportElement exportElement, int elIndex, GeometryElement geo, GeometryElementData geometryElementData)
	{
		if (geo == null)
		{
			return false;
		}
		Element element = exportElement.Element;
		Parameter parameter = element.get_Parameter(BuiltInParameter.RBS_DUCT_SYSTEM_TYPE_PARAM);
		if (parameter == null)
		{
			parameter = element.get_Parameter(BuiltInParameter.RBS_PIPING_SYSTEM_TYPE_PARAM);
		}
		GltfPrimitive gltfPrimitive = null;
		MEPSystemType mEPSystemType = null;
		if (parameter != null)
		{
			mEPSystemType = _doc.GetElement(parameter.AsElementId()) as MEPSystemType;
			if (mEPSystemType != null && mEPSystemType.LineColor.IsValid)
			{
				gltfPrimitive = GetPrimitiveForMepSystem(mEPSystemType);
			}
		}
		List<Solid> list = new List<Solid>();
		List<Curve> list2 = new List<Curve>();
		List<Mesh> list3 = new List<Mesh>();
		List<PolyLine> list4 = new List<PolyLine>();
		foreach (GeometryObject item4 in geo)
		{
			if (item4 is GeometryInstance geometryInstance)
			{
				if (!(element is FamilyInstance familyInstance))
				{
					ProcessElementGeometry(exportElement, elIndex, geometryInstance.GetSymbolGeometry(geometryInstance.Transform), geometryElementData);
					continue;
				}
				GeometryElement symbolGeometry = geometryInstance.SymbolGeometry;
				if (!(symbolGeometry == null))
				{
					int hashCode = symbolGeometry.GetHashCode();
					InstanceGeomId key = new InstanceGeomId(hashCode, mEPSystemType?.Id.IntegerValue ?? 0);
					if (!InstanceNodes.ContainsKey(key))
					{
						InstanceNodes.Add(key, new RevitGltfInstanceNodesList(exportElement, symbolGeometry, mEPSystemType, _view));
					}
					Transform inverse = _doc.ActiveProjectLocation.GetTotalTransform().Inverse;
					Transform totalTransform = familyInstance.GetTotalTransform();
					Transform transform = (exportElement.IsLinkElement ? exportElement.RevitLinkInstance.GetTotalTransform() : Transform.Identity);
					inverse.Origin = new XYZ();
					Transform transform2 = inverse.Multiply(transform.Multiply(totalTransform));
					if (InstanceNodes[key] is RevitGltfInstanceNodesList revitGltfInstanceNodesList)
					{
						revitGltfInstanceNodesList.AddElement(elIndex, transform2);
					}
				}
			}
			else if (item4 is Solid solid)
			{
				try
				{
					if ((!(element is Room room) || IsValidRoom(room)) && (!(element is Space space) || IsValidSpace(space)) && (!_exportOnlyVisibleGeometry || (solid.Volume != 0.0 && !solid.Faces.IsEmpty && VisibleGeometryUtils.IsGeometryObjectGraphicStyleVisible(solid, _doc, _view, element))) && (solid.Volume > _minSolidVolumeToExport || (solid.Volume == 0.0 && !solid.Faces.IsEmpty && element is FootPrintRoof)))
					{
						if (exportElement.IsLinkElement)
						{
							Transform transform3 = exportElement.RevitLinkInstance.GetTransform();
							Solid item = SolidUtils.CreateTransformed(solid, transform3);
							list.Add(item);
						}
						else
						{
							list.Add(solid);
						}
					}
				}
				catch
				{
				}
			}
			else if (item4 is Curve curve)
			{
				if (!IsLightFixtureSourceGeometry(item4))
				{
					if (exportElement.IsLinkElement)
					{
						Transform transform4 = exportElement.RevitLinkInstance.GetTransform();
						Curve item2 = curve.CreateTransformed(transform4);
						list2.Add(item2);
					}
					else
					{
						list2.Add(curve);
					}
				}
			}
			else if (item4 is Mesh mesh)
			{
				if (!IsLightFixtureSourceGeometry(item4))
				{
					if (exportElement.IsLinkElement)
					{
						Transform transform5 = exportElement.RevitLinkInstance.GetTransform();
						Mesh item3 = mesh.get_Transformed(transform5);
						list3.Add(item3);
					}
					else
					{
						list3.Add(mesh);
					}
				}
			}
			else if (item4 is PolyLine polyLine)
			{
				if (exportElement.IsLinkElement)
				{
					Transform transform6 = exportElement.RevitLinkInstance.GetTransform();
					PolyLine transformed = polyLine.GetTransformed(transform6);
					list4.Add(transformed);
				}
				else
				{
					list4.Add(polyLine);
				}
			}
		}
		if (list.Count == 0 && list2.Count == 0 && list3.Count == 0 && list4.Count == 0)
		{
			return false;
		}
		foreach (Solid item5 in list)
		{
			ProcessSolid(elIndex, item5, gltfPrimitive, exportElement, geometryElementData);
		}
		foreach (Mesh item6 in list3)
		{
			ProcessMesh(elIndex, item6, gltfPrimitive, exportElement, geometryElementData);
		}
		if (list2.Count > 0)
		{
			gltfPrimitive = GetPrimitiveForLines(_doc);
			foreach (Curve item7 in list2)
			{
				ProcessCurve(elIndex, item7, gltfPrimitive);
			}
		}
		if (list4.Count > 0)
		{
			gltfPrimitive = GetPrimitiveForLines(_doc);
			foreach (PolyLine item8 in list4)
			{
				ProcessPolyLine(elIndex, item8, gltfPrimitive);
			}
		}
		return true;
	}

	private bool IsValidRoom(Room room)
	{
		IList<IList<BoundarySegment>> boundarySegments = room.GetBoundarySegments(new SpatialElementBoundaryOptions());
		if ((boundarySegments == null || boundarySegments.Count != 0) && room.Location is LocationPoint)
		{
			return room.Area != 0.0;
		}
		return false;
	}

	private bool IsValidSpace(Space space)
	{
		IList<IList<BoundarySegment>> boundarySegments = space.GetBoundarySegments(new SpatialElementBoundaryOptions());
		if ((boundarySegments == null || boundarySegments.Count != 0) && space.Location is LocationPoint)
		{
			return space.Area != 0.0;
		}
		return false;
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

	private void ProcessPolyLine(int elIndex, PolyLine polyline, GltfPrimitive primitive)
	{
		IList<XYZ> coordinates = polyline.GetCoordinates();
		Vector3 vector = GeometryUtils.ConvertVertexToSharedCoordinates(coordinates[0], _doc);
		UniqElementPoint key = new UniqElementPoint(vector, elIndex);
		int num = (primitive.Coords.ContainsKey(key) ? primitive.Coords[key] : (-1));
		if (num == -1 || primitive.ElementNums[num] != elIndex)
		{
			primitive.LCoords.Add(vector);
			primitive.Coords.Add(key, primitive.LCoords.Count - 1);
			primitive.ElementNums.Add(elIndex);
			num = primitive.LCoords.Count - 1;
		}
		for (int i = 1; i < coordinates.Count; i++)
		{
			vector = GeometryUtils.ConvertVertexToSharedCoordinates(coordinates[i], _doc);
			UniqElementPoint key2 = new UniqElementPoint(vector, elIndex);
			int num2 = (primitive.Coords.ContainsKey(key2) ? primitive.Coords[key2] : (-1));
			if (num2 == -1 || primitive.ElementNums[num2] != elIndex)
			{
				primitive.LCoords.Add(vector);
				primitive.Coords.Add(key2, primitive.LCoords.Count - 1);
				primitive.ElementNums.Add(elIndex);
				num2 = primitive.LCoords.Count - 1;
			}
			primitive.Indices.Add(num);
			primitive.Indices.Add(num2);
			num = num2;
		}
	}

	private void ProcessMesh(int elIndex, Mesh mesh, GltfPrimitive forcedPrimitive, ExportElement exportElement, GeometryElementData geometryElementData)
	{
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		string key = "";
		GltfPrimitive gltfPrimitive = forcedPrimitive;
		if (gltfPrimitive == null)
		{
			if (exportElement.Document.GetElement(mesh.MaterialElementId) is Material material)
			{
				key = material.Name;
				System.Drawing.Color color = System.Drawing.Color.FromArgb((int)((double)material.Transparency * 2.55), material.Color.Red, material.Color.Green, material.Color.Blue);
				string text = ExportElement.GenerateId(material, exportElement.RevitLinkInstance);
				gltfPrimitive = GetPrimitiveForMatId(text, text + "-" + material.Name, color);
			}
			else
			{
				System.Drawing.Color color2 = System.Drawing.Color.FromArgb(0, 180, 180, 180);
				Element element = exportElement.Element;
				if ((element is Room || element is Space) ? true : false)
				{
					color2 = System.Drawing.Color.FromArgb(200, color2);
					gltfPrimitive = GetPrimitiveForMatId("room-material", "RoomMaterial", color2);
				}
				else
				{
					gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color2);
				}
			}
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
				Vector3 vector = GeometryUtils.ConvertVertexToSharedCoordinates(meshTriangle.get_Vertex(j), _doc);
				UniqElementPoint key2 = new UniqElementPoint(vector, elIndex);
				int num = (gltfPrimitive.Coords.ContainsKey(key2) ? gltfPrimitive.Coords[key2] : (-1));
				if (num == -1 || gltfPrimitive.ElementNums[num] != elIndex)
				{
					gltfPrimitive.LCoords.Add(vector);
					gltfPrimitive.Coords.Add(key2, gltfPrimitive.LCoords.Count - 1);
					gltfPrimitive.ElementNums.Add(elIndex);
					array[j] = gltfPrimitive.LCoords.Count - 1;
				}
				else
				{
					array[j] = num;
				}
			}
			List<int> list = new List<int>
			{
				array[0],
				array[1],
				array[2]
			};
			gltfPrimitive.Indices.Add(array[0]);
			gltfPrimitive.Indices.Add(array[1]);
			gltfPrimitive.Indices.Add(array[2]);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, list);
			}
			else
			{
				dictionary[key].AddRange(list);
			}
		}
		geometryElementData.Buffers = dictionary;
	}

	private bool ProcessElementGeometry(int elIndex, List<Curve> curves)
	{
		if (curves.Count > 0)
		{
			GltfPrimitive primitiveForLines = GetPrimitiveForLines(_doc);
			foreach (Curve curf in curves)
			{
				ProcessCurve(elIndex, curf, primitiveForLines);
			}
		}
		return true;
	}

	private void ProcessCurve(int elIndex, Curve curve, GltfPrimitive primitive)
	{
		if (curve.Length < _doc.Application.ShortCurveTolerance)
		{
			return;
		}
		IList<XYZ> list = curve.Tessellate();
		Vector3 vector = GeometryUtils.ConvertVertexToSharedCoordinates(list[0], _doc);
		UniqElementPoint key = new UniqElementPoint(vector, elIndex);
		int num = (primitive.Coords.ContainsKey(key) ? primitive.Coords[key] : (-1));
		if (num == -1 || primitive.ElementNums[num] != elIndex)
		{
			primitive.LCoords.Add(vector);
			primitive.Coords.Add(key, primitive.LCoords.Count - 1);
			primitive.ElementNums.Add(elIndex);
			num = primitive.LCoords.Count - 1;
		}
		for (int i = 1; i < list.Count; i++)
		{
			vector = GeometryUtils.ConvertVertexToSharedCoordinates(list[i], _doc);
			UniqElementPoint key2 = new UniqElementPoint(vector, elIndex);
			int num2 = (primitive.Coords.ContainsKey(key2) ? primitive.Coords[key2] : (-1));
			if (num2 == -1 || primitive.ElementNums[num2] != elIndex)
			{
				primitive.LCoords.Add(vector);
				primitive.Coords.Add(key2, primitive.LCoords.Count - 1);
				primitive.ElementNums.Add(elIndex);
				num2 = primitive.LCoords.Count - 1;
			}
			primitive.Indices.Add(num);
			primitive.Indices.Add(num2);
			num = num2;
		}
	}

	private void ProcessSolid(int elIndex, Solid solid, GltfPrimitive forcePrimitive, ExportElement expElement, GeometryElementData geometryElementData)
	{
		Solid solid2 = solid;
		int size = solid.Faces.Size;
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		double volume = solid.Volume;
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		Dictionary<Vector3, int> dictionary2 = new Dictionary<Vector3, int>();
		if (((SettingsStorage.Instance.Export.OverrideGlobalSettings && SettingsStorage.Instance.Export.SimplifyComplexGeometry) || (!SettingsStorage.Instance.Export.OverrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.SimplifyComplexGeometry)) && ((volume < 0.5 && size > 20) || (volume < 5.0 && size > 80) || (volume < 10.0 && size > 150)))
		{
			BoundingBoxXYZ boundingBox = solid.GetBoundingBox();
			double volumeBB = GetVolumeBB(boundingBox);
			if (1.5 * volume > volumeBB)
			{
				solid2 = SolidFromBoundingBox(boundingBox);
			}
		}
		foreach (Face face in solid2.Faces)
		{
			string key = "";
			GltfPrimitive gltfPrimitive = forcePrimitive;
			if (gltfPrimitive == null)
			{
				if (expElement.Document.GetElement(face.MaterialElementId) is Material material)
				{
					key = material.Name;
					System.Drawing.Color color = System.Drawing.Color.FromArgb((int)((double)material.Transparency * 2.55), material.Color.Red, material.Color.Green, material.Color.Blue);
					string text = ExportElement.GenerateId(material, expElement.RevitLinkInstance);
					gltfPrimitive = GetPrimitiveForMatId(text, text + "-" + material.Name, color);
				}
				else
				{
					System.Drawing.Color color2 = System.Drawing.Color.FromArgb(0, 180, 180, 180);
					Element element = expElement.Element;
					if ((element is Room || element is Space) ? true : false)
					{
						color2 = System.Drawing.Color.FromArgb(200, color2);
						gltfPrimitive = GetPrimitiveForMatId("room-material", "RoomMaterial", color2);
					}
					else
					{
						gltfPrimitive = GetPrimitiveForMatId("no-material", "NoMaterial", color2);
					}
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
					Vector3 vector = GeometryUtils.ConvertVertexToSharedCoordinates(meshTriangle.get_Vertex(j), _doc);
					UniqElementPoint key2 = new UniqElementPoint(vector, elIndex);
					int num = (gltfPrimitive.Coords.ContainsKey(key2) ? gltfPrimitive.Coords[key2] : (-1));
					if (num == -1 || gltfPrimitive.ElementNums[num] != elIndex)
					{
						gltfPrimitive.LCoords.Add(vector);
						gltfPrimitive.Coords.Add(key2, gltfPrimitive.LCoords.Count - 1);
						gltfPrimitive.ElementNums.Add(elIndex);
						array[j] = gltfPrimitive.LCoords.Count - 1;
						if (!dictionary2.TryGetValue(vector, out var value))
						{
							value = list.Count;
							list.Add(vector);
							dictionary2.Add(vector, value);
						}
						array2[j] = value;
					}
					else
					{
						array[j] = num;
						if (!dictionary2.TryGetValue(vector, out var value2))
						{
							value2 = list.Count;
							list.Add(vector);
							dictionary2.Add(vector, value2);
						}
						array2[j] = value2;
					}
				}
				list2.Add(array2[0]);
				list2.Add(array2[1]);
				list2.Add(array2[2]);
				List<int> list3 = new List<int>
				{
					array[0],
					array[1],
					array[2]
				};
				gltfPrimitive.Indices.Add(array[0]);
				gltfPrimitive.Indices.Add(array[1]);
				gltfPrimitive.Indices.Add(array[2]);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, list3);
				}
				else
				{
					dictionary[key].AddRange(list3);
				}
			}
		}
		if (_exportEdges)
		{
			generateEdgesGeometry(list, list2, elIndex);
		}
		geometryElementData.Buffers = dictionary;
	}

	private void generateEdgesGeometry(List<Vector3> vertices, List<int> indices, int elIndex)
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
			primitiveForMatId.ElementNums.Add(elIndex);
		}
		for (int k = 0; k < edgesGeometry.Positions.Count / 3; k++)
		{
			primitiveForMatId.Indices.Add(count + k);
		}
	}

	private double GetVolumeBB(BoundingBoxXYZ bb)
	{
		double num = bb.Max.X - bb.Min.X;
		double num2 = bb.Max.Y - bb.Min.Y;
		double num3 = bb.Max.Z - bb.Min.Z;
		return num * num2 * num3;
	}

	public Solid SolidFromBoundingBox(BoundingBoxXYZ bbox)
	{
		double shortCurveTolerance = _doc.Application.ShortCurveTolerance;
		XYZ xYZ = new XYZ(bbox.Min.X, bbox.Min.Y, bbox.Min.Z);
		XYZ xYZ2 = new XYZ(bbox.Max.X, bbox.Min.Y, bbox.Min.Z);
		XYZ xYZ3 = new XYZ(bbox.Max.X, bbox.Max.Y, bbox.Min.Z);
		XYZ xYZ4 = new XYZ(bbox.Min.X, bbox.Max.Y, bbox.Min.Z);
		if (xYZ.DistanceTo(xYZ2) <= shortCurveTolerance)
		{
			xYZ = new XYZ((0.0 - shortCurveTolerance) * 1.01 / 2.0, bbox.Min.Y, bbox.Min.Z);
			xYZ2 = new XYZ(shortCurveTolerance * 1.01 / 2.0, bbox.Min.Y, bbox.Min.Z);
			xYZ3 = new XYZ(shortCurveTolerance * 1.01 / 2.0, bbox.Max.Y, bbox.Min.Z);
			xYZ4 = new XYZ((0.0 - shortCurveTolerance) * 1.01 / 2.0, bbox.Max.Y, bbox.Min.Z);
		}
		if (xYZ.DistanceTo(xYZ4) <= shortCurveTolerance)
		{
			xYZ = new XYZ(xYZ.X, (0.0 - shortCurveTolerance) * 1.01 / 2.0, bbox.Min.Z);
			xYZ2 = new XYZ(xYZ2.X, (0.0 - shortCurveTolerance) * 1.01 / 2.0, bbox.Min.Z);
			xYZ3 = new XYZ(xYZ3.X, shortCurveTolerance * 1.01 / 2.0, bbox.Min.Z);
			xYZ4 = new XYZ(xYZ4.X, shortCurveTolerance * 1.01 / 2.0, bbox.Min.Z);
		}
		Line item = Line.CreateBound(xYZ, xYZ2);
		Line item2 = Line.CreateBound(xYZ2, xYZ3);
		Line item3 = Line.CreateBound(xYZ3, xYZ4);
		Line item4 = Line.CreateBound(xYZ4, xYZ);
		List<Curve> curves = new List<Curve> { item, item2, item3, item4 };
		double extrusionDist = ((bbox.Max.Z - bbox.Min.Z <= shortCurveTolerance) ? (shortCurveTolerance * 1.01) : (bbox.Max.Z - bbox.Min.Z));
		CurveLoop item5 = CurveLoop.Create(curves);
		return SolidUtils.CreateTransformed(GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item5 }, XYZ.BasisZ, extrusionDist), bbox.Transform);
	}

	private static View3D GetExport3DView(Document doc)
	{
		return new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D x) => x.Name == SettingsStorage.Instance.Export.BatchExportViewName && !x.IsTemplate);
	}

	private static View3D CreateDefault3DView(Document doc)
	{
		return View3D.CreateIsometric(doc, new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.ThreeDimensional)?.Id);
	}

	private void FetchSlopeCurves(ExportElement exportElement, int elIndex)
	{
		Element element = exportElement.Element;
		List<Curve> list = SlopeRoofHelper.GetSlopeCurves(new Options
		{
			DetailLevel = _detailLevel
		}, element);
		if (exportElement.IsLinkElement)
		{
			Transform transform = exportElement.RevitLinkInstance.GetTransform();
			list = list.Select((Curve curve) => curve.CreateTransformed(transform)).ToList();
		}
		GltfPrimitive primitiveForLines = GetPrimitiveForLines(_doc);
		foreach (Curve item in list)
		{
			ProcessCurve(elIndex, item, primitiveForLines);
		}
	}

	private List<MetaModelLevel> FetchLevels()
	{
		return ElementsCollector.GetLevels(_doc).Select((Level level) =>
		{
			XYZ xYZ = level.Document.ActiveProjectLocation.GetTotalTransform().Inverse.OfPoint(new XYZ());
			double elevation = Math.Round(ExporterUtils.FootToMeter(level.Elevation), 4, MidpointRounding.AwayFromZero);
			double absoluteElevation = Math.Round(ExporterUtils.FootToMeter(level.Elevation + xYZ.Z), 4, MidpointRounding.AwayFromZero);
			return new MetaModelLevel(level.Name, elevation, absoluteElevation);
		}).ToList();
	}

	public GeomDataModel GetGeometryData(IList<object> elements)
	{
		List<GeometryElementData> elementDatas = (from x in FinishAndGetGeometryData(elements)
			select x.Value).ToList();
		List<MetaModelLevel> levels = FetchLevels();
		List<BimContour.Export.Revit.Models.Grids.Grid> grids = GridHelper.GetGrids(_doc);
		List<MetaModelGrid> list = new List<MetaModelGrid>();
		list.AddRange(grids.Select((BimContour.Export.Revit.Models.Grids.Grid x) => GridHelper.ConvertToMetaModelGrid(x, _doc)));
		if ((SettingsStorage.Instance.Export.ExportRevitLinks && SettingsStorage.Instance.Export.ExportRevitLinks) || (!SettingsStorage.Instance.Export.OverrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRevitLinks))
		{
			foreach (RevitLinkInstance item in (from RevitLinkInstance link in new FilteredElementCollector(_doc).WhereElementIsNotElementType().WherePasses(new ElementClassFilter(typeof(RevitLinkInstance)))
				where link.GetLinkDocument() != null
				select link).ToList())
			{
				foreach (BimContour.Export.Revit.Models.Grids.Grid linkGrid in GridHelper.GetGrids(item.GetLinkDocument(), item.GetTransform()))
				{
					if (list.FirstOrDefault((MetaModelGrid g) => g.Equals(linkGrid)) == null)
					{
						list.Add(GridHelper.ConvertToMetaModelGrid(linkGrid, _doc));
					}
				}
			}
		}
		XYZ point = new XYZ(0.0, 0.0, 0.0);
		ProjectPosition projectPosition = _doc.ActiveProjectLocation.GetProjectPosition(point);
		double[] origin = GeometryUtils.ConvertOriginToSharedCoordinates(new XYZ(projectPosition.EastWest, projectPosition.NorthSouth, projectPosition.Elevation));
		double angle = projectPosition.Angle;
		return new GeomDataModel(list, levels, elementDatas, origin, (float)angle);
	}
}
