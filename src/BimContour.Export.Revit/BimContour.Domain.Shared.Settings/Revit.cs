using System.Collections.Generic;

namespace BimContour.Domain.Shared.Settings;

public class Revit
{
	public bool ExportSolidRebar { get; set; } = true;

	public bool ExportIFCMaterialsAreaAndVolume { get; set; } = true;

	public bool ExportCurveRebar { get; set; } = true;

	public bool SimplifyComplexGeometry { get; set; } = true;

	public bool ExportRevitLinks { get; set; } = true;

	public bool ExportLinkedSheets { get; set; }

	public bool ExportAllSheetsOnBatchExport { get; set; }

	public bool ExportRooms { get; set; } = true;

	public bool ExportMepSpaces { get; set; }

	public bool ExportElementsRoomBelonging { get; set; } = false;

	public bool ExportEnclosingStructureRoomBelonging { get; set; } = true;

	public bool ExportFamilyInstanceRoomBelonging { get; set; } = false;

	public bool UseExportParamsRules { get; set; } = true;

	public List<string> ExportParamsRules { get; set; } = new List<string>();

	public bool SystemParametersExportFirst { get; set; } = true;

	public bool ExportEmptyParameters { get; set; } = true;

	public double MinSolidVolumeToExport { get; set; } = 2.83168466E-06;

	public bool ExportCameras { get; set; } = true;

	public bool ExportOnlyVisibleGeometry { get; set; } = false;

	public bool ExportEdges { get; set; } = false;

	public bool ExportMepHighDetail { get; set; }
}
