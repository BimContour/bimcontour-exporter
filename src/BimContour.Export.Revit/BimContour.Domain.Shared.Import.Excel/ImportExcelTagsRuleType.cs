using System.ComponentModel;

namespace BimContour.Domain.Shared.Import.Excel;

internal enum ImportExcelTagsRuleType
{
	[Description("CodeImport")]
	Code,
	[Description("NameImport")]
	Name,
	[Description("Tag")]
	Tag
}
