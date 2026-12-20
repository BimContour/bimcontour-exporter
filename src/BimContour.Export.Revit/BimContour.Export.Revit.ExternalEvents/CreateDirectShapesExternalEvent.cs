using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.ViewModels.ImportCollisions;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

internal class CreateDirectShapesExternalEvent : SyncGenericExternalEventHandler<List<(Element, Color, RevitLinkInstance)>, bool>
{
	public override string GetName()
	{
		return "CreateDirectShapesExternalEvent";
	}

	protected override bool Handle(UIApplication app, List<(Element, Color, RevitLinkInstance)> elementsWithColors)
	{
		Document document = app.ActiveUIDocument.Document;
		FillPatternElement solidFillPattern = GetSolidFillPattern(document);
		Category category = Category.GetCategory(document, BuiltInCategory.OST_GenericModel);
		List<ElementId> list = new List<ElementId>();
		using (Transaction transaction = new Transaction(document, "Create DirectShape"))
		{
			transaction.Start();
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			if (solidFillPattern != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(solidFillPattern.Id);
			}
			foreach (var (element, surfaceForegroundPatternColor, revitLinkInstance) in elementsWithColors)
			{
				if (element == null || !element.IsValidObject)
				{
					continue;
				}
				List<GeometryObject> list2 = GetAllGeometry(element, document);
				if (revitLinkInstance != null)
				{
					Transform transform = revitLinkInstance.GetTransform();
					list2 = TransformGeometry(list2, transform);
				}
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(surfaceForegroundPatternColor);
				if (list2.Any())
				{
					DirectShape directShape = DirectShape.CreateElement(document, category.Id);
					directShape.SetShape(list2);
					document.ActiveView.SetElementOverrides(directShape.Id, overrideGraphicSettings);
					list.Add(directShape.Id);
					Entity entity = new Entity(CreateSchema());
					entity.Set("AppGuid", MatrixResultViewModel._bimcontourAppGuid);
					entity.Set("ParentElementId", element.Id);
					string value = "";
					string value2 = "";
					if (revitLinkInstance != null)
					{
						value = ((Element)revitLinkInstance).get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString();
						value2 = ((Element)revitLinkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString();
					}
					entity.Set("LinkTypeName", value);
					entity.Set("PersonalLinkInstanceName", value2);
					entity.Set("IsDirectShapeForLinkInstance", revitLinkInstance != null);
					entity.Set("DocumentTitle", element.Document.Title);
					directShape.SetEntity(entity);
				}
				else
				{
					MessageBox.Show(string.Format("{0} {1}", LocalizationManager.Instance.Localize("EmptyGeometryError") as string, element.Id));
				}
			}
			transaction.Commit();
		}
		if (list.Any())
		{
			app.ActiveUIDocument.Selection.SetElementIds(list);
		}
		return true;
	}

	private List<GeometryObject> TransformGeometry(List<GeometryObject> geometryObjects, Transform transform)
	{
		List<GeometryObject> list = new List<GeometryObject>();
		GeometryObject item = default;
		foreach (GeometryObject geometryObject in geometryObjects)
		{
			if (!(geometryObject is Solid solid))
			{
				if (geometryObject is Curve curve)
				{
					item = curve.CreateTransformed(transform);
				}
				else
				{
					_003Cb33d8b98_002D123c_002D4a90_002D9edd_002Dbf5f73ce8a4f_003E_003CPrivateImplementationDetails_003E.ThrowInvalidOperationException();
				}
			}
			else
			{
				item = SolidUtils.CreateTransformed(solid, transform);
			}
			list.Add(item);
		}
		return list;
	}

	private List<GeometryObject> GetAllGeometry(Element element, Document currentDocument)
	{
		List<GeometryObject> list = new List<GeometryObject>();
		Options options = new Options
		{
			DetailLevel = currentDocument.ActiveView.DetailLevel
		};
		options.ComputeReferences = true;
		options.IncludeNonVisibleObjects = false;
		GeometryElement geometryElement = element.get_Geometry(options);
		if (geometryElement != null)
		{
			foreach (GeometryObject item in geometryElement)
			{
				ProcessGeometryObject(item, list);
			}
		}
		return list;
	}

	private void ProcessGeometryObject(GeometryObject geomObj, List<GeometryObject> geometryObjects)
	{
		if (!(geomObj is Solid solid))
		{
			if (!(geomObj is Mesh item))
			{
				if (geomObj is GeometryInstance geometryInstance)
				{
					{
						foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
						{
							ProcessGeometryObject(item2, geometryObjects);
						}
						return;
					}
				}
				if (!(geomObj is GeometryElement geometryElement))
				{
					return;
				}
				{
					foreach (GeometryObject item3 in geometryElement)
					{
						ProcessGeometryObject(item3, geometryObjects);
					}
					return;
				}
			}
			geometryObjects.Add(item);
		}
		else if (solid.Volume > 0.0)
		{
			geometryObjects.Add(solid);
		}
	}

	private FillPatternElement GetSolidFillPattern(Document doc)
	{
		return new FilteredElementCollector(doc).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fpe) => fpe.GetFillPattern().IsSolidFill);
	}

	private static Schema CreateSchema()
	{
		Schema schema = Schema.Lookup(MatrixResultViewModel._schemaGuid);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(MatrixResultViewModel._schemaGuid);
			schemaBuilder.SetSchemaName("BimContourCoreAppData");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.AddSimpleField("AppGuid", typeof(Guid));
			schemaBuilder.AddSimpleField("ParentElementId", typeof(ElementId));
			schemaBuilder.AddSimpleField("LinkTypeName", typeof(string));
			schemaBuilder.AddSimpleField("PersonalLinkInstanceName", typeof(string));
			schemaBuilder.AddSimpleField("IsDirectShapeForLinkInstance", typeof(bool));
			schemaBuilder.AddSimpleField("DocumentTitle", typeof(string));
			schema = schemaBuilder.Finish();
		}
		return schema;
	}
}
