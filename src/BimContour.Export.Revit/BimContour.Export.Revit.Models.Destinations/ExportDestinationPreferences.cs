using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.Destinations;

public class ExportDestinationPreferences
{
	public Dictionary<string, ExportDestinationPath> LastPaths { get; set; } = new Dictionary<string, ExportDestinationPath>();

	public Dictionary<string, ExportDestinationPath> DefaultPaths { get; set; } = new Dictionary<string, ExportDestinationPath>();
}
