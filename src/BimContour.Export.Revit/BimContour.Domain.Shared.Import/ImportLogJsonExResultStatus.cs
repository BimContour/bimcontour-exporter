using System.ComponentModel;

namespace BimContour.Domain.Shared.Import;

internal enum ImportLogJsonExResultStatus
{
	[Description("Preparing")]
	Preparing,
	[Description("Processing")]
	Processing,
	[Description("Complete")]
	Complete,
	[Description("Error")]
	Error
}
