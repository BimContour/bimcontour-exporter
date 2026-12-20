using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Domain.Metadata;
using BimContour.Export.Domain.Services;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Services;

internal class MetaModelFactory : IMetaModelFactory
{
	private readonly Document _doc;

	private readonly UIDocument _uiDoc;

	private readonly View3D _explicitExportView3D;

	private readonly bool _useGeneratedDefaultView3D;

	private IViewExporter _viewExporter;

	private MetaModelSettings _metaModelSetting;

	public List<int> _createdDefaultView3DIds = new List<int>();

	public static View3D DefaultView3D { get; set; }

	public MetaModelFactory(Document doc, UIDocument uiDoc = null, MetaModelSettings metaModelInfo = null, View3D explicitExportView3D = null, bool useGeneratedDefaultView3D = false)
	{
		_doc = doc;
		_uiDoc = uiDoc;
		_explicitExportView3D = explicitExportView3D;
		_useGeneratedDefaultView3D = useGeneratedDefaultView3D;
		_metaModelSetting = metaModelInfo;
		LoadCommonLib();
		if (explicitExportView3D != null)
		{
			DefaultView3D = explicitExportView3D;
			return;
		}
		DefaultView3D = ElementsCollector.CreateDefault3DView(doc);
		_createdDefaultView3DIds.Add(DefaultView3D.Id.IntegerValue);
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), _doc.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "ViewExporter" && f.IsClass)) is IViewExporter viewExporter)
		{
			_viewExporter = viewExporter;
		}
	}

	public void FetchMetamodelData(MetaModel metaModel)
	{
		if (_doc.IsFamilyDocument)
		{
			throw new Exception("Документ не подходит для экспорта");
		}
		metaModel.Name = DocTitle.Get(_doc);
		metaModel.ModelPath = Path.Combine(Path.GetDirectoryName(_doc.PathName), metaModel.Name);
		if (_doc.IsWorkshared)
		{
			try
			{
				metaModel.ModelId = _doc.WorksharingCentralGUID;
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		if (_doc.IsModelInCloud)
		{
			ModelPath cloudModelPath = _doc.GetCloudModelPath();
			metaModel.ModelId = cloudModelPath.GetModelGUID();
			metaModel.ModelPath = cloudModelPath.CentralServerPath;
		}
		metaModel.Sw = "RVT";
		metaModel.Date = DateTime.Now.ToUniversalTime();
		metaModel.ExternalModelId = ((_metaModelSetting == null) ? Guid.Empty : _metaModelSetting.ExternalModelId);
		metaModel.ExternalVersionId = ((_metaModelSetting == null) ? Guid.Empty : _metaModelSetting.ExternalVersionId);
		metaModel.Desc = ((_metaModelSetting == null) ? LocalizationManager.Instance.Localize("ModelElementsData").ToString() : _metaModelSetting.Description);
	}

	public void FetchLevelsData(List<MetaModelLevel> levels)
	{
		IEnumerable<Level> source = new FilteredElementCollector(_doc).OfClass(typeof(Level)).ToElements().Cast<Level>();
		levels.AddRange(source.Select((Level x) =>
		{
			XYZ xYZ = x.Document.ActiveProjectLocation.GetTotalTransform().Inverse.OfPoint(new XYZ());
			double elevation = Math.Round(ExporterUtils.FootToMeter(x.Elevation + xYZ.Z), 4, MidpointRounding.AwayFromZero);
			return new MetaModelLevel(x.Name, elevation);
		}));
	}

	public IList<object> FetchElementsGuids()
	{
		ICollection<ElementId> collection2;
		if (_uiDoc == null)
		{
			ICollection<ElementId> collection = new List<ElementId>();
			collection2 = collection;
		}
		else
		{
			collection2 = _uiDoc.Selection.GetElementIds();
		}
		ICollection<ElementId> collection3 = collection2;
		bool useDefault3dView = _explicitExportView3D != null || _useGeneratedDefaultView3D;
		List<Element> list = ElementsCollector.GetAllModelElements(_doc, useDefault3dView, _createdDefaultView3DIds).ToList();
		if (collection3.Count == 1)
		{
			list = new List<Element> { _doc.GetElement(collection3.First()) };
			if (list.FirstOrDefault() is Group g)
			{
				list = ElementsCollector.GetMembersRecursive(_doc, g, list);
			}
		}
		else if (collection3.Count > 1)
		{
			list = (from x in collection3
				select _doc.GetElement(x) into z
				where z != null
				select z).ToList();
			List<Element> collection4 = list.Where((Element x) => x is Group).ToList().SelectMany((Element x) =>
			{
				List<Element> list3 = new List<Element>();
				ElementsCollector.GetMembersRecursive(_doc, x as Group, list3);
				return list3;
			})
				.ToList();
			list.AddRange(collection4);
		}
		list.Add(_doc.ProjectInformation);
		List<ExportElement> list2 = list.Select((Element x) => new ExportElement(x)).ToList();
		if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportRevitLinks : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRevitLinks)
		{
			View3D explicitView = _explicitExportView3D ?? (_useGeneratedDefaultView3D ? DefaultView3D : null);
			list2.AddRange(ElementsCollector.GetAllLinkModelElements(_doc, _viewExporter, useDefaultView3d: false, _createdDefaultView3DIds, explicitView));
		}
		return list2.OrderBy((ExportElement x) => x.Element is HostObject).Reverse().Cast<object>()
			.ToList();
	}

	public int GetTotalElementsCount()
	{
		List<int> list = _createdDefaultView3DIds;
		View3D view3D = null;
		if (_explicitExportView3D != null)
		{
			view3D = ElementsCollector.CreateDefault3DView(_doc);
			list = new List<int>(_createdDefaultView3DIds);
			list.Add(view3D.Id.IntegerValue);
		}
		int count = ElementsCollector.GetAllModelElements(_doc, useDefault3dView: true, list, view3D).ToList().Count;
		count++;
		if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportRevitLinks : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportRevitLinks)
		{
			View3D explicitView = view3D ?? (_useGeneratedDefaultView3D ? DefaultView3D : null);
			count += ElementsCollector.GetAllLinkModelElements(_doc, _viewExporter, useDefaultView3d: true, list, explicitView).Count();
		}
		return count;
	}
}
