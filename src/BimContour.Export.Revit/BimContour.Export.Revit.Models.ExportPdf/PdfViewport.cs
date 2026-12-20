using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class PdfViewport
{
	public int Scale { get; set; }

	public float[] RotateMatrix { get; set; }

	public List<PointForMatching> PointsForMatching { get; set; }

	public string Name { get; set; }

	public ViewportType Type { get; set; }
}
