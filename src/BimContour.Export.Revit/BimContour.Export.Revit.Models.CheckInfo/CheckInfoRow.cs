using System.Collections.Generic;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.AnalysisTree;

namespace BimContour.Export.Revit.Models.CheckInfo;

public class CheckInfoRow : TreeItem
{
	public string PositionCode { get; set; } = string.Empty;

	public string PositionName { get; set; } = string.Empty;

	public string ControlPoint { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	public string TestName { get; set; } = string.Empty;

	public string CheckType { get; set; } = string.Empty;

	public string CheckMethod { get; set; } = string.Empty;

	public string Tolerance { get; set; } = string.Empty;

	public string LevelName { get; set; } = string.Empty;

	public string Distance { get; set; } = string.Empty;

	public string Volume { get; set; } = string.Empty;

	public string Status { get; set; } = string.Empty;

	public string Responsible { get; set; } = string.Empty;

	public string Comment { get; set; } = string.Empty;

	public Dictionary<string, string> AttributeValues { get; set; } = new Dictionary<string, string>();

	public List<ElementSelectionInfo> ElementInfos { get; set; } = new List<ElementSelectionInfo>();

	public bool IsConflict { get; set; }

	public XYZ ConflictPoint { get; set; }

	public CheckInfoRow(string name, string tag)
		: base(name)
	{
		Tag = tag;
	}
}
