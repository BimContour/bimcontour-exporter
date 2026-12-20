using System;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class ModelVersion
{
	public Guid ModelId { get; set; }

	public Guid VersionId { get; set; }

	public string Display { get; set; }
}
