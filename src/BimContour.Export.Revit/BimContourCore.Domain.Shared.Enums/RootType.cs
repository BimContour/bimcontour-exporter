using System.ComponentModel;

namespace BimContourCore.Domain.Shared.Enums;

internal enum RootType
{
	[Description("value-estimate")]
	Estimate,
	[Description("control-information")]
	Information,
	[Description("control-complex-check")]
	ComplexCheck
}
