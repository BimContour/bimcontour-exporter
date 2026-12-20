using System.Collections.Generic;

namespace BimContour.Domain.Shared.Settings;

public class Ifc
{
	public bool UseExportParamsRules { get; set; } = true;

	public List<string> ExportParamsRules { get; set; } = new List<string>();
}
