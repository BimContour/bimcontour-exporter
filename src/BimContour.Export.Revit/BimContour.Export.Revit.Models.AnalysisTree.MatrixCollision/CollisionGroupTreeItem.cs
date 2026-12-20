using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;
using BimContour.Export.Revit.Localization;

namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

internal class CollisionGroupTreeItem : TreeItem
{
	public string FirstSetName { get; set; }

	public string SecondSetName { get; set; }

	public string CollisionType { get; set; }

	public string IntersectionType { get; set; }

	public double Gap { get; set; }

	public string MatrixName { get; set; }

	public CollisionGroupTreeItem(CollisionGroupResultDto groupDto, string matrixName)
		: base(groupDto.GroupName)
	{
		IntersectionType = CalculateIntersectionType(groupDto);
		CollisionType = LocalizationManager.Instance.Localize(groupDto.CollisionOptions.Type) as string;
		FirstSetName = groupDto.FirstSetName;
		SecondSetName = groupDto.SecondSetName;
		Gap = groupDto.CollisionOptions?.Gap ?? 0.0;
		MatrixName = matrixName;
		Tag = "collision-group";
		string text = LocalizationManager.Instance.Localize("CollisionCheckTypeLabel") as string;
		string text2 = LocalizationManager.Instance.Localize("MethodOfCheckLabel") as string;
		ToolTip.Add(text + ": " + CollisionType);
		ToolTip.Add(text2 + ": " + IntersectionType);
	}

	private static string CalculateIntersectionType(CollisionGroupResultDto groupDto)
	{
		CollisionOptionsDto collisionOptions = groupDto.CollisionOptions;
		if (collisionOptions.IntersectionOptions != null)
		{
			string intersectionType = collisionOptions.IntersectionOptions.IntersectionType;
			double gap = collisionOptions.IntersectionOptions.Gap;
			if (intersectionType == "IntersectionMinimumDistance" || (intersectionType == "IntersectionCheck" && gap < 0.0))
			{
				return LocalizationManager.Instance.Localize("IntersectionMinimumDistance") as string;
			}
			switch (intersectionType)
			{
			case "IntersectionCheckVolumePure":
				return LocalizationManager.Instance.Localize("ByVolumeNew") as string;
			case "IntersectionCheckVolume":
				return LocalizationManager.Instance.Localize("ByVolume") as string;
			case "IntersectionCheck":
				return LocalizationManager.Instance.Localize("ByIntersection") as string;
			}
		}
		string text = collisionOptions.ProjectionOptions?.Plane;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string text2 = LocalizationManager.Instance.Localize(text) as string;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text2;
			}
		}
		return LocalizationManager.Instance.Localize("ByXOYProjection") as string;
	}
}
