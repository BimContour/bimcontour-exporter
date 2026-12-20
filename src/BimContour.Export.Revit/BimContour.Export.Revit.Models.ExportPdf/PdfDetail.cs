using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class PdfDetail
{
	[JsonIgnore]
	public string PdfPath { get; set; }

	public string Format { get; set; } = "RSH";

	public string Model { get; set; }

	public string RevitModelName { get; set; }

	public List<PdfViewport> Viewports { get; set; } = new List<PdfViewport>();

	public Guid? MetaModelVersionId { get; set; }

	public Guid? MetaModelId { get; set; }
}
