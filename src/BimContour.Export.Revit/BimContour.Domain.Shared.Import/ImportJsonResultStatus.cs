using System.ComponentModel;

namespace BimContour.Domain.Shared.Import;

internal enum ImportJsonResultStatus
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
