using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using BimContour.Export.Domain.Services;
using BimContour.Export.Domain.Units;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Utils;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Services;

public class MetadataFactory : IMetadataFactory
{
	private readonly Document _doc;

	private readonly View _exportView;

	private IUnitConverter _unitConverter;

	private readonly List<Regex> _regexs = new List<Regex>();

	private FilteredElementCollector _roomCollector;

	public Dictionary<ElementId, List<Element>> WallsWithRooms = new Dictionary<ElementId, List<Element>>();

	public Dictionary<Element, List<Curve>> RoomBoundaries = new Dictionary<Element, List<Curve>>();

	private const string WORKSET_PARAM_NAME_ENG = "Workset";

	private const string WORKSET_PARAM_NAME_RUS = "Рабочий набор";

	public Dictionary<int, CashedElement> CashedElements { get; set; } = new Dictionary<int, CashedElement>();

	public IStorage StorageElements { get; }

	public IConcurrentStorage ConcurrentStorage { get; }

	public int ParameterCount { get; set; }

	public MetadataFactory(Document doc, View exportView = null)
	{
		StorageElements = new RevitStorageElements();
		_doc = doc;
		_exportView = exportView ?? doc.ActiveView;
		CashedElements.Clear();
		if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.UseExportParamRules : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.UseExportParamsRules)
		{
			SetExportParameterRules();
		}
		LoadCommonLib();
		GetRoomsAndWalls(doc);
	}

	private void SetExportParameterRules()
	{
		List<string> input = new List<string>();
		AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportParamsRules?.ForEach((string x) =>
		{
			input.Add(x);
		});
		if (input.Count != 0)
		{
			(from x in input
				select x.Replace("*", ".*").Replace("?", ".") into x
				select x.Insert(0, "^") into x
				select x.Insert(x.Length, "$")).ToList().ForEach((string x) =>
			{
				_regexs.Add(new Regex(x));
			});
		}
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), _doc.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "UnitConverter" && f.IsClass)) is IUnitConverter unitConverter)
		{
			_unitConverter = unitConverter;
		}
	}

	public void FetchGeneralElementMetadata(object el, JsonTextWriter writer, bool isRef)
	{
		if (!(el is ExportElement exportElement))
		{
			return;
		}
		if (isRef)
		{
			writer.WritePropertyName("IsRef");
			writer.WriteValue(value: true);
			if (exportElement.Element.Location is LocationPoint || exportElement.Element.Location is LocationCurve)
			{
				writer.WritePropertyName("IsModelRef");
				writer.WriteValue(value: true);
			}
		}
		writer.WritePropertyName("Id");
		writer.WriteValue(exportElement.Element.Id.IntegerValue);
		writer.WritePropertyName("Guid");
		writer.WriteValue(Guid.NewGuid());
		writer.WritePropertyName("ElementGuid");
		writer.WriteValue(ExporterUtils.StringToGuid(exportElement.Element.UniqueId));
		if (exportElement.IsLinkElement)
		{
			writer.WritePropertyName("LinkGuid");
			writer.WriteValue(ExporterUtils.StringToGuid(exportElement.RevitLinkInstance.UniqueId));
			writer.WritePropertyName("LinkName");
			writer.WriteValue(GetLinkName(exportElement));
		}
		writer.WritePropertyName("Name");
		writer.WriteValue(exportElement.Element.Name);
		writer.WritePropertyName("Type");
		Element element = exportElement.Document.GetElement(exportElement.Element.GetTypeId());
		writer.WriteValue((element != null) ? element.Name : "Все");
		writer.WritePropertyName("Category");
		writer.WriteValue((exportElement.Element.Category != null) ? exportElement.Element.Category.Name : "");
		writer.WritePropertyName("File");
		writer.WriteValue(DocTitle.Get(exportElement.Element.Document));
	}

	public void FetchInnerElementMetadata(object el, JsonTextWriter writer, int idx = -1, bool isRef = false)
	{
		if (el is ExportElement exportElement && exportElement.Element.Id.IntegerValue != -1)
		{
			WriteElementParsBlock2(writer, "Element", exportElement, isRef);
		}
	}

	internal static void WriteProp(JsonTextWriter writer, string name, object value)
	{
		if (value == null)
		{
			return;
		}
		writer.WritePropertyName(name);
		bool result;
		if (value is bool)
		{
			result = (bool)value;
		}
		else if (!bool.TryParse(value.ToString(), out result))
		{
			int result2;
			if (value is int)
			{
				result2 = (int)value;
			}
			else if (!int.TryParse(value.ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result2))
			{
				goto IL_007b;
			}
			if (result2.ToString().Length == value.ToString().Length)
			{
				writer.WriteValue(result2);
				return;
			}
			goto IL_007b;
		}
		writer.WriteValue(result);
		return;
		IL_007b:
		double result3;
		if (value is double)
		{
			result3 = (double)value;
		}
		else if (!double.TryParse(value.ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result3) || result3.ToString().Length != value.ToString().Length)
		{
			float result4;
			if (value is float)
			{
				result4 = (float)value;
			}
			else if (!float.TryParse(value.ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result4) || result4.ToString().Length != value.ToString().Length)
			{
				writer.WriteValue(value.ToString());
				return;
			}
			if (double.IsNaN(result4) || double.IsInfinity(result4))
			{
				writer.WriteValue(0);
			}
			else
			{
				writer.WriteValue(result4);
			}
			return;
		}
		if (double.IsNaN(result3) || double.IsInfinity(result3))
		{
			writer.WriteValue(0);
		}
		else
		{
			writer.WriteValue(result3);
		}
	}

	internal void WriteProp(JsonTextWriter writer, ExportElement expElement, Parameter parameter, int level)
	{
		object internalParameterValue = GetInternalParameterValue(parameter);
		bool flag = IsParameterReallyHasValue(parameter, internalParameterValue);
		bool flag2 = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportEmptyParameters : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEmptyParameters);
		if (!flag && !flag2)
		{
			return;
		}
		string name = parameter.Definition.Name;
		if (!IsExportParameter(name))
		{
			return;
		}
		object obj = (flag ? internalParameterValue : "");
		if (name == "Рабочий набор" || name == "Workset")
		{
			WriteProp(writer, name, parameter.AsValueString());
			ParameterCount++;
		}
		else if (parameter.StorageType == StorageType.Integer)
		{
			WriteProp(writer, name, obj);
			ParameterCount++;
		}
		else if (parameter.StorageType == StorageType.ElementId)
		{
			if (!(parameter.Definition is InternalDefinition internalDefinition) || internalDefinition.BuiltInParameter == BuiltInParameter.ELEM_FAMILY_AND_TYPE_PARAM || internalDefinition.BuiltInParameter == BuiltInParameter.ELEM_FAMILY_PARAM || internalDefinition.BuiltInParameter == BuiltInParameter.SYMBOL_ID_PARAM)
			{
				return;
			}
			Element element = expElement.Document.GetElement(parameter.AsElementId());
			if (!StorageElements.End)
			{
				if (element is Material || level < 1)
				{
					WriteParameterParsBlock(writer, expElement, parameter);
				}
			}
			else if (element != null)
			{
				string id = ExportElement.GenerateId(element, expElement.RevitLinkInstance);
				if (StorageElements.Contains(id) && (element is Material || level < 1))
				{
					WriteParameterParsBlock(writer, expElement, parameter);
				}
			}
		}
		else if (parameter.StorageType == StorageType.Double)
		{
			object value = obj;
			if (!_unitConverter.CheckUnitType(parameter.Definition, BimContourExportUnitType.Number) && obj is double)
			{
				value = (float)_unitConverter.ConvertFromInternalUnits(parameter);
			}
			WriteProp(writer, name, value);
			ParameterCount++;
		}
		else if (parameter.StorageType == StorageType.String)
		{
			WriteProp(writer, name, obj);
			ParameterCount++;
		}
		else
		{
			obj = parameter.AsValueString();
			WriteProp(writer, name, obj);
			ParameterCount++;
		}
	}

	private void WriteParameterParsBlock(JsonTextWriter writer, ExportElement expElement, Parameter parameter)
	{
		if (parameter.StorageType != StorageType.ElementId)
		{
			return;
		}
		ElementId elementId = parameter.AsElementId();
		int integerValue = elementId.IntegerValue;
		bool flag = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportEmptyParameters : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEmptyParameters);
		if (integerValue == -1 && !flag)
		{
			return;
		}
		string name = parameter.Definition.Name;
		if (integerValue == -1)
		{
			WriteProp(writer, name, "");
			ParameterCount++;
			return;
		}
		Element element = expElement.Document.GetElement(elementId);
		if (element == null)
		{
			return;
		}
		ParameterCount++;
		StringBuilder stringBuilder = new StringBuilder();
		using StringWriter textWriter = new StringWriter(stringBuilder);
		using JsonTextWriter writer2 = new JsonTextWriter(textWriter);
		string id = ExportElement.GenerateId(element, expElement.RevitLinkInstance);
		if (StorageElements.Contains(id))
		{
			int? index = StorageElements.GetIndex(id);
			if (index.HasValue)
			{
				WriteProp(writer2, "RefIdx", index);
			}
		}
		else
		{
			int num = StorageElements.AddRefElement(id, new ExportElement(element, expElement.RevitLinkInstance));
			WriteProp(writer2, "RefIdx", num);
		}
		writer.WritePropertyName(name);
		writer.WriteStartObject();
		writer.WriteRaw(stringBuilder.ToString());
		writer.WriteEndObject();
	}

	private void WriteElementParsBlock2(JsonTextWriter writer, string blockName, ExportElement expElement, bool isRef = false)
	{
		if (expElement.Element.Id.IntegerValue == -1 || expElement == null)
		{
			return;
		}
		Element element = expElement.Element;
		StringBuilder stringBuilder = new StringBuilder();
		using StringWriter textWriter = new StringWriter(stringBuilder);
		using JsonTextWriter writer2 = new JsonTextWriter(textWriter);
		WriteProp(writer2, "Name", element.Name);
		WriteProp(writer2, "Id", element.Id.IntegerValue);
		if (element.Category != null)
		{
			WriteProp(writer2, "Category", element.Category.Name);
		}
		if (element.GetTypeId() != null)
		{
			WriteProp(writer2, "Type", expElement.Document.GetElement(element.GetTypeId())?.Name);
		}
		if (!isRef && element.Document?.Title != null)
		{
			WriteProp(writer2, "File", DocTitle.Get(element.Document));
		}
		FetchParametersData(expElement, writer2);
		FetchMaterialsData(expElement, writer2);
		FetchLayersData(expElement.Element, writer2);
		FetchPaintsData(expElement.Element, writer2);
		FetchLevelsData(expElement.Element, writer2);
		FetchBoundingBoxData(expElement.Element, writer2);
		FetchLinkData(expElement, writer2);
		writer.WritePropertyName(blockName);
		writer.WriteStartObject();
		writer.WriteRaw(stringBuilder.ToString());
		writer.WriteEndObject();
	}

	private void FetchPaintsData(Element el, JsonTextWriter writer)
	{
		ICollection<ElementId> materialIds = el.GetMaterialIds(returnPaintMaterials: true);
		if (materialIds.Count <= 0)
		{
			return;
		}
		writer.WriteRaw(",");
		writer.WritePropertyName("Paints");
		writer.WriteStartObject();
		int num = 0;
		foreach (ElementId item in materialIds)
		{
			if (!(item == ElementId.InvalidElementId) && el.Document.GetElement(item) is Material material)
			{
				float num2 = (float)_unitConverter.ConvertFromInternalUnits(el.GetMaterialArea(item, usePaintMaterial: true), BimContourExportDisplayUnitType.SquareMeters);
				writer.WritePropertyName(num.ToString());
				writer.WriteStartObject();
				WriteProp(writer, "Name", material.Name);
				if (float.IsNaN(num2) || float.IsInfinity(num2))
				{
					WriteProp(writer, "Area", 0);
				}
				else
				{
					WriteProp(writer, "Area", num2);
				}
				writer.WriteEndObject();
				num++;
			}
		}
		writer.WriteEndObject();
	}

	private void FetchParametersData(ExportElement expElement, JsonTextWriter writer, int level = 0)
	{
		Element element = expElement.Element;
		IEnumerable<Parameter> distinctParameterByName = GetDistinctParameterByName(element.Parameters.Cast<Parameter>());
		if (distinctParameterByName.Any())
		{
			writer.WritePropertyName("Pars");
			writer.WriteStartObject();
			distinctParameterByName.ToList().ForEach((Parameter x) =>
			{
				WriteProp(writer, expElement, x, level);
			});
			if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportElementsRoomBelonging : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportElementsRoomBelonging)
			{
				FetchRoomBelonging(expElement, writer);
			}
			if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportEnclosingStructureRoomBelonging : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEnclosingStructureRoomBelonging)
			{
				FetchStructureRoomBelonging(expElement, writer);
			}
			if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportFamilyInstanceRoomBelonging : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportFamilyInstanceRoomBelonging)
			{
				FetchRoomBelongingFamilyInstance(expElement, writer);
			}
			writer.WriteEndObject();
		}
	}

	private Parameter GetParameter(IEnumerable<Parameter> parameters)
	{
		if (parameters.Count() == 1)
		{
			return parameters.First();
		}
		Func<Parameter, bool> isSystem = (Parameter x) => x.Id.IntegerValue < 0;
		Func<Parameter, bool> isShared = (Parameter x) => x.IsShared;
		Func<Parameter, bool> predicate = (Parameter x) => !isSystem(x) && !isShared(x);
		if (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.SystemParametersExportFirst : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.SystemParametersExportFirst)
		{
			return FilterParameters(parameters, isSystem) ?? (from param in parameters.Where(isShared)
				orderby param.GUID
				select param).FirstOrDefault() ?? (from param in parameters.Where(predicate)
				orderby param.Id.IntegerValue
				select param).First();
		}
		return (from param in parameters.Where(isShared)
			orderby param.GUID
			select param).FirstOrDefault() ?? (from param in parameters.Where(predicate)
			orderby param.Id.IntegerValue
			select param).FirstOrDefault() ?? FilterParameters(parameters, isSystem);
	}

	private Parameter FilterParameters(IEnumerable<Parameter> parameters, Func<Parameter, bool> predicate)
	{
		IOrderedEnumerable<Parameter> source = from param in parameters.Where(predicate)
			orderby param.Id.IntegerValue
			select param;
		return source.FirstOrDefault((Parameter param) => param.StorageType == StorageType.ElementId && !IsParameterReallyHasValue(param, GetInternalParameterValue(param))) ?? source.FirstOrDefault((Parameter param) => param.StorageType == StorageType.ElementId) ?? source.FirstOrDefault((Parameter param) => !IsParameterReallyHasValue(param, GetInternalParameterValue(param))) ?? source.FirstOrDefault();
	}

	private void FetchRoomBelongingFamilyInstance(ExportElement exportElement, JsonTextWriter writer)
	{
		Element element = exportElement.Element;
		if (WallsWithRooms.ContainsKey(element.Id) || !(element is FamilyInstance familyInstance))
		{
			return;
		}
		List<Room> list = new List<Room>();
		if (familyInstance.Host != null && familyInstance.CreatedPhaseId.IntegerValue == 1 && familyInstance.DemolishedPhaseId.IntegerValue != -1)
		{
			Phase phase = exportElement.Document.GetElement(familyInstance.CreatedPhaseId) as Phase;
			if (familyInstance.get_Room(phase) != null)
			{
				list.Add(familyInstance.Room);
			}
			if (familyInstance.get_ToRoom(phase) != null)
			{
				list.Add(familyInstance.ToRoom);
			}
			if (familyInstance.get_FromRoom(phase) != null)
			{
				list.Add(familyInstance.FromRoom);
			}
		}
		if (list.Count == 0)
		{
			Room roomAtPoint = _doc.GetRoomAtPoint(familyInstance.GetTransform().Origin);
			if (roomAtPoint != null)
			{
				list.Add(roomAtPoint);
			}
		}
		if (list.Count != 0)
		{
			writer.WritePropertyName("Room");
			writer.WriteStartObject();
			list.OrderBy((Room x) => x.Id.IntegerValue).ToList().ForEach((Room x) =>
			{
				WriteProp(writer, x.Name, x.Id);
			});
			writer.WriteEndObject();
		}
	}

	private void FetchRoomBelonging(ExportElement exportElement, JsonTextWriter writer)
	{
		Element el = exportElement.Element;
		List<Element> list = new List<Element>();
		if (el is FamilyInstance || WallsWithRooms.ContainsKey(el.Id))
		{
			return;
		}
		Location location = el.Location;
		if (location is LocationPoint locationPoint)
		{
			Room roomAtPoint = _doc.GetRoomAtPoint(locationPoint.Point);
			if (roomAtPoint != null && el.Id != roomAtPoint.Id)
			{
				list.Add(roomAtPoint);
			}
		}
		else if (location is LocationCurve locationCurve)
		{
			if (locationCurve.Curve.IsBound)
			{
				Room roomAtPoint2 = _doc.GetRoomAtPoint(locationCurve.Curve.GetEndPoint(0));
				if (roomAtPoint2 != null)
				{
					list.Add(roomAtPoint2);
				}
				Room roomAtPoint3 = _doc.GetRoomAtPoint(locationCurve.Curve.GetEndPoint(1));
				if (roomAtPoint3 != null)
				{
					list.Add(roomAtPoint3);
				}
			}
			foreach (KeyValuePair<Element, List<Curve>> roomBoundary in RoomBoundaries)
			{
				foreach (Curve item in roomBoundary.Value)
				{
					SetComparisonResult setComparisonResult = locationCurve.Curve.Intersect(item);
					if (setComparisonResult == SetComparisonResult.Overlap || setComparisonResult == SetComparisonResult.Subset || setComparisonResult == SetComparisonResult.Superset)
					{
						list.Add(roomBoundary.Key);
					}
				}
			}
		}
		list = list.Where((Element x) => x.Id != el.Id).ToList();
		if (list.Count != 0)
		{
			writer.WritePropertyName("Room");
			writer.WriteStartObject();
			list.OrderBy((Element x) => x.Id.IntegerValue).ToList().ForEach((Element x) =>
			{
				WriteProp(writer, x.Name, x.Id);
			});
			writer.WriteEndObject();
		}
	}

	private void FetchStructureRoomBelonging(ExportElement exportElement, JsonTextWriter writer)
	{
		Element element = exportElement.Element;
		if (WallsWithRooms.ContainsKey(element.Id))
		{
			writer.WritePropertyName("Room");
			writer.WriteStartObject();
			WallsWithRooms[element.Id].OrderBy((Element x) => x.Id.IntegerValue).ToList().ForEach((Element x) =>
			{
				WriteProp(writer, x.Name, x.Id);
			});
			writer.WriteEndObject();
		}
	}

	private void WriteRoomBelongingBlock(JsonTextWriter writer, Element element, List<Element> rooms)
	{
		writer.WriteStartObject();
		rooms.OrderBy((Element x) => x.Id.IntegerValue).ToList().ForEach((Element x) =>
		{
			WriteProp(writer, x.Name, x.Id);
		});
		writer.WriteEndObject();
	}

	private void GetRoomsAndWalls(Document doc)
	{
		_roomCollector = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Rooms);
		foreach (Room item in _roomCollector.ToElements().Cast<Room>())
		{
			IList<IList<BoundarySegment>> boundarySegments = item.GetBoundarySegments(new SpatialElementBoundaryOptions());
			if (boundarySegments == null)
			{
				continue;
			}
			List<Curve> list = new List<Curve>();
			foreach (IList<BoundarySegment> item2 in boundarySegments)
			{
				foreach (BoundarySegment item3 in item2)
				{
					Element element = doc.GetElement(item3.ElementId);
					Curve curve = item3.GetCurve();
					if (curve != null)
					{
						list.Add(curve);
					}
					if (element != null)
					{
						if (!WallsWithRooms.ContainsKey(element.Id))
						{
							WallsWithRooms.Add(element.Id, new List<Element> { item });
						}
						else
						{
							WallsWithRooms.TryGetValue(element.Id, out var value);
							value.Add(item);
							WallsWithRooms[element.Id] = value;
						}
					}
				}
			}
			RoomBoundaries.Add(item, list);
		}
	}

	private void FetchMaterialsData(ExportElement expElement, JsonTextWriter writer)
	{
		Element element = expElement.Element;
		List<CompoundStructureLayer> list = null;
		if (element is HostObject && element.Document.GetElement(element.GetTypeId()) is HostObjAttributes hostObjAttributes)
		{
			list = hostObjAttributes.GetCompoundStructure()?.GetLayers().ToList();
		}
		List<ElementId> list2 = element.GetMaterialIds(returnPaintMaterials: false).ToList();
		ICollection<ElementId> materialIds = element.GetMaterialIds(returnPaintMaterials: true);
		list2.AddRange(materialIds);
		list2 = list2.Distinct().ToList();
		if (list2.Count <= 0)
		{
			return;
		}
		writer.WriteRaw(",");
		writer.WritePropertyName("Materials");
		writer.WriteStartObject();
		if (list != null && list.Any())
		{
			IEnumerable<ElementId> pattern = list.Select((CompoundStructureLayer x) => x.MaterialId);
			List<ElementId> sortable = list2;
			list2 = SortMaterialByLayer(pattern, sortable);
		}
		int num = 0;
		foreach (ElementId matId in list2)
		{
			if (matId == ElementId.InvalidElementId || !(element.Document.GetElement(matId) is Material material))
			{
				continue;
			}
			List<CompoundStructureLayer> list3 = null;
			if (list != null && list.Any())
			{
				Material material2 = element.Category.Material;
				if (material2 != null)
				{
					list3 = ((!(material.Id == material2.Id)) ? list?.Where((CompoundStructureLayer x) => x.MaterialId == matId).ToList() : list?.Where((CompoundStructureLayer x) => x.MaterialId == ElementId.InvalidElementId).ToList());
				}
				else
				{
					list3 = list?.Where((CompoundStructureLayer x) => x.MaterialId == matId).ToList();
				}
			}
			float num2 = 0f;
			bool flag = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportIFCMaterialsAreaAndVolume : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportIFCMaterialsAreaAndVolume);
			bool flag2 = materialIds.Contains(matId);
			float volume;
			float materialSummaryArea;
			if (expElement.IsIFCElement && !flag)
			{
				volume = 0f;
				materialSummaryArea = 0f;
			}
			else
			{
				if (flag2)
				{
					num2 = (float)_unitConverter.ConvertFromInternalUnits(element.GetMaterialArea(matId, usePaintMaterial: true), BimContourExportDisplayUnitType.SquareMeters);
				}
				volume = (float)_unitConverter.ConvertFromInternalUnits(element.GetMaterialVolume(matId), BimContourExportDisplayUnitType.CubicMeters);
				materialSummaryArea = (float)_unitConverter.ConvertFromInternalUnits(element.GetMaterialArea(matId, usePaintMaterial: false), BimContourExportDisplayUnitType.SquareMeters) + num2;
			}
			IDictionary<string, object> identityData = FillMaterialIdentityData(material);
			writer.WritePropertyName(num.ToString());
			WriteMaterialBlock(writer, material.Name, volume, materialSummaryArea, identityData, list3?.ToList(), list, element, material, num2, flag2);
			num++;
		}
		writer.WriteEndObject();
	}

	private List<T> SortMaterialByLayer<T>(IEnumerable<T> pattern, IEnumerable<T> sortable)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>(sortable);
		foreach (T item in pattern)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				T val = list2[i];
				if (EqualityComparer<T>.Default.Equals(item, val))
				{
					list.Add(val);
					list2.RemoveAt(i);
					break;
				}
			}
		}
		if (list2.Any())
		{
			list.AddRange(list2);
		}
		return list;
	}

	private IDictionary<string, object> FillMaterialIdentityData(Material material)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string key = (LocalizationManager.Instance.Localize("MaterialClass") as string) ?? "Класс";
		dictionary[key] = material.MaterialClass;
		foreach (Parameter item in GetDistinctParameterByName(GetMaterialParameters(material)))
		{
			if (IsClassParameter(item))
			{
				continue;
			}
			object internalParameterValue = GetInternalParameterValue(item);
			bool flag = IsParameterReallyHasValue(item, internalParameterValue);
			bool flag2 = (SettingsStorage.Instance.Export.OverrideGlobalSettings ? SettingsStorage.Instance.Export.ExportEmptyParameters : AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportEmptyParameters);
			if (!flag && !flag2)
			{
				continue;
			}
			string name = item.Definition.Name;
			if (IsExportParameter(name))
			{
				object value = (flag ? internalParameterValue : "");
				if (name == "Рабочий набор" || name == "Workset")
				{
					dictionary[name] = item.AsValueString();
				}
				else
				{
					dictionary[name] = value;
				}
				ParameterCount++;
			}
		}
		return dictionary;
	}

	private IEnumerable<Parameter> GetDistinctParameterByName(IEnumerable<Parameter> parameters)
	{
		return (from parameter in parameters
			where parameter?.Definition != null
			orderby parameter.Definition.Name
			select parameter).GroupBy((Parameter parameter) => parameter.Definition.Name, (string _, IEnumerable<Parameter> parameters2) => GetParameter(parameters2));
	}

	private bool IsClassParameter(Parameter parameter)
	{
		if (parameter.Definition is InternalDefinition internalDefinition)
		{
			return internalDefinition.BuiltInParameter == BuiltInParameter.PHY_MATERIAL_PARAM_CLASS;
		}
		return false;
	}

	private bool IsParameterReallyHasValue(Parameter parameter, object realValue)
	{
		if (!parameter.HasValue)
		{
			return false;
		}
		if (realValue is ElementId elementId)
		{
			return elementId.IntegerValue != -1;
		}
		if (realValue == null || AbpStringExtensions.IsNullOrWhiteSpace(realValue.ToString()))
		{
			return false;
		}
		return true;
	}

	private IEnumerable<Parameter> GetMaterialParameters(Material material)
	{
		try
		{
			return from Parameter p in material.ParametersMap
				where p.Definition != null
				select p;
		}
		catch (Exception e)
		{
			LogManager.SendExternalLog(e);
			return from Parameter p in material.Parameters
				where p.Definition != null
				select p;
		}
	}

	private object GetInternalParameterValue(Parameter parameter)
	{
		return parameter.StorageType switch
		{
			StorageType.Double => (object)parameter.AsDouble(), 
			StorageType.Integer => parameter.AsInteger(), 
			StorageType.String => parameter.AsString(), 
			StorageType.ElementId => parameter.AsElementId(), 
			StorageType.None => "StorageType.None", 
			_ => null, 
		};
	}

	private void FetchLayersData(Element el, JsonTextWriter writer)
	{
		if (!(el is HostObject) || !(el.Document.GetElement(el.GetTypeId()) is HostObjAttributes hostObjAttributes))
		{
			return;
		}
		IList<CompoundStructureLayer> list = hostObjAttributes.GetCompoundStructure()?.GetLayers();
		if (list == null || !list.Any())
		{
			return;
		}
		writer.WriteRaw(",");
		writer.WritePropertyName("Layers");
		writer.WriteStartObject();
		ICollection<ElementId> materialIds = el.GetMaterialIds(returnPaintMaterials: false);
		IEnumerable<ElementId> pattern = list.Select((CompoundStructureLayer x) => x.MaterialId);
		materialIds = SortMaterialByLayer(pattern, materialIds);
		int num = 0;
		foreach (CompoundStructureLayer item in list)
		{
			ElementId matIdForLayer;
			IEnumerable<CompoundStructureLayer> source;
			if (item.MaterialId == ElementId.InvalidElementId)
			{
				Material material = el.Category.Material;
				if (material == null)
				{
					matIdForLayer = ElementId.InvalidElementId;
				}
				else
				{
					matIdForLayer = material.Id;
				}
				source = list.Where((CompoundStructureLayer l) => l.MaterialId == ElementId.InvalidElementId);
			}
			else
			{
				matIdForLayer = item.MaterialId;
				source = list.Where((CompoundStructureLayer l) => l.MaterialId == matIdForLayer);
			}
			float num2 = (float)_unitConverter.ConvertFromInternalUnits(item.Width, BimContourExportDisplayUnitType.Millimeters);
			string materialName;
			Element element;
			float volume;
			float area;
			if (matIdForLayer == ElementId.InvalidElementId)
			{
				materialName = "Материал по категории не задан";
				element = null;
				volume = 0f;
				area = 0f;
			}
			else
			{
				element = el.Document.GetElement(matIdForLayer);
				float num3 = source.Sum((CompoundStructureLayer l) => (float)_unitConverter.ConvertFromInternalUnits(l.Width, BimContourExportDisplayUnitType.Millimeters));
				float num4 = (float)_unitConverter.ConvertFromInternalUnits(el.GetMaterialVolume(matIdForLayer), BimContourExportDisplayUnitType.CubicMeters);
				volume = num2 / num3 * num4;
				area = (float)_unitConverter.ConvertFromInternalUnits(el.GetMaterialArea(matIdForLayer, usePaintMaterial: false), BimContourExportDisplayUnitType.SquareMeters) / (float)source.ToList().Count();
				materialName = element.Name;
			}
			writer.WritePropertyName(num.ToString());
			WriteLayerBlock(writer, volume, area, item.Function.ToString(), num2, element, materialName);
			num++;
		}
		writer.WriteEndObject();
	}

	private void FetchLevelsData(Element el, JsonTextWriter writer, int level = 0)
	{
		ElementId levelId = el.LevelId;
		if (levelId != ElementId.InvalidElementId && el.Document.GetElement(levelId) is Level level2)
		{
			writer.WriteRaw(",");
			writer.WritePropertyName("Level");
			WriteLevelBlock(writer, level2.Name, _unitConverter.ConvertFromInternalUnits(level2.Elevation, BimContourExportDisplayUnitType.Millimeters));
		}
	}

	private void FetchBoundingBoxData(Element el, JsonTextWriter writer)
	{
		BoundingBoxXYZ boundingBoxXYZ = el.get_BoundingBox(_exportView);
		if (boundingBoxXYZ != null)
		{
			writer.WriteRaw(",");
			writer.WritePropertyName("Boundings");
			WriteBboxBlock(writer, _unitConverter.ConvertFromInternalUnits(boundingBoxXYZ.Min.Z, BimContourExportDisplayUnitType.Millimeters), _unitConverter.ConvertFromInternalUnits(boundingBoxXYZ.Max.Z, BimContourExportDisplayUnitType.Millimeters));
		}
	}

	private void WriteBboxBlock(JsonTextWriter prevWriter, double minZ, double maxZ)
	{
		prevWriter.WriteStartObject();
		WriteProp(prevWriter, "Bottom", minZ);
		WriteProp(prevWriter, "Top", maxZ);
		prevWriter.WriteEndObject();
	}

	private void WriteLayerBlock(JsonTextWriter prevWriter, float volume, float area, string func, float width, Element material, string materialName = null)
	{
		prevWriter.WriteStartObject();
		WriteProp(prevWriter, "Function", func);
		WriteProp(prevWriter, "Width", width);
		if (float.IsNaN(volume) || float.IsInfinity(volume))
		{
			WriteProp(prevWriter, "Volume", 0);
		}
		else
		{
			WriteProp(prevWriter, "Volume", volume);
		}
		if (float.IsNaN(area) || float.IsInfinity(area))
		{
			WriteProp(prevWriter, "Area", 0);
		}
		else
		{
			WriteProp(prevWriter, "Area", area);
		}
		if (materialName != null)
		{
			WriteProp(prevWriter, "Material", materialName);
		}
		WriteProp(prevWriter, material?.get_Parameter(BuiltInParameter.ALL_MODEL_DESCRIPTION).Definition.Name, material?.get_Parameter(BuiltInParameter.ALL_MODEL_DESCRIPTION).AsString());
		prevWriter.WriteEndObject();
	}

	private void WriteLevelBlock(JsonTextWriter prevWriter, string name, double elevation)
	{
		prevWriter.WriteStartObject();
		WriteProp(prevWriter, "Name", name);
		WriteProp(prevWriter, "Elevation", elevation);
		prevWriter.WriteEndObject();
	}

	private void WriteMaterialBlock(JsonTextWriter prevWriter, string name, float volume, float materialSummaryArea, IDictionary<string, object> identityData, List<CompoundStructureLayer> layers, List<CompoundStructureLayer> allLayers, Element el, Material material, float materialPaintArea, bool elementHasPaintMaterial)
	{
		prevWriter.WriteStartObject();
		WriteProp(prevWriter, "Material", name);
		WriteProp(prevWriter, "Volume", volume);
		if (float.IsNaN(materialSummaryArea) || float.IsInfinity(materialSummaryArea))
		{
			WriteProp(prevWriter, "Area", 0);
		}
		else
		{
			WriteProp(prevWriter, "Area", materialSummaryArea);
		}
		foreach (KeyValuePair<string, object> identityDatum in identityData)
		{
			if (identityDatum.Value != null)
			{
				WriteProp(prevWriter, identityDatum.Key, identityDatum.Value);
			}
		}
		if (layers != null && layers.Count > 0)
		{
			prevWriter.WritePropertyName("Layers");
			prevWriter.WriteStartObject();
			float num = layers.Sum((CompoundStructureLayer l) => (float)_unitConverter.ConvertFromInternalUnits(l?.Width ?? 0.0, BimContourExportDisplayUnitType.Millimeters));
			float area = (float)_unitConverter.ConvertFromInternalUnits(el.get_Parameter(BuiltInParameter.HOST_AREA_COMPUTED).AsDouble(), BimContourExportDisplayUnitType.SquareMeters);
			foreach (CompoundStructureLayer layer in layers)
			{
				prevWriter.WritePropertyName(allLayers.IndexOf(layer).ToString());
				float num2 = (float)_unitConverter.ConvertFromInternalUnits(layer?.Width ?? 0.0, BimContourExportDisplayUnitType.Millimeters);
				float volume2 = num2 / num * volume;
				WriteLayerBlock(prevWriter, volume2, area, layer?.Function.ToString(), num2, material);
			}
			prevWriter.WriteEndObject();
		}
		if (elementHasPaintMaterial)
		{
			prevWriter.WritePropertyName("Paint");
			prevWriter.WriteStartObject();
			if (float.IsNaN(materialPaintArea) || float.IsInfinity(materialPaintArea))
			{
				WriteProp(prevWriter, "Area", 0);
			}
			else
			{
				WriteProp(prevWriter, "Area", materialPaintArea);
			}
			prevWriter.WriteEndObject();
		}
		prevWriter.WriteEndObject();
	}

	private bool IsExportParameter(string name)
	{
		if (_regexs.Count == 0)
		{
			return true;
		}
		foreach (Regex regex in _regexs)
		{
			if (regex.Matches(name).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void FetchLinkData(ExportElement expElement, JsonTextWriter writer)
	{
		writer.WriteRaw(",");
		writer.WritePropertyName("Link");
		WriteLinkBlock(writer, expElement);
	}

	private void WriteLinkBlock(JsonTextWriter prevWriter, ExportElement expElement)
	{
		prevWriter.WriteStartObject();
		WriteProp(prevWriter, "IsLinkElement", expElement.IsLinkElement);
		if (expElement.IsLinkElement)
		{
			Parameter parameter = ((Element)expElement.RevitLinkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME);
			string linkName = GetLinkName(expElement);
			WriteProp(prevWriter, parameter.Definition.Name, linkName);
		}
		prevWriter.WriteEndObject();
	}

	private string GetLinkName(ExportElement expElement)
	{
		Parameter parameter = ((Element)expElement.RevitLinkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME);
		if (Regex.Matches(expElement.RevitLinkInstance.Name, Regex.Escape(".rvt")).Count > 1)
		{
			return GetNameForLinkInsideLink(expElement.RevitLinkInstance.Name);
		}
		return parameter.AsString();
	}

	private string GetNameForLinkInsideLink(string name)
	{
		int num = name.LastIndexOf(".rvt");
		if (num == -1)
		{
			return string.Empty;
		}
		string text = name.Substring(num + 4);
		int num2 = text.IndexOf(':');
		if (num2 == -1)
		{
			return string.Empty;
		}
		int num3 = text.IndexOf(':', num2 + 1);
		if (num3 == -1)
		{
			return string.Empty;
		}
		return text.Substring(num2 + 1, num3 - num2 - 1).Trim();
	}
}
