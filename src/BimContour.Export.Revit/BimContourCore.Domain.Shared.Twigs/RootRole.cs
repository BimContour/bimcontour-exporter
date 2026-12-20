using System.ComponentModel;

namespace BimContourCore.Domain.Shared.Twigs;

internal enum RootRole
{
	[Description("root-auditor")]
	Auditor,
	[Description("root-editor")]
	Editor,
	[Description("root-manager")]
	Manager
}
