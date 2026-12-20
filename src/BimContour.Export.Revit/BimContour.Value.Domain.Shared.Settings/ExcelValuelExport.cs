using System.Collections.Generic;

namespace BimContour.Value.Domain.Shared.Settings;

internal class ExcelValuelExport
{
	public bool IsExportApprovedInfo { get; set; } = true;

	public bool IsExportApprovedNumbers { get; set; } = true;

	public bool IsExportPrice { get; set; } = true;

	public bool IsExportUnmapped { get; set; } = true;

	public bool IsOnlyTwoColumns { get; set; } = true;

	public bool IsExportParentSum { get; set; } = true;

	public bool IsExportValuePositionZero { get; set; } = true;

	public bool IsExportElementsTree { get; set; } = true;

	public bool IsExportCatalogsTrees { get; set; } = true;

	public bool IsExportUnionTree { get; set; } = true;

	public bool IsExportElsTreeCats { get; set; } = true;

	public bool IsExportElsTreeTypes { get; set; } = true;

	public bool IsExportElsTreeEls { get; set; } = true;

	public bool IsExportElsTreePos { get; set; } = true;

	public bool IsExportCatsTreeParentPos { get; set; } = true;

	public bool IsExportCatsTreeEls { get; set; } = true;

	public bool IsExportUnionTreeParentPos { get; set; } = true;

	public bool IsExportUnionTreeEls { get; set; } = true;

	public List<string> ExportedLocalVars { get; set; } = new List<string>();

	public bool UseDefaultExportTemplate { get; set; } = true;

	public bool AddPricesOfEachLevelInSeparateColumns { get; set; } = true;

	public bool SumPricesOfChildPositionsInSeparateColumns { get; set; } = true;
}
