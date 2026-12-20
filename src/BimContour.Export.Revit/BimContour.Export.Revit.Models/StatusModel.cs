using BimContour.Export.Revit.Enums;

namespace BimContour.Export.Revit.Models;

public class StatusModel
{
	public string Name { get; set; }

	public CheckedStatus Status { get; set; }
}
