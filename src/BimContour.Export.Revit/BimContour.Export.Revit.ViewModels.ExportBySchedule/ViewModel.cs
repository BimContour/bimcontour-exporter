using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.Enums.Autoexport;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Services.Destinations;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels.Destinations;
using BimContour.Export.Revit.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using NLog;

namespace BimContour.Export.Revit.ViewModels.ExportBySchedule;

internal class ViewModel : ObservableValidator
{
	private readonly ILogger _logger = LogManager.LogFactory.GetCurrentClassLogger();

	[ObservableProperty]
	public string errorTokenMessage;

	[ObservableProperty]
	private bool isEditingToken;

	[ObservableProperty]
	private bool isUserCanSendModel;

	private int _revitVersion;

	private Guid _selectedCompanyGuid;

	private string _previousToken;

	private readonly IReadOnlyList<string> _sheetParameterNames;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<Popup>? closeDaysPopupCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? addModelCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? addFolderCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? configureDestinationsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? deleteExportEntityCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? editSheetFilterRulesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showAutoExportHistoryCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? cancelCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? saveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? copyPathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? editPathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? editTokenCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? confirmEditTokenCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? cancelEditTokenCommand;

	public Settings Settings { get; set; } = Settings.Instance;

	public ChangeSettingsExportByScheduleWindow View { get; set; }

	public ObservableCollection<ExportFrequency> ExportFrequencies { get; } = new ObservableCollection<ExportFrequency>
	{
		ExportFrequency.Daily,
		ExportFrequency.Weekly,
		ExportFrequency.Monthly
	};

	public ObservableCollection<int> MonthDays { get; } = new ObservableCollection<int>();

	public bool IsAdmin { get; private set; }

	public bool IsAutoExportHistoryEnabled { get; }

	public bool ShowDestinationSettingsButton { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ErrorTokenMessage
	{
		get
		{
			return errorTokenMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(errorTokenMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ErrorTokenMessage);
				errorTokenMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ErrorTokenMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsEditingToken
	{
		get
		{
			return isEditingToken;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isEditingToken, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEditingToken);
				isEditingToken = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEditingToken);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUserCanSendModel
	{
		get
		{
			return isUserCanSendModel;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isUserCanSendModel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUserCanSendModel);
				isUserCanSendModel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUserCanSendModel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<Popup> CloseDaysPopupCommand => closeDaysPopupCommand ?? (closeDaysPopupCommand = new RelayCommand<Popup>(CloseDaysPopup));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AddModelCommand => addModelCommand ?? (addModelCommand = new RelayCommand(AddModel));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AddFolderCommand => addFolderCommand ?? (addFolderCommand = new RelayCommand(AddFolder));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> ConfigureDestinationsCommand => configureDestinationsCommand ?? (configureDestinationsCommand = new RelayCommand<object>(ConfigureDestinations));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> DeleteExportEntityCommand => deleteExportEntityCommand ?? (deleteExportEntityCommand = new RelayCommand<object>(DeleteExportEntity));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> EditSheetFilterRulesCommand => editSheetFilterRulesCommand ?? (editSheetFilterRulesCommand = new RelayCommand<object>(EditSheetFilterRules));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowAutoExportHistoryCommand => showAutoExportHistoryCommand ?? (showAutoExportHistoryCommand = new RelayCommand(ShowAutoExportHistory));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CancelCommand => cancelCommand ?? (cancelCommand = new RelayCommand(Cancel));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SaveCommand => saveCommand ?? (saveCommand = new RelayCommand(Save));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> CopyPathCommand => copyPathCommand ?? (copyPathCommand = new RelayCommand<object>(CopyPath));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> EditPathCommand => editPathCommand ?? (editPathCommand = new RelayCommand<object>(EditPath));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand EditTokenCommand => editTokenCommand ?? (editTokenCommand = new RelayCommand(EditToken));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ConfirmEditTokenCommand => confirmEditTokenCommand ?? (confirmEditTokenCommand = new RelayCommand(ConfirmEditToken));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CancelEditTokenCommand => cancelEditTokenCommand ?? (cancelEditTokenCommand = new RelayCommand(CancelEditToken));

	public ViewModel(ChangeSettingsExportByScheduleWindow view, int revitVersion, Guid selectedCompanyGuid, bool isAdmin, IEnumerable<string> sheetParameterNames = null)
	{
		View = view;
		_revitVersion = revitVersion;
		IsAdmin = isAdmin;
		_selectedCompanyGuid = selectedCompanyGuid;
		IsAutoExportHistoryEnabled = selectedCompanyGuid != Guid.Empty;
		AvailableExportServices availableExportServices = ExportDestinationLicenseService.Resolve();
		ShowDestinationSettingsButton = availableExportServices.Control || availableExportServices.Value;
		_sheetParameterNames = sheetParameterNames?.ToList() ?? new List<string>();
		string personalAccessToken = Settings.Instance.PersonalAccessToken;
		if (!string.IsNullOrEmpty(personalAccessToken) && _selectedCompanyGuid != Guid.Empty)
		{
			CheckIsUserCanSendModel(personalAccessToken);
		}
		for (int i = 1; i <= 31; i++)
		{
			MonthDays.Add(i);
		}
		_logger.Info("[AUTOEXPORT][USERCFG][VM_INIT] " + $"revit={_revitVersion}; " + $"company={_selectedCompanyGuid}; " + $"entities={Settings.ExportEntities?.Count ?? 0}; " + $"global_active={Settings.ExportByScheduleIsActive}; " + $"token_present={!string.IsNullOrEmpty(Settings.PersonalAccessToken)}");
	}

	[RelayCommand]
	public void CloseDaysPopup(Popup popup)
	{
	}

	[RelayCommand]
	public void AddModel()
	{
		string text = SelectFile();
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (IsPathAlreadyAdded(text))
			{
				MessageBox.Show("Этот файл уже добавлен.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (!string.IsNullOrWhiteSpace(text))
			{
				ExportModel item = new ExportModel(text);
				Settings.Instance.ExportEntities.Add(item);
				_logger.Info("[AUTOEXPORT][USERCFG][ADD_MODEL] path=" + text + "; " + $"entities={Settings.ExportEntities.Count}");
			}
		}
	}

	[RelayCommand]
	public void AddFolder()
	{
		string text = SelectFolder();
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (IsPathAlreadyAdded(text))
			{
				MessageBox.Show("Эта папка уже добавлена.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else if (!string.IsNullOrWhiteSpace(text))
			{
				ExportFolder item = new ExportFolder(text);
				Settings.Instance.ExportEntities.Add(item);
				_logger.Info("[AUTOEXPORT][USERCFG][ADD_FOLDER] path=" + text + "; " + $"entities={Settings.ExportEntities.Count}");
			}
		}
	}

	[RelayCommand]
	public void ConfigureDestinations(object entity)
	{
		if (!(entity is ExportEntity exportEntity) || !ShowDestinationSettingsButton)
		{
			return;
		}
		DestinationSelectionViewModel destinationSelectionViewModel = new DestinationSelectionViewModel((exportEntity is ExportModel) ? Path.GetFileNameWithoutExtension(exportEntity.Path) : null);
		if (destinationSelectionViewModel.IsVisible)
		{
			destinationSelectionViewModel.ApplyPaths(exportEntity.ControlDestination, exportEntity.ValueDestination);
			string confirmButtonText = (LocalizationManager.Instance.Localize("SettingsSave") as string) ?? "Сохранить";
			SendDestinationWindow sendDestinationWindow = new SendDestinationWindow(destinationSelectionViewModel, confirmButtonText)
			{
				Owner = View
			};
			if (sendDestinationWindow.ShowDialog() == true && sendDestinationWindow.Selection != null)
			{
				exportEntity.ControlDestination = sendDestinationWindow.Selection.Control?.Clone() ?? ExportDestinationPath.Empty;
				exportEntity.ValueDestination = sendDestinationWindow.Selection.Value?.Clone() ?? ExportDestinationPath.Empty;
			}
		}
	}

	[RelayCommand]
	public void DeleteExportEntity(object entity)
	{
		if (entity is ExportEntity exportEntity && MessageBox.Show("Вы уверены, что хотите удалить этот путь?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
		{
			Settings.ExportEntities.Remove(exportEntity);
			_logger.Info("[AUTOEXPORT][USERCFG][DELETE_ENTITY] path=" + exportEntity.Path + "; " + $"entities={Settings.ExportEntities.Count}");
		}
	}

	[RelayCommand]
	public void EditSheetFilterRules(object entity)
	{
		if (entity is ExportEntity exportEntity)
		{
			SheetFilterSettingsWindowViewModel sheetFilterSettingsWindowViewModel = new SheetFilterSettingsWindowViewModel(exportEntity.SheetFilterRules, _sheetParameterNames, exportEntity.ExportSheets, SheetFilterSettingsContext.ScheduleExport);
			if (new SheetFilterSettingsWindow
			{
				Owner = View,
				DataContext = sheetFilterSettingsWindowViewModel
			}.ShowDialog() == true)
			{
				sheetFilterSettingsWindowViewModel.ApplyTo(exportEntity);
				_logger.Info("[AUTOEXPORT][USERCFG][SHEET_FILTER] path=" + exportEntity.Path + "; " + $"rules={exportEntity.SheetFilterRules?.Count ?? 0}; " + $"has_rules={exportEntity.HasSheetFilterRules}");
			}
		}
	}

	[RelayCommand]
	public void ShowAutoExportHistory()
	{
		if (IsAutoExportHistoryEnabled)
		{
			AutoExportHistoryWindow autoExportHistoryWindow = new AutoExportHistoryWindow(new AutoExportHistoryViewModel(_revitVersion, _selectedCompanyGuid));
			autoExportHistoryWindow.Owner = View;
			autoExportHistoryWindow.ShowDialog();
		}
	}

	[RelayCommand]
	public void Cancel()
	{
		View.Close();
	}

	[RelayCommand]
	public void Save()
	{
		_logger.Info("[AUTOEXPORT][USERCFG][SAVE] " + $"company={_selectedCompanyGuid}; " + $"global_active={Settings.ExportByScheduleIsActive}; " + $"entities={Settings.ExportEntities.Count}; " + $"token_present={!string.IsNullOrEmpty(Settings.PersonalAccessToken)}");
		foreach (ExportEntity exportEntity in Settings.ExportEntities)
		{
			_logger.Info("[AUTOEXPORT][USERCFG][ENTITY] path=" + exportEntity.Path + "; " + $"active={exportEntity.IsExportActive}; " + $"export_sheets={exportEntity.ExportSheets}; " + $"frequency={exportEntity.Frequency}; " + $"interval={exportEntity.Interval}; " + $"time_utc={exportEntity.TimeOfSent}; " + $"next_export_utc={exportEntity.NextExportDateTime:O}");
		}
		View.DialogResult = true;
		Settings.WriteSettings(_revitVersion, _selectedCompanyGuid);
		View.Close();
	}

	[RelayCommand]
	public void CopyPath(object entity)
	{
		if (entity is ExportEntity exportEntity)
		{
			Clipboard.SetText(exportEntity.Path);
		}
	}

	[RelayCommand]
	public void EditPath(object entity)
	{
		if (entity is ExportFolder exportFolder)
		{
			string path = exportFolder.Path;
			string text = SelectFolder();
			if (!string.IsNullOrWhiteSpace(text) && path != text)
			{
				exportFolder.Path = text;
				_logger.Info("[AUTOEXPORT][USERCFG][EDIT_PATH] entity=folder; old_path=" + path + "; new_path=" + text);
			}
		}
		else if (entity is ExportModel exportModel)
		{
			string path2 = exportModel.Path;
			string text2 = SelectFile();
			if (!string.IsNullOrWhiteSpace(text2) && path2 != text2)
			{
				exportModel.Path = text2;
				_logger.Info("[AUTOEXPORT][USERCFG][EDIT_PATH] entity=model; old_path=" + path2 + "; new_path=" + text2);
			}
		}
	}

	[RelayCommand]
	public void EditToken()
	{
		_previousToken = Settings.PersonalAccessToken;
		IsEditingToken = true;
		_logger.Info("[AUTOEXPORT][USERCFG][TOKEN_EDIT_START] " + $"token_present={!string.IsNullOrEmpty(_previousToken)}");
	}

	[RelayCommand]
	public void ConfirmEditToken()
	{
		if (View?.PersonalTokenPasswordBox != null)
		{
			Settings.PersonalAccessToken = View.PersonalTokenPasswordBox.Password ?? string.Empty;
		}
		_ = Settings.PersonalAccessToken;
		IsEditingToken = false;
		_logger.Info("[AUTOEXPORT][USERCFG][TOKEN_EDIT_CONFIRM] " + $"token_present={!string.IsNullOrEmpty(Settings.PersonalAccessToken)}");
		CheckIsUserCanSendModel(Settings.Instance.PersonalAccessToken);
	}

	[RelayCommand]
	public void CancelEditToken()
	{
		IsEditingToken = false;
		Settings.PersonalAccessToken = _previousToken;
		_logger.Info("[AUTOEXPORT][USERCFG][TOKEN_EDIT_CANCEL] " + $"restored_token_present={!string.IsNullOrEmpty(Settings.PersonalAccessToken)}");
	}

	private async void CheckIsUserCanSendModel(string token)
	{
		IsUserCanSendModel = await AuthManager.Instance.CheckAuthByPersonalToken(_selectedCompanyGuid, token);
		AuthManager.Instance.IsUserCanSendModels = IsUserCanSendModel;
		_logger.Info("[AUTOEXPORT][USERCFG][TOKEN_CHECK_RESULT] " + $"company={_selectedCompanyGuid}; " + $"token_present={!string.IsNullOrEmpty(token)}; " + $"auth_ok={IsUserCanSendModel}");
		if (!IsUserCanSendModel)
		{
			ErrorTokenMessage = "Введите корректный токен";
		}
		else
		{
			ErrorTokenMessage = "";
		}
		if (string.IsNullOrEmpty(token))
		{
			ErrorTokenMessage = "Введите корректный токен";
		}
	}

	private bool IsPathAlreadyAdded(string path)
	{
		return Settings.ExportEntities.Any((ExportEntity e) => string.Equals(e.Path.TrimEnd('\\', '/'), path.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase));
	}

	private string SelectFolder()
	{
		FolderPicker folderPicker = new FolderPicker();
		bool? flag = folderPicker.ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			string resultPath = folderPicker.ResultPath;
			if (!Directory.Exists(resultPath))
			{
				MessageBox.Show("Такой папки не существует", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return null;
			}
			return resultPath;
		}
		return null;
	}

	private string SelectFile()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = "Выберите Revit-модель",
			Filter = "Revit модели (*.rvt)|*.rvt",
			CheckFileExists = true,
			Multiselect = false
		};
		if (openFileDialog.ShowDialog() == true)
		{
			string fileName = openFileDialog.FileName;
			if (!File.Exists(fileName))
			{
				MessageBox.Show("Такого файла не существует", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return null;
			}
			if (!Path.GetExtension(fileName).Equals(".rvt", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Расширение файла может быть только rvt", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return null;
			}
			return fileName;
		}
		return null;
	}
}
