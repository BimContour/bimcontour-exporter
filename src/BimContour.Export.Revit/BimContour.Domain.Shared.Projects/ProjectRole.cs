using System.ComponentModel;
using BimContour.Domain.Shared.Properties;

namespace BimContour.Domain.Shared.Projects;

[TypeConverter(typeof(EnumDescriptionTypeConverter))]
internal enum ProjectRole
{
	[Description("project-none")]
	[LocalizedDescription("None", typeof(Localization))]
	None,
	[Description("project-auditor")]
	[LocalizedDescription("Auditor", typeof(Localization))]
	Auditor,
	[Description("project-editor")]
	[LocalizedDescription("Editor", typeof(Localization))]
	Editor,
	[Description("project-manager")]
	[LocalizedDescription("Manager", typeof(Localization))]
	Manager
}
