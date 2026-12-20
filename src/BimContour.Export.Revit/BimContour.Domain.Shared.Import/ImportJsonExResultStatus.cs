using System.ComponentModel;

namespace BimContour.Domain.Shared.Import;

internal enum ImportJsonExResultStatus
{
	[Description("New")]
	New,
	[Description("Complete")]
	Complete,
	[Description("Error")]
	Error,
	[Description("DataDownloaded")]
	DataDownloaded,
	[Description("PositionsProcessed")]
	PositionsProcessed,
	[Description("PositionsDeleted")]
	PositionsDeleted,
	[Description("CodesUpdated")]
	CodesUpdated,
	[Description("PositionsUpdated")]
	PositionsUpdated,
	[Description("Retry")]
	Retry
}
