using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class AutoExportHistoryFile
{
	public List<AutoExportHistoryEntry> Entries { get; set; } = new List<AutoExportHistoryEntry>();
}
