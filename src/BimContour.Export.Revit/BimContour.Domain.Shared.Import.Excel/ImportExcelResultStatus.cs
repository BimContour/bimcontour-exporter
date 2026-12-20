using System.ComponentModel;

namespace BimContour.Domain.Shared.Import.Excel;

internal enum ImportExcelResultStatus
{
	[Description("New")]
	New,
	[Description("Processing")]
	Processing,
	[Description("Completed")]
	Completed,
	[Description("Error")]
	Error
}
