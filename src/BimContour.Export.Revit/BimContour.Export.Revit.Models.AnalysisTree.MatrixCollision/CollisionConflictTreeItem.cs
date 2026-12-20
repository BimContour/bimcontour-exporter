using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

internal class CollisionConflictTreeItem : TreeItem
{
	private bool isChecked;

	public string GroupName { get; set; }

	public string RootName { get; set; }

	public string Comment { get; set; }

	public string Responsible { get; set; }

	public string CollisionStatus { get; set; }

	public double Distance { get; set; }

	public double Volume { get; set; }

	public double Gap { get; set; }

	public XYZ Point { get; set; }

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			isChecked = value;
			if (ChangeChecked != null)
			{
				ChangeChecked(this, EventArgs.Empty);
			}
			OnPropertyChanged("IsChecked");
		}
	}

	public event EventHandler<EventArgs> ChangeChecked;

	public CollisionConflictTreeItem(string name, string groupName, string rootName, CollisionPairResultDto collision, CollisionGroupTreeItem groupTreeItem, double gap, Document document, bool isChecked = false)
		: base(name)
	{
		Point = ConvertSharedCoordinatesToVertex(collision.Location, document);
		Comment = (string.IsNullOrWhiteSpace(collision.Comment) ? string.Empty : collision.Comment);
		Responsible = collision.ResponsibleName ?? string.Empty;
		CollisionStatus = collision.Status ?? string.Empty;
		Distance = collision.Distance;
		Volume = collision.Volume;
		Gap = gap;
		Tag = "collision-conflict";
		GroupName = groupName;
		RootName = rootName;
		this.isChecked = isChecked;
		BuildToolTip(groupTreeItem);
	}

	private void BuildToolTip(CollisionGroupTreeItem groupTreeItem)
	{
		ToolTip.Clear();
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
		ToolTip.Add("Допуск = " + FormatNumber(Gap));
		List<string> list = (from e in Children.OfType<CollisionElementTreeItem>()
			select e.Level?.Name into n
			where !string.IsNullOrWhiteSpace(n)
			select n).Distinct().ToList();
		if (list.Count > 0)
		{
			ToolTip.Add(text3 + ": " + string.Join("; ", list));
		}
		ToolTip.Add(text4 + ": " + FormatNumber(Distance));
		ToolTip.Add(text5 + ": " + FormatNumber(Volume));
		ToolTip.Add(text6 + ": " + CollisionStatusHelper.Localize(CollisionStatus));
		ToolTip.Add(text7 + ": " + Responsible);
		ToolTip.Add(text8 + ": " + Comment);
	}

	public void RefreshExtendedToolTip(CollisionGroupTreeItem groupTreeItem)
	{
		BuildToolTip(groupTreeItem);
	}

	private static string FormatNumber(double value)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			return string.Empty;
		}
		return value.ToString("0.####", CultureInfo.InvariantCulture);
	}

	public static XYZ ConvertSharedCoordinatesToVertex(Vector coord, Document currentDocument)
	{
		double x = ExporterUtils.MeterToFoot(coord.X.Value);
		double y = ExporterUtils.MeterToFoot(0f - coord.Z.Value);
		double z = ExporterUtils.MeterToFoot(coord.Y.Value);
		Transform totalTransform = currentDocument.ActiveProjectLocation.GetTotalTransform();
		XYZ point = new XYZ(x, y, z);
		return totalTransform.OfPoint(point);
	}
}
