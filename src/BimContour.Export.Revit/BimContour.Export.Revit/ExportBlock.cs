using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BimContour.Export.Revit.Models.ExportPdf;

namespace BimContour.Export.Revit;

public class ExportBlock : INotifyPropertyChanged
{
	private bool _overrideGlobalSettings;

	private bool _isWorker;

	private bool _exportAllSheetsOnBatchExport;

	private string _localPathToSaveExportModel = Environment.GetEnvironmentVariable("TMP", EnvironmentVariableTarget.User);

	public const double DefaultMinSolidVolumeToExport = 2.83168466E-06;

	private double _minSolidVolumeToExport = 2.83168466E-06;

	public bool OverrideGlobalSettings
	{
		get
		{
			return _overrideGlobalSettings;
		}
		set
		{
			_overrideGlobalSettings = value;
			OnPropertyChanged("OverrideGlobalSettings");
		}
	}

	public bool IsWorker
	{
		get
		{
			return _isWorker;
		}
		set
		{
			_isWorker = value;
			OnPropertyChanged("IsWorker");
		}
	}

	public bool DeleteDetached { get; set; }

	public bool DeleteUserName { get; set; }

	public bool ExportIFCMaterialsAreaAndVolume { get; set; }

	public bool ExportSolidRebar { get; set; }

	public bool ExportRooms { get; set; }

	public bool ExportMepSpaces { get; set; }

	public bool ExportCurveRebar { get; set; }

	public bool SimplifyComplexGeometry { get; set; }

	public bool ExportRevitLinks { get; set; }

	public bool ExportLinkedSheets { get; set; }

	public bool ExportAllSheetsOnBatchExport
	{
		get
		{
			return _exportAllSheetsOnBatchExport;
		}
		set
		{
			if (_exportAllSheetsOnBatchExport != value)
			{
				_exportAllSheetsOnBatchExport = value;
				OnPropertyChanged("ExportAllSheetsOnBatchExport");
			}
		}
	}

	public List<SheetFilterRule> SheetFilterRules { get; set; } = new List<SheetFilterRule>();

	public bool UseExportParamRules { get; set; }

	public bool ExportElementsRoomBelonging { get; set; }

	public bool ExportEnclosingStructureRoomBelonging { get; set; }

	public bool ExportFamilyInstanceRoomBelonging { get; set; }

	public bool LoadPersonalCompany { get; set; }

	public bool SystemParametersExportFirst { get; set; } = true;

	public bool SaveLocal { get; set; }

	public string BatchExportPath { get; set; } = "";

	public string BatchExportViewName { get; set; } = "BimContourCore";

	public string ModelsDataServer { get; set; } = "http://localhost:4002";

	public double MinSolidVolumeToExport
	{
		get
		{
			return _minSolidVolumeToExport;
		}
		set
		{
			if (!_minSolidVolumeToExport.Equals(value))
			{
				_minSolidVolumeToExport = value;
				OnPropertyChanged("MinSolidVolumeToExport");
			}
		}
	}

	public bool ExportEmptyParameters { get; set; }

	public bool AllowRetryModelSend { get; set; }

	public bool AutoStartEnabled { get; set; }

	public bool ExportCameras { get; set; } = true;

	public bool ExportOnlyVisibleGeometry { get; set; }

	public bool ExportEdges { get; set; } = true;

	public bool ExportMepHighDetail { get; set; }

	public string LocalPathToSaveExportModel
	{
		get
		{
			return _localPathToSaveExportModel;
		}
		set
		{
			_localPathToSaveExportModel = value;
			OnPropertyChanged("LocalPathToSaveExportModel");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
