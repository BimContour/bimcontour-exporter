using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.Destinations;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class SendDataExportDialogResult
{
	public bool Export2D { get; set; }

	public bool Export3D { get; set; }

	public bool UseDefaultGenerated3D { get; set; }

	public View3D ExportView3D { get; set; }

	public List<ViewSheet> SelectedSheets { get; } = new List<ViewSheet>();

	public Guid? Attach2DToModelVersionId { get; set; }

	public Guid? Attach2DToModelId { get; set; }

	public bool LinkSheetsWith3dModel { get; set; }

	public ExportDestinationsSelection Destinations { get; set; } = new ExportDestinationsSelection();
}
