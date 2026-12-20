using System.ComponentModel;

namespace BimContour.Value.Domain.Shared.Import;

internal enum BtvExcelImportRuleType
{
	[Description("CodeImport")]
	Code,
	[Description("NameImport")]
	Name,
	[Description("ExternalGuid")]
	Guid,
	[Description("UnitsImport")]
	Units,
	[Description("Price")]
	Price,
	[Description("Currency")]
	Currency,
	[Description("Indicator")]
	Parameter,
	[Description("FormulaImport")]
	Formula,
	[Description("BindingsStart")]
	BindingsStart,
	[Description("BindingsEnd")]
	BindingsEnd,
	[Description("FormulaDescription")]
	FormulaDescription
}
