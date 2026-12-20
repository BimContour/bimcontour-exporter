using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using BimContour.Export.Domain.Services;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Services;

internal class ElementsCollector
{
	private static bool ShouldExportCameras()
	{
		if (!SettingsStorage.Instance.Export.OverrideGlobalSettings)
		{
			return AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportCameras;
		}
		return SettingsStorage.Instance.Export.ExportCameras;
	}

	public static List<Level> GetLevels(Document doc)
	{
		return new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>().ToList();
	}

	public static List<Grid> GetGridsThatAreNotMultiSegment(Document doc)
	{
		List<int> gridIdsThatAreSegment = new List<int>();
		foreach (MultiSegmentGrid multiSegmentGrid in GetMultiSegmentGrids(doc))
		{
			gridIdsThatAreSegment.AddRange(from id in multiSegmentGrid.GetGridIds()
				select id.IntegerValue);
		}
		return (from Grid grid in new FilteredElementCollector(doc).OfClass(typeof(Grid))
			where !gridIdsThatAreSegment.Contains(grid.Id.IntegerValue)
			select grid).ToList();
	}

	public static List<MultiSegmentGrid> GetMultiSegmentGrids(Document doc)
	{
		return (from MultiSegmentGrid msg in new FilteredElementCollector(doc).OfClass(typeof(MultiSegmentGrid))
			where msg.GetGridIds().Any()
			select msg).ToList();
	}

	public static List<Element> GetMembersRecursive(Document d, Group g, List<Element> r = null)
	{
		if (r == null)
		{
			r = new List<Element>();
		}
		foreach (Element item in g.GetMemberIds().Select(d.GetElement).ToList())
		{
			if (item.GetType() == typeof(Group))
			{
				GetMembersRecursive(d, item as Group, r);
			}
			else
			{
				r.Add(item);
			}
		}
		return r.Where((Element x) => x.Category != null && x.Category.CategoryType == CategoryType.Model).ToList();
	}

	public static IList<Element> GetAllModelElements(Document doc, bool useDefault3dView, List<int> createdDefaultView3DIds, View3D viewOverride = null)
	{
		View3D view3d = viewOverride ?? (useDefault3dView ? MetaModelFactory.DefaultView3D : GetExportView(doc));
		IEnumerable<Element> first = new FilteredElementCollector(doc, view3d.Id).WhereElementIsNotElementType().WhereElementIsViewIndependent().WherePasses(GetFilter())
			.Where((Element x) =>
			{
				Category category = x.Category;
				return category != null && category.CategoryType == CategoryType.Model;
			});
		FilteredElementCollector second = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Rooms);
		FilteredElementCollector second2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_MEPSpaces);
		FilteredElementCollector second3 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_ElectricalCircuit);
		FilteredElementCollector second4 = new FilteredElementCollector(doc).WhereElementIsNotElementType().OfCategory(BuiltInCategory.OST_Levels);
		bool overrideGlobalSettings = SettingsStorage.Instance.Export.OverrideGlobalSettings;
		bool num = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportRooms) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRooms);
		bool flag = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportMepSpaces) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportMepSpaces);
		if (num)
		{
			first = first.Concat(second);
		}
		if (flag)
		{
			first = first.Concat(second2);
		}
		List<Element> list = first.Concat(second4).Concat(second3).ToList();
		if (view3d.Id != MetaModelFactory.DefaultView3D.Id && !IsCreatedDefaultView(view3d, createdDefaultView3DIds) && ShouldExportCameras())
		{
			Element item = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Cameras).FirstOrDefault((Element c) => c.Name == view3d.Name);
			list.Add(item);
		}
		list = ProcessParts(view3d, list, doc);
		return ExcludeCamerasByCreatedView3D(list, createdDefaultView3DIds, doc);
	}

	private static bool IsCreatedDefaultView(View3D view, List<int> createdDefaultView3DIds)
	{
		if (view == null || createdDefaultView3DIds == null || createdDefaultView3DIds.Count == 0)
		{
			return false;
		}
		int integerValue = view.Id.IntegerValue;
		return createdDefaultView3DIds.Contains(integerValue);
	}

	private static List<Element> ExcludeCamerasByCreatedView3D(IEnumerable<Element> elements, List<int> createdDefaultView3DIds, Document doc)
	{
		if (createdDefaultView3DIds == null || createdDefaultView3DIds.Count == 0)
		{
			return elements.ToList();
		}
		HashSet<string> createdDefaultViewNames = createdDefaultView3DIds.Select((int id) => doc.GetElement(new ElementId(id)).Name).ToHashSet();
		return elements.Where((Element e) =>
		{
			Category category = e.Category;
			return category == null || category.Id.IntegerValue != -2000500 || !createdDefaultViewNames.Contains(e.Name);
		}).ToList();
	}

	private static List<Element> ProcessParts(View3D view3d, List<Element> elements, Document doc)
	{
		bool flag = elements.Any((Element el) => el is Part);
		IEnumerable<Part> enumerable = elements.OfType<Part>();
		List<ElementId> finishPartIds = new List<ElementId>();
		if (flag)
		{
			foreach (Part item in enumerable)
			{
				if (PartUtils.GetAssociatedPartMaker(item.Document, item.Id) == null)
				{
					finishPartIds.Add(item.Id);
				}
			}
		}
		List<ElementId> first = (from p in enumerable
			select p.Id into id
			where !finishPartIds.Contains(id)
			select id).ToList();
		bool flag2 = ((Element)view3d).get_Parameter(BuiltInParameter.VIEW_PARTS_VISIBILITY).AsInteger() == 0;
		List<ElementId> second = new List<ElementId>();
		if (flag2)
		{
			second = GetPartHostIds(doc, elements);
		}
		HashSet<ElementId> idsToExclude = new HashSet<ElementId>(first.Concat(second));
		return elements.Where((Element el) => !idsToExclude.Contains(el.Id)).ToList();
	}

	private static List<ElementId> GetPartHostIds(Document doc, List<Element> elements)
	{
		List<Element> list = elements.Where((Element el) => !(el is Part)).ToList();
		List<ElementId> list2 = new List<ElementId>();
		ElementClassFilter filter = new ElementClassFilter(typeof(Part));
		foreach (Element item in list)
		{
			if (!(item is PartMaker) && !(item is Level) && !(item is FamilyInstance) && item.GetDependentElements(filter).Count > 0)
			{
				list2.Add(item.Id);
			}
		}
		return list2;
	}

	public static BasePoint GetBaseProjectPoint(Document doc)
	{
		return new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_ProjectBasePoint).Cast<BasePoint>().First();
	}

	public static IList<ExportElement> GetAllLinkModelElements(Document doc, IViewExporter exporter, bool useDefaultView3d, List<int> createdDefaultView3DIds, View3D explicitView = null)
	{
		LinkElementsExportContext linkElementsExportContext = new LinkElementsExportContext();
		View3D view3D;
		if (explicitView != null)
		{
			new CustomExporter(doc, linkElementsExportContext).Export(explicitView);
			view3D = explicitView;
		}
		else
		{
			exporter.ExportView(doc, linkElementsExportContext, SettingsStorage.Instance.Export.BatchExportViewName, useDefaultView3d, createdDefaultView3DIds);
			view3D = exporter.GetExportView(doc, SettingsStorage.Instance.Export.BatchExportViewName, useDefaultView3d, createdDefaultView3DIds) as View3D;
		}
		Dictionary<string, List<Element>> elements = linkElementsExportContext.Elements;
		List<RevitLinkInstance> list = new FilteredElementCollector(doc).WhereElementIsNotElementType().WherePasses(new ElementClassFilter(typeof(RevitLinkInstance))).Cast<RevitLinkInstance>()
			.ToList();
		BoundingBoxXYZ sectionBox = view3D.GetSectionBox();
		new BoundingBoxIntersectsFilter(new Outline(sectionBox.Min, sectionBox.Max));
		List<ExportElement> exportElements = new List<ExportElement>();
		foreach (RevitLinkInstance link in list)
		{
			Document linkDocument = link.GetLinkDocument();
			if (linkDocument != null)
			{
				List<Element> source = new List<Element>();
				if (elements.TryGetValue(linkDocument.PathName, out var value))
				{
					source = value;
				}
				List<ElementId> list2 = source.Select((Element x) => x.Id).ToList();
				List<Element> list3 = new List<Element>();
				if (list2.Any())
				{
					list3.AddRange(new FilteredElementCollector(linkDocument, list2).WhereElementIsNotElementType().WherePasses(GetFilter()).ToList());
				}
				bool overrideGlobalSettings = SettingsStorage.Instance.Export.OverrideGlobalSettings;
				bool num = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportRooms) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRooms);
				bool flag = (overrideGlobalSettings && SettingsStorage.Instance.Export.ExportMepSpaces) || (!overrideGlobalSettings && AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportMepSpaces);
				if (num)
				{
					IList<Element> collection = new FilteredElementCollector(linkDocument).WhereElementIsNotElementType().WherePasses(new ElementCategoryFilter(BuiltInCategory.OST_Rooms)).ToElements();
					list3.AddRange(collection);
				}
				if (flag)
				{
					IList<Element> collection2 = new FilteredElementCollector(linkDocument).WhereElementIsNotElementType().WherePasses(new ElementCategoryFilter(BuiltInCategory.OST_MEPSpaces)).ToElements();
					list3.AddRange(collection2);
				}
				list3 = ProcessParts(view3D, list3, linkDocument);
				list3.ForEach((Element x) =>
				{
					exportElements.Add(new ExportElement(x, link));
				});
			}
		}
		return exportElements;
	}

	public static View3D GetExportView(Document doc)
	{
		View3D view3D = doc.ActiveView as View3D;
		if (view3D == null)
		{
			view3D = GetExport3DView(doc);
		}
		if (view3D == null)
		{
			view3D = MetaModelFactory.DefaultView3D;
		}
		return view3D;
	}

	private static View3D GetExport3DView(Document doc)
	{
		return new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D x) => x.Name == SettingsStorage.Instance.Export.BatchExportViewName && !x.IsTemplate);
	}

	public static View3D CreateDefault3DView(Document doc)
	{
		return View3D.CreateIsometric(doc, new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.ThreeDimensional)?.Id);
	}

	public static ElementFilter GetFilter()
	{
		List<BuiltInCategory> list = new List<BuiltInCategory>
		{
			BuiltInCategory.OST_PipeCurvesCenterLine,
			BuiltInCategory.OST_CenterLines,
			BuiltInCategory.OST_CableTrayCenterLine,
			BuiltInCategory.OST_FlexDuctCurvesCenterLine
		};
		if (!ShouldExportCameras())
		{
			list.Add(BuiltInCategory.OST_Cameras);
		}
		List<Type> list2 = new List<Type>
		{
			typeof(CurtainGridLine),
			typeof(AreaReinforcement),
			typeof(PathReinforcement)
		};
		if (!(SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportRevitLinks : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRevitLinks))
		{
			list2.Add(typeof(RevitLinkInstance));
		}
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(list, inverted: true);
		ElementMulticlassFilter filter2 = new ElementMulticlassFilter(list2, inverted: true);
		LogicalAndFilter filter3 = new LogicalAndFilter(filter, filter2);
		// SteelProxyElement lives in the optional RevitAPISteel assembly. Resolve it at
		// runtime so builds and non-steel models do not require a hard reference to it.
		List<Type> list3 = new List<Type> { typeof(StructuralConnectionHandler) };
		Type steelProxyType = Type.GetType("Autodesk.Revit.DB.Steel.SteelProxyElement, RevitAPISteel");
		if (steelProxyType != null)
		{
			list3.Add(steelProxyType);
		}
		ElementMulticlassFilter filter4 = new ElementMulticlassFilter(list3, inverted: true);
		return new LogicalOrFilter(filter3, filter4);
	}
}
