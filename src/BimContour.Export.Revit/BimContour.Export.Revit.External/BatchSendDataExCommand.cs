using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Interop;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Services.ExportPdf;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels.Destinations;
using BimContour.Export.Revit.Views;
using NLog;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
internal class BatchSendDataExCommand : IExternalCommand
{
	private const int LENGTH_DIGIT_BACKUP_NUMBER = 4;

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		SettingsStorage.Instance.ReadSettings();
		UIApplication application = commandData.Application;
		Autodesk.Revit.ApplicationServices.Application application2 = application.Application;
		Document document = application.ActiveUIDocument?.Document;
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		application2.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
		application.DialogBoxShowing += RevitDialogAutoAnswer.OnDialogBoxShowing;
		Logger currentClassLogger = LogManager.LogFactory.GetCurrentClassLogger();
		try
		{
			string accessToken = SettingsStorage.Instance.Auth.AccessToken;
			if (!string.IsNullOrEmpty(accessToken))
			{
				AuthManager.Instance.AccessToken = accessToken;
				AuthManager.Instance.FetchUserInfo();
			}
			DataProjectModel dataProjectModel = new DataProjectModel();
			ExportDestinationsSelection destinations = new ExportDestinationsSelection();
			FolderPicker folderPicker = new FolderPicker
			{
				InputPath = GetInitialFolderPath()
			};
			List<ModelExportResult> list = new List<ModelExportResult>();
			if (folderPicker.ShowDialog() == true)
			{
				SettingsStorage.Instance.Export.BatchExportPath = folderPicker.ResultPath;
				SettingsStorage.Instance.WriteSettings();
				List<string> list2 = Directory.GetFiles(folderPicker.ResultPath, "*.rvt", SearchOption.AllDirectories).ToList();
				currentClassLogger.Info($"Number of files to export: {list2.Count}");
				list2 = list2.Where((string x) => !IsBackup(x)).ToList();
				currentClassLogger.Info($"Number of files to export: {list2.Count} after removing backup files");
				if (list2.Count == 0)
				{
					MessageBox.Show("Не найдено файлов Revit в этой папке и её подпапках", "BimContourCore");
					return Result.Cancelled;
				}
				if (!AuthManager.Instance.CheckPossibilityToSendModel())
				{
					return Result.Succeeded;
				}
				DestinationSelectionViewModel destinationSelectionViewModel = new DestinationSelectionViewModel();
				if (destinationSelectionViewModel.IsVisible)
				{
					SendDestinationWindow sendDestinationWindow = new SendDestinationWindow(destinationSelectionViewModel);
					new WindowInteropHelper(sendDestinationWindow).Owner = commandData.Application.MainWindowHandle;
					if (sendDestinationWindow.ShowDialog() != true)
					{
						return Result.Cancelled;
					}
					destinations = sendDestinationWindow.Selection ?? new ExportDestinationsSelection();
				}
				bool exportAllSheetsOnBatchExport = RevitExportSettingsReader.ExportAllSheetsOnBatchExport;
				bool exportLinkedSheets = RevitExportSettingsReader.ExportLinkedSheets;
				RevitExportSettings revitExportSettings = RevitExportSettings.Create();
				currentClassLogger.Info("[BATCHEXPORT][RUN][SETTINGS] " + $"files_count={list2.Count}; " + $"export_all_sheets={exportAllSheetsOnBatchExport}; " + $"include_linked_sheets={exportLinkedSheets}; " + revitExportSettings.ToLogString());
				if (exportAllSheetsOnBatchExport)
				{
					PdfExportRunner.EnsurePrinterConfigured(application2);
				}
				bool flag = false;
				Stopwatch stopwatch = new Stopwatch();
				foreach (string item in list2)
				{
					stopwatch.Restart();
					if (!File.Exists(item))
					{
						continue;
					}
					Document document2 = null;
					ProgressManager progressManager = new ProgressManager();
					ModelExportResult modelExportResult = new ModelExportResult
					{
						ModelName = Path.GetFileNameWithoutExtension(item)
					};
					try
					{
						if (document != null && item.Equals(document.PathName))
						{
							flag = true;
							document2 = document;
						}
						else
						{
							flag = false;
							document2 = application2.OpenDocumentFile(new FilePath(item), new OpenOptions
							{
								AllowOpeningLocalByWrongUser = true
							});
						}
						string dataServer = BimContourCoreUrls.Instance.GetDataServer();
						string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
						if (!AuthManager.Instance.CheckPossibilityToSendModel())
						{
							return Result.Succeeded;
						}
						using Transaction transaction = new Transaction(document2, "Создание вида");
						transaction.Start();
						ExportManager exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(document2), new MetadataFactory(document2), new GeometryFactory(document2), progressManager, AuthManager.Instance);
						DataProjectModel dataProject = dataProjectModel;
						exportManager.Process(SettingsStorage.Instance.Export.SaveLocal, sendModel: true, dataProject, SettingsStorage.Instance.Export.LocalPathToSaveExportModel, null, destinations);
						transaction.RollBack();
						if (exportAllSheetsOnBatchExport)
						{
							SendDataExportDialogResult sendDataExportDialogResult = BatchPdfExportOptionsFactory.Create(document2, exportManager, exportLinkedSheets, SettingsStorage.Instance.Export.SheetFilterRules);
							int count = sendDataExportDialogResult.SelectedSheets.Count;
							if (count > 0)
							{
								List<PdfDetail> list3 = PdfExportRunner.ExportSheets(document2, sendDataExportDialogResult);
								modelExportResult.SheetsExported = list3.Count;
								modelExportResult.SheetsFailed = count - list3.Count;
								if (list3.Count > 0)
								{
									PdfExportRunner.UploadPdfFilesZip(modelsServer, list3, DocTitle.Get(document2));
								}
							}
						}
						if (!flag)
						{
							document2?.Close(saveModified: false);
						}
						if (progressManager.IsCanceled)
						{
							currentClassLogger.Warn("Пакетный экспорт прерван пользователем.");
							MessageBox.Show("Пакетный экспорт прерван", "BimContourCore");
							break;
						}
						stopwatch.Stop();
						modelExportResult.ExportStatus = ExportStatus.Success;
						modelExportResult.ElementsCount = exportManager.GetTotalElementCount();
						modelExportResult.ExportDuration = stopwatch.Elapsed;
					}
					catch (Exception ex)
					{
						modelExportResult.ExportStatus = ExportStatus.Failed;
						modelExportResult.Exception = ex;
						stopwatch.Stop();
						currentClassLogger.Error(ex, "Ошибка пакетного экспорта модели {0}: {1}", item, ex.Message);
						currentClassLogger.Error(ex.Message + ex.StackTrace);
						LogManager.SendExternalLog(ex);
						MessageBox.Show(item + ":\n" + ex.Message);
						if (!flag)
						{
							document2?.Close(saveModified: false);
						}
					}
					list.Add(modelExportResult);
				}
				LogBatchExportResults(list, currentClassLogger);
			}
		}
		catch (Exception ex2)
		{
			LogManager.SendExternalLog(ex2);
			currentClassLogger.Error("Ошибка пакетной отправки " + ex2.Message + " " + ex2.StackTrace);
			MessageBox.Show("Ошибка пакетной отправки:\n" + ex2.Message);
		}
		finally
		{
			application2.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
			application.DialogBoxShowing -= RevitDialogAutoAnswer.OnDialogBoxShowing;
		}
		return Result.Succeeded;
	}

	private void LogBatchExportResults(List<ModelExportResult> modelExportResults, Logger logger)
	{
		if (modelExportResults == null || !modelExportResults.Any())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Итоги пакетного экспорта моделей:\n");
		int num = modelExportResults.Count((ModelExportResult r) => r.ExportStatus == ExportStatus.Success);
		int num2 = modelExportResults.Count((ModelExportResult r) => r.ExportStatus == ExportStatus.Failed);
		foreach (ModelExportResult modelExportResult in modelExportResults)
		{
			stringBuilder.AppendLine(modelExportResult.ToLogString(AuthManager.Instance?.SelectedCompany));
		}
		stringBuilder.AppendLine("===============================================");
		stringBuilder.AppendLine($"Всего моделей: {modelExportResults.Count}");
		stringBuilder.AppendLine($"Успешно: {num}");
		stringBuilder.AppendLine($"С ошибками: {num2}");
		string message = stringBuilder.ToString();
		logger.Info(message);
		MessageBox.Show("Пакетный экспорт завершён.\n" + $"Успешно: {num}\n" + $"С ошибками: {num2}", "BimContourCore");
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

	private string GetInitialFolderPath()
	{
		string batchExportPath = SettingsStorage.Instance.Export.BatchExportPath;
		string result = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
		if (!string.IsNullOrWhiteSpace(batchExportPath) && Directory.Exists(batchExportPath))
		{
			result = batchExportPath;
		}
		return result;
	}
}
