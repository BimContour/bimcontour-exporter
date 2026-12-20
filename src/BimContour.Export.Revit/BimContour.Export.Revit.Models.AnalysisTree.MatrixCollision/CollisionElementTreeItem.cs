using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.AnalysisTree.Models;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

internal class CollisionElementTreeItem : TreeItem
{
	public ElementId ElementId { get; private set; }

	public bool ElementIsFound { get; private set; }

	public bool ElementIsLink { get; private set; }

	public Element Element { get; private set; }

	public ElementId LevelId { get; private set; }

	public Level Level { get; private set; }

	public Document Document { get; private set; }

	public RevitLinkInstance LinkInstance { get; private set; }

	public string DisplayName
	{
		get
		{
			if (!ElementIsLink)
			{
				return Name;
			}
			return "Link_" + Name;
		}
	}

	public List<UserAttribute> UserAttributes { get; set; }

	public CollisionElementTreeItem(CollisionElementDto collisionElementDto, Document currentDoc, CollisionGroupTreeItem groupTreeItem, double gap, List<ModelMapping> modelMappings, List<RevitLinkInstance> linkInstances, CollisionPairResultDto pairResult = null, bool conflictIsChecked = false)
		: base(collisionElementDto.Name)
	{
		int modelIndex = int.Parse(collisionElementDto.ElNum.ToString()[0].ToString()) - 1;
		DefineDocumentAndLinkInstanceElement(modelMappings, modelIndex, currentDoc, linkInstances);
		ParseElementId(collisionElementDto.Id);
		Tag = "element-intersect";
		string text = LocalizationManager.Instance.Localize("CollisionCheckTypeLabel") as string;
		string text2 = LocalizationManager.Instance.Localize("MethodOfCheckLabel") as string;
		string text3 = (LocalizationManager.Instance.Localize("LevelLabel") as string) ?? "Уровень";
		string text4 = (LocalizationManager.Instance.Localize("DistanceLabel") as string) ?? "Расстояние";
		string text5 = (LocalizationManager.Instance.Localize("CollisionVolumeLabel") as string) ?? "Объем коллизии (м3)";
		string text6 = (LocalizationManager.Instance.Localize("StatusLabel") as string) ?? "Статус";
		string text7 = (LocalizationManager.Instance.Localize("ResponsibleLabel") as string) ?? "Ответственный";
		string text8 = (LocalizationManager.Instance.Localize("CommentLabel") as string) ?? "Комментарий";
		ToolTip.Add(text + ": " + groupTreeItem.CollisionType);
		ToolTip.Add(text2 + ": " + groupTreeItem.IntersectionType);
		ToolTip.Add($"Допуск = {gap}");
		UserAttributes = (from ua in collisionElementDto.UserAttributes ?? new List<UserAttributeDto>()
			where !string.IsNullOrEmpty(ua?.Name)
			select new UserAttribute(ua.Name, ua.Value ?? string.Empty)).ToList();
		if (UserAttributes.Count != 0)
		{
			ToolTip.Add("Атрибуты:");
			foreach (UserAttribute userAttribute in UserAttributes)
			{
				ToolTip.Add(" " + userAttribute.Name + " : " + userAttribute.Value);
			}
		}
		if (ElementIsFound)
		{
			LevelId = GetLevelId();
			if (LevelId != ElementId.InvalidElementId)
			{
				Level = Document.GetElement(LevelId) as Level;
				if (Level != null)
				{
					ToolTip.Add(text3 + ": " + Level.Name);
				}
			}
		}
		else
		{
			LevelId = ElementId.InvalidElementId;
		}
		if (pairResult != null)
		{
			ToolTip.Add(text4 + ": " + FormatNumber(pairResult.Distance));
			ToolTip.Add(text5 + ": " + FormatNumber(pairResult.Volume));
		}
		ToolTip.Add(text6 + ": " + CollisionStatusHelper.Localize(pairResult?.Status));
		ToolTip.Add(text7 + ": " + (pairResult?.ResponsibleName ?? string.Empty));
		ToolTip.Add(text8 + ": " + (pairResult?.Comment ?? string.Empty));
	}

	private static string FormatNumber(double value)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			return string.Empty;
		}
		return value.ToString("0.####", CultureInfo.InvariantCulture);
	}

	public bool RefreshPresence()
	{
		if (Document == null || (object)ElementId == null || ElementId == ElementId.InvalidElementId)
		{
			ClearElement();
			return false;
		}
		try
		{
			if (Element != null && !Element.IsValidObject)
			{
				ClearElement();
			}
			Element element = Document.GetElement(ElementId);
			if (element == null || !element.IsValidObject)
			{
				ClearElement();
				return false;
			}
			Element = element;
			ElementIsFound = true;
			return true;
		}
		catch
		{
			ClearElement();
			return false;
		}
	}

	private void ClearElement()
	{
		Element = null;
		ElementIsFound = false;
	}

	public void DefineDocumentAndLinkInstanceElement(List<ModelMapping> modelMappings, int modelIndex, Document currentDoc, List<RevitLinkInstance> linkInstances)
	{
		if (modelMappings == null || modelMappings.Count == 0)
		{
			ElementIsLink = false;
			LinkInstance = null;
			Document = currentDoc;
			return;
		}
		ModelMapping modelMapping = modelMappings.FirstOrDefault((ModelMapping modelMapping2) => modelMapping2.BimContourCoreModel.IndexBimContourCoreModelInUnionAnalysis == modelIndex);
		if (modelMapping == null)
		{
			LinkInstance = null;
			Document = null;
			return;
		}
		if (!modelMapping.RevitModel.IsLinkModel)
		{
			ElementIsLink = false;
			LinkInstance = null;
			Document = currentDoc;
			return;
		}
		ElementIsLink = true;
		LinkInstance = linkInstances.First((RevitLinkInstance linkInstance) => ((Element)linkInstance).get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString() == modelMapping.RevitModel.LinkTypeName && ((Element)linkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString() == modelMapping.RevitModel.PersonalName);
		Document = LinkInstance.GetLinkDocument();
	}

	private ElementId GetLevelId()
	{
		Element element = Element;
		if ((element is Pipe || element is Duct) ? true : false)
		{
			return Element.get_Parameter(BuiltInParameter.RBS_START_LEVEL_PARAM).AsElementId();
		}
		return Element.LevelId;
	}

	private void SetElement()
	{
		Element element = Document.GetElement(ElementId);
		if (element != null)
		{
			Element = element;
			ElementIsFound = true;
		}
	}

	private void ParseElementId(int id)
	{
		if (Document == null)
		{
			ElementId = ElementId.InvalidElementId;
			return;
		}
		try
		{
			ElementId = new ElementId(id);
			SetElement();
		}
		catch
		{
			ElementId = ElementId.InvalidElementId;
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is CollisionElementTreeItem collisionElementTreeItem))
		{
			return false;
		}
		bool flag = ElementId == collisionElementTreeItem.ElementId;
		bool flag2 = string.Equals(Document?.Title, collisionElementTreeItem.Document?.Title, StringComparison.OrdinalIgnoreCase);
		bool flag3 = ElementIsLink == collisionElementTreeItem.ElementIsLink;
		bool flag4 = true;
		if (ElementIsLink && collisionElementTreeItem.ElementIsLink)
		{
			string a = ((Element)LinkInstance)?.get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString();
			string b = ((Element)collisionElementTreeItem.LinkInstance)?.get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString();
			string a2 = ((Element)LinkInstance)?.get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString();
			string b2 = ((Element)collisionElementTreeItem.LinkInstance)?.get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString();
			flag4 = string.Equals(a, b, StringComparison.OrdinalIgnoreCase) && string.Equals(a2, b2, StringComparison.OrdinalIgnoreCase);
		}
		return flag & flag2 & flag3 & flag4;
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 31 + ElementId.GetHashCode();
		num = num * 31 + (Document?.Title?.GetHashCode()).GetValueOrDefault();
		num = num * 31 + ElementIsLink.GetHashCode();
		if (ElementIsLink && LinkInstance != null)
		{
			string text = ((Element)LinkInstance).get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM)?.AsValueString() ?? "";
			string text2 = ((Element)LinkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME)?.AsString() ?? "";
			num = num * 31 + text.GetHashCode();
			num = num * 31 + text2.GetHashCode();
		}
		return num;
	}

	internal bool IsMatchWithDirectShape(Element directShape)
	{
		string text = "";
		string text2 = "";
		if (LinkInstance != null)
		{
			text = ((Element)LinkInstance).get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString();
			text2 = ((Element)LinkInstance).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString();
		}
		DirectShapeInfo directShapeInfo = new DirectShapeInfo(directShape);
		if (directShapeInfo.ParentElementId == ElementId && directShapeInfo.DocumentTitle == Document.Title && directShapeInfo.IsDirectShapeForLinkInstance == ElementIsLink && directShapeInfo.LinkTypeName == text)
		{
			return directShapeInfo.PersonalLinkInstanceName == text2;
		}
		return false;
	}
}
