using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class ExportView3d
{
	public string Display { get; set; }

	public View3D View { get; set; }
}
