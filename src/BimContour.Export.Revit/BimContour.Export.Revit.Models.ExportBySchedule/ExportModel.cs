using System.Collections.Generic;
using System.Linq;
using BimContour.Export.Revit.Models.ExportPdf;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class ExportModel : ExportEntity
{
	[JsonConstructor]
	public ExportModel()
	{
	}

	public ExportModel(string path)
		: base(constructorForCreatedByUser: false)
	{
		Path = path;
	}

	internal void CopyPropertyValuesFromParentFolderToExistModel(ExportFolder folder)
	{
		Interval = folder.Interval;
		TimeOfSent = folder.TimeOfSent;
		NextExportDateTime = folder.NextExportDateTime;
		SelectedDaysOfWeek = folder.SelectedDaysOfWeek;
		Frequency = folder.Frequency;
		ExportDayForMonthFrequency = folder.ExportDayForMonthFrequency;
		ExportSheets = folder.ExportSheets;
		SheetFilterRules = folder.SheetFilterRules?.Where((SheetFilterRule r) => r != null).Select((SheetFilterRule r) => r.Clone()).ToList() ?? new List<SheetFilterRule>();
	}
}
