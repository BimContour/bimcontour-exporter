using System.ComponentModel;

namespace BimContour.Domain.Shared.Export;

internal enum ExportAnalysisXmlResultStatus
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
