using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services.ExportPdf;
using BimContour.Export.Revit.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using NLog;

namespace BimContour.Export.Revit.Services;

public class ExportByScheduleManager : ObservableValidator
{
	private sealed class AutoExportRunCounters
	{
		public int DueEntities { get; set; }

		public int Sent { get; private set; }

		public int Unchanged { get; private set; }

		public int Failed { get; private set; }

		public int CancelByUser { get; private set; }

		public int SkippedTokenInvalid { get; private set; }

		public int ModelsFinished => Sent + Unchanged + Failed + CancelByUser;

		public void Record(SendResultModel model)
		{
			switch (model.Status)
			{
			case ModelSendStatus.Sent:
				Sent++;
				break;
			case ModelSendStatus.Unchanged:
				Unchanged++;
				break;
			case ModelSendStatus.Failed:
				Failed++;
				break;
			case ModelSendStatus.CancelByUser:
				CancelByUser++;
				break;
			}
		}

		public void RecordTokenSkip()
		{
			SkippedTokenInvalid++;
		}
	}

	private const int LENGTH_DIGIT_BACKUP_NUMBER = 4;

	private static ExportByScheduleManager _instance;

	private Guid _selectedCompanyGuid;

	private int _revitVersion;

	private ILogger _logger;

	public static ExportByScheduleManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ExportByScheduleManager();
			}
			return _instance;
		}
	}

	public bool ExportInProcess { get; set; }

	private ExportByScheduleManager()
	{
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
	}

	public bool IsNeedExport()
	{
		DateTime dateTimeNow = DateTime.UtcNow;
		return BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportEntities.Any((ExportEntity entity) => entity.IsExportActive && entity.NextExportDateTime != default(DateTime) && dateTimeNow > entity.NextExportDateTime);
	}

	public List<ExportEntity> GetNeedExportEntities()
	{
		DateTime dateTimeNow = DateTime.UtcNow;
		return BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportEntities.Where((ExportEntity entity) => entity.IsExportActive && entity.NextExportDateTime != default(DateTime) && dateTimeNow > entity.NextExportDateTime).ToList();
	}

	private bool IsModelChanged(ExportModel model)
	{
		DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(model.Path);
		if (model.ExportDateTimes.Count == 0)
		{
			return true;
		}
		return lastWriteTimeUtc >= model.ExportDateTimes.Last();
	}

	private string ComputeFileHash(string path)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(path);
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
	}

	private void UpdateFolderModels(ExportFolder folder)
	{
		if (!Directory.Exists(folder.Path))
		{
			folder.Models = new ObservableCollection<ExportModel>();
			return;
		}
		SearchOption searchOption = (folder.IncludeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		HashSet<string> hashSet = (from path in Directory.GetFiles(folder.Path, "*.rvt", searchOption).Select(Path.GetFullPath)
			where !IsBackup(path)
			select path).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (ExportModel item in folder.Models.ToList())
		{
			if (!hashSet.Contains(item.Path))
			{
				folder.Models.Remove(item);
			}
		}
		foreach (string filePath in hashSet)
		{
			ExportModel exportModel = folder.Models.FirstOrDefault((ExportModel m) => m.Path == filePath);
			if (exportModel == null)
			{
				ExportModel exportModel2 = new ExportModel(filePath);
				exportModel2.CopyPropertyValuesFromParentFolderToExistModel(folder);
				folder.Models.Add(exportModel2);
			}
			else
			{
				exportModel.CopyPropertyValuesFromParentFolderToExistModel(folder);
			}
		}
	}

	private bool IsBackup(string f)
	{
		if (!Path.GetFileNameWithoutExtension(f).Contains("."))
		{
			return false;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(f);
		int num = fileNameWithoutExtension.LastIndexOf('.');
		if (num < fileNameWithoutExtension.Length - 6)
		{
			return false;
		}
		string value = Regex.Match(fileNameWithoutExtension.Substring(num + 1), "\\d+").Value;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (value.Length != 4)
		{
			return false;
		}
		int num2 = Convert.ToInt16(value);
		if (num2 >= 1)
		{
			return num2 < 10000;
		}
		return false;
	}

	internal void StartExport(UIApplication app)
	{
		string text = Guid.NewGuid().ToString("N");
		AutoExportRunCounters autoExportRunCounters = null;
		_revitVersion = int.Parse(app.Application.VersionNumber);
		SettingsStorage.Instance.ReadSettings();
		_selectedCompanyGuid = SettingsStorage.Instance.Auth.SelectedCompanyId;
		_logger.Info("[AUTOEXPORT][RUN][START] run_id=" + text + "; " + $"revit={_revitVersion}; " + $"company={_selectedCompanyGuid}; " + $"now_utc={DateTime.UtcNow:O}");
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		try
		{
			app.Application.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
			app.DialogBoxShowing += RevitDialogAutoAnswer.OnDialogBoxShowing;
			ExportInProcess = true;
			BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.TryReadSettings(_revitVersion, _selectedCompanyGuid);
			string personalAccessToken = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken;
			_logger.Info("[AUTOEXPORT][AUTH][RUN] run_id=" + text + "; " + $"company={_selectedCompanyGuid}; " + $"token_present={!string.IsNullOrEmpty(personalAccessToken)}");
			RevitExportSettings revitExportSettings = RevitExportSettings.Create();
			_logger.Info("[AUTOEXPORT][RUN][SETTINGS] run_id=" + text + "; " + $"allow_upgrade_from_older_model={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.AllowUpgradeFromOlderModel}; " + revitExportSettings.ToLogString());
			if (string.IsNullOrEmpty(personalAccessToken))
			{
				LogManager.SendExternalLogSendResultAutoExport("Персональный токен не задан в настройках.");
				MessageBox.Show("Персональный токен не задан в настройках.");
				ExportInProcess = false;
				return;
			}
			AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(_selectedCompanyGuid, personalAccessToken).GetAwaiter().GetResult();
			_logger.Info("[AUTOEXPORT][AUTH][RUN] run_id=" + text + "; " + $"company={_selectedCompanyGuid}; " + $"auth_ok={AuthManager.Instance.IsUserCanSendModels}");
			if (!AuthManager.Instance.IsUserCanSendModels)
			{
				LogManager.SendExternalLogSendResultAutoExport("Персональный токен невалидный для выбранной компании и пользователя.");
				MessageBox.Show("Персональный токен невалидный для выбранной компании и пользователя.");
				ExportInProcess = false;
				return;
			}
			autoExportRunCounters = new AutoExportRunCounters();
			PdfExportRunner.EnsurePrinterConfigured(app.Application);
			List<ExportEntity> needExportEntities = GetNeedExportEntities();
			autoExportRunCounters.DueEntities = needExportEntities.Count;
			_logger.Info("[AUTOEXPORT][DUE] run_id=" + text + "; " + $"count={needExportEntities.Count}; " + $"now_utc={DateTime.UtcNow:O}");
			foreach (ExportEntity item in needExportEntities)
			{
				if (item is ExportModel exportModel)
				{
					SendResultModel sendResultModel = new SendResultModel(exportModel.Path);
					AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(_selectedCompanyGuid, personalAccessToken).GetAwaiter().GetResult();
					if (!AuthManager.Instance.IsUserCanSendModels)
					{
						sendResultModel.SetError(ModelSendErrorType.TokenInvalid);
						autoExportRunCounters.RecordTokenSkip();
						_logger.Warn("[AUTOEXPORT][MODEL][SKIP] run_id=" + text + "; reason=token_invalid; path=" + sendResultModel.Path);
						Logging(sendResultModel);
					}
					else
					{
						ProcessModel(exportModel, sendResultModel, app, "Модель", exportModel.Path, autoExportRunCounters);
					}
				}
				else
				{
					if (!(item is ExportFolder exportFolder))
					{
						continue;
					}
					UpdateFolderModels(exportFolder);
					foreach (ExportModel model in exportFolder.Models)
					{
						SendResultModel sendResultModel2 = new SendResultModel(model.Path);
						AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(_selectedCompanyGuid, personalAccessToken).GetAwaiter().GetResult();
						if (!AuthManager.Instance.IsUserCanSendModels)
						{
							sendResultModel2.SetError(ModelSendErrorType.TokenInvalid);
							autoExportRunCounters.RecordTokenSkip();
							_logger.Warn("[AUTOEXPORT][MODEL][SKIP] run_id=" + text + "; reason=token_invalid; path=" + sendResultModel2.Path);
							Logging(sendResultModel2);
						}
						else
						{
							ProcessModel(model, sendResultModel2, app, "Папка", exportFolder.Path, autoExportRunCounters, exportFolder);
						}
					}
					exportFolder.MarkModelAsExported();
					UpdateSettings();
				}
			}
		}
		catch (Exception ex)
		{
			_logger.Error("[AUTOEXPORT][RUN][EX] run_id=" + text + "; message=" + ex.Message);
			_logger.Error(ex.Message + ex.StackTrace);
			LogManager.SendExternalLog(ex);
			MessageBox.Show("Ошибка при отправке модели через автоэкспорт: " + ex.Message + ex.StackTrace);
		}
		finally
		{
			ExportInProcess = false;
			app.Application.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
			app.DialogBoxShowing -= RevitDialogAutoAnswer.OnDialogBoxShowing;
			if (autoExportRunCounters != null)
			{
				_logger.Info("[AUTOEXPORT][RUN][SUMMARY] run_id=" + text + "; " + $"due_entities={autoExportRunCounters.DueEntities}; " + $"sent={autoExportRunCounters.Sent}; " + $"unchanged={autoExportRunCounters.Unchanged}; " + $"failed={autoExportRunCounters.Failed}; " + $"cancel_by_user={autoExportRunCounters.CancelByUser}; " + $"skipped_token_invalid={autoExportRunCounters.SkippedTokenInvalid}; " + $"models_finished={autoExportRunCounters.ModelsFinished}");
			}
			_logger.Info("[AUTOEXPORT][RUN][END] run_id=" + text + "; " + $"now_utc={DateTime.UtcNow:O}");
		}
	}

	private void Logging(SendResultModel sendResultModel)
	{
		string message = sendResultModel.ToString();
		LogLevel logLevel = ((!sendResultModel.ErrorType.HasValue) ? LogLevel.Info : LogLevel.Error);
		LogManager.SendExternalLogSendResultAutoExport(sendResultModel, message, logLevel);
	}

	private void ProcessModel(ExportModel model, SendResultModel sendResultModel, UIApplication app, string initiatorKind, string initiatorSettingsPath, AutoExportRunCounters runSummary = null, ExportEntity destinationSource = null)
	{
		bool isFirstExport = model.ExportDateTimes.Count == 0;
		_logger.Info("[AUTOEXPORT][MODEL][START] path=" + model.Path + "; " + $"next_export_utc={model.NextExportDateTime:O}; " + "last_export_utc=" + ((model.ExportDateTimes.Count > 0) ? model.ExportDateTimes.Last().ToString("O") : "none"));
		if (!File.Exists(model.Path))
		{
			sendResultModel.SetError(ModelSendErrorType.FileDoesNotExist);
			_logger.Warn("[AUTOEXPORT][MODEL][SKIP] reason=file_not_found; path=" + model.Path);
		}
		else
		{
			bool flag = IsModelChanged(model);
			_logger.Info("[AUTOEXPORT][MODEL][CHECK] path=" + model.Path + "; " + $"changed={flag}; " + $"last_write_utc={File.GetLastWriteTimeUtc(model.Path):O}");
			if (flag)
			{
				ExportModel(app, model, sendResultModel, destinationSource);
			}
			else
			{
				sendResultModel.Status = ModelSendStatus.Unchanged;
				_logger.Info("[AUTOEXPORT][MODEL][SKIP] reason=unchanged; path=" + model.Path);
			}
		}
		model.MarkModelAsExported();
		UpdateSettings();
		Logging(sendResultModel);
		runSummary?.Record(sendResultModel);
		_logger.Info("[AUTOEXPORT][MODEL][RESULT] path=" + model.Path + "; " + $"status={sendResultModel.Status}; " + "error=" + (sendResultModel.ErrorType?.ToString() ?? "none") + "; " + $"next_export_utc={model.NextExportDateTime:O}");
		try
		{
			if (File.Exists(model.Path))
			{
				AutoExportHistoryEntry entry = new AutoExportHistoryEntry
				{
					InitiatorKind = initiatorKind,
					InitiatorSettingsPath = (initiatorSettingsPath ?? ""),
					ExportedEntityPath = model.Path,
					ProcessedAtUtc = DateTime.UtcNow,
					NextExportUtc = model.NextExportDateTime,
					FileLastWriteUtc = File.GetLastWriteTimeUtc(model.Path),
					IsFirstExport = isFirstExport,
					Status = sendResultModel.StatusText,
					RevitProcessId = Process.GetCurrentProcess().Id
				};
				AutoExportHistoryStore.Append(_revitVersion, _selectedCompanyGuid, entry);
			}
		}
		catch (Exception exception)
		{
			_logger.Error(exception, "[AUTOEXPORT][HISTORY][ENTRY][EX] не удалось подготовить или записать журнал (Revit {0}, компания {1}, путь {2}).", _revitVersion, _selectedCompanyGuid, model.Path);
		}
	}

	private void UpdateSettings()
	{
		BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.WriteSettings(_revitVersion, _selectedCompanyGuid);
	}

	private void UpdateExportTime(ExportEntity entity)
	{
	}

	public bool ExportModel(UIApplication app, ExportModel exportModel, SendResultModel sendResultModel, ExportEntity destinationSource = null)
	{
		try
		{
			int num = int.Parse(app.Application.VersionNumber);
			int num2 = int.Parse(BasicFileInfo.Extract(exportModel.Path).Format.Replace("Revit ", ""));
			_logger.Info("[AUTOEXPORT][MODEL][VERSION_CHECK] path=" + exportModel.Path + "; " + $"opened_revit={num}; " + $"model_revit={num2}; " + $"allow_upgrade_from_older_model={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.AllowUpgradeFromOlderModel}");
			if (num2 > num)
			{
				sendResultModel.SetError(ModelSendErrorType.ModelVersionMoreThanCurrentRevit);
				_logger.Warn("[AUTOEXPORT][MODEL][SKIP] reason=model_version_more_than_current_revit; path=" + exportModel.Path + "; " + $"opened_revit={num}; " + $"model_revit={num2}");
				return false;
			}
			if (num > num2 && !BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.AllowUpgradeFromOlderModel)
			{
				sendResultModel.SetError(ModelSendErrorType.ModelVersionLowerThanCurrentRevit);
				_logger.Warn("[AUTOEXPORT][MODEL][SKIP] reason=model_version_lower_than_current_revit; path=" + exportModel.Path + "; " + $"opened_revit={num}; " + $"model_revit={num2}; " + $"allow_upgrade_from_older_model={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.AllowUpgradeFromOlderModel}");
				return false;
			}
			Document document = null;
			bool flag = false;
			foreach (Document document2 in app.Application.Documents)
			{
				if (string.Equals(document2.PathName, exportModel.Path, StringComparison.OrdinalIgnoreCase))
				{
					document = document2;
					flag = true;
				}
			}
			try
			{
				if (document == null)
				{
					document = app.Application.OpenDocumentFile(exportModel.Path);
				}
			}
			catch (Exception)
			{
				sendResultModel.SetError(ModelSendErrorType.FileOpenedInAnotherRevit);
				return false;
			}
			bool flag2 = Instance.Export(document, exportModel, sendResultModel, destinationSource);
			if (!flag)
			{
				document.Close(saveModified: false);
			}
			document = null;
			GC.Collect();
			GC.WaitForPendingFinalizers();
			if (flag2)
			{
				sendResultModel.Status = ModelSendStatus.Sent;
				return true;
			}
		}
		catch (Exception exception)
		{
			sendResultModel.SetException(exception);
		}
		return false;
	}

	public bool Export(Document doc, ExportModel model, SendResultModel sendResultModel, ExportEntity destinationSource = null)
	{
		DataProjectModel dataProject = new DataProjectModel();
		ExportEntity exportEntity = destinationSource ?? model;
		ProgressManager progressManager = new ProgressManager();
		string accessToken = AuthManager.Instance.AccessToken;
		using Transaction transaction = new Transaction(doc, "Создание вида");
		try
		{
			string dataServer = BimContourCoreUrls.Instance.GetDataServer();
			string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
			_ = doc.Title;
			string personalAccessToken = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken;
			if (AuthManager.Instance.SelectedCompany == null && !AuthManager.Instance.FetchSelectedCompanyByPersonalToken(personalAccessToken))
			{
				MessageBox.Show("Не удалось получить настройки компании для пользователя");
				_logger.Error("Не удалось получить компанию из файла конфига для пользователя");
				return false;
			}
			AuthManager.Instance.AccessToken = personalAccessToken;
			transaction.Start();
			ExportManager exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(doc), new MetadataFactory(doc), new GeometryFactory(doc), progressManager, AuthManager.Instance);
			exportManager.Process(SettingsStorage.Instance.Export.SaveLocal, sendModel: true, dataProject, null, null, new ExportDestinationsSelection
			{
				Value = (exportEntity.ValueDestination ?? ExportDestinationPath.Empty),
				Control = (exportEntity.ControlDestination ?? ExportDestinationPath.Empty)
			});
			transaction.RollBack();
			if (progressManager.IsCanceled)
			{
				sendResultModel.Status = ModelSendStatus.CancelByUser;
				return false;
			}
			TryExportSheets(doc, model, exportManager, modelsServer);
			return true;
		}
		catch (Exception exception)
		{
			if (transaction.GetStatus() == TransactionStatus.Started)
			{
				transaction.RollBack();
			}
			sendResultModel.SetException(exception);
			return false;
		}
		finally
		{
			AuthManager.Instance.AccessToken = accessToken;
		}
	}

	private void TryExportSheets(Document doc, ExportModel model, ExportManager exMan, string modelServer)
	{
		if (!model.ExportSheets)
		{
			return;
		}
		try
		{
			bool exportLinkedSheets = RevitExportSettingsReader.ExportLinkedSheets;
			SendDataExportDialogResult sendDataExportDialogResult = BatchPdfExportOptionsFactory.Create(doc, exMan, exportLinkedSheets, model.SheetFilterRules);
			int count = sendDataExportDialogResult.SelectedSheets.Count;
			if (count == 0)
			{
				_logger.Info("[AUTOEXPORT][SHEETS][SKIP] path=" + model.Path + "; reason=no_sheets");
				return;
			}
			List<PdfDetail> list = PdfExportRunner.ExportSheets(doc, sendDataExportDialogResult);
			if (list.Count > 0)
			{
				PdfExportRunner.UploadPdfFilesZip(modelServer, list, DocTitle.Get(doc));
			}
			_logger.Info("[AUTOEXPORT][SHEETS][DONE] path=" + model.Path + "; " + $"exported={list.Count}; " + $"failed={count - list.Count}; " + $"include_linked={exportLinkedSheets}");
		}
		catch (Exception exception)
		{
			_logger.Warn(exception, "[AUTOEXPORT][SHEETS][EX] path={0}", model.Path);
		}
	}
}
