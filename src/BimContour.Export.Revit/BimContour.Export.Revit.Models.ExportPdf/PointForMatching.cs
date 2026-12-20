using System.Numerics;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class PointForMatching
{
	public Vector3 Point3d { get; set; }

	public PdfPointDto PdfPoint { get; set; }

	[JsonIgnore]
	public XYZ PointOnSheet { get; set; }

	[JsonIgnore]
	public XYZ RevitPoint { get; set; }
}
