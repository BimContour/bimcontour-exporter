using System;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class AutoExportHistoryEntry
{
	public string InitiatorKind { get; set; }

	public string InitiatorSettingsPath { get; set; }

	public string ExportedEntityPath { get; set; }

	public DateTime ProcessedAtUtc { get; set; }

	public DateTime NextExportUtc { get; set; }

	public DateTime FileLastWriteUtc { get; set; }

	public bool IsFirstExport { get; set; }

	public string Status { get; set; }

	public int RevitProcessId { get; set; }
}
