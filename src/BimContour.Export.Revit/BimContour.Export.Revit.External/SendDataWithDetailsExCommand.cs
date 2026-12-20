using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Forms;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels;
using BimContour.Export.Revit.Views;
using NLog;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SendDataWithDetailsExCommand : IExternalCommand, IExternalBimContourCoreApi
{
	public UIDocument UiDoc;

	public Document Doc { get; set; }

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		UiDoc = commandData.Application.ActiveUIDocument;
		Doc = UiDoc.Document;
		if (!DocumentSaveGuard.EnsureSavedOrShowMessage(Doc))
		{
			return Result.Succeeded;
		}
		bool? flag = new SetMetaModelInfoWindow
		{
			DataContext = MetaModelSettings.Instance
		}.ShowDialog();
		if (flag.HasValue && !flag.Value)
		{
			return Result.Failed;
		}
		Autodesk.Revit.ApplicationServices.Application application = commandData.Application.Application;
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		application.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
		string dataServer = BimContourCoreUrls.Instance.GetDataServer();
		string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
		if (!AuthManager.Instance.CheckPossibilityToSendModel())
		{
			return Result.Succeeded;
		}
		DataProjectModel dataProjectModel = new DataProjectModel();
		LogExportSettings("ribbon", Doc.Title, MetaModelSettings.Instance);
		using Transaction transaction = new Transaction(Doc, "Создание вида");
		transaction.Start();
		ExportManager exportManager = null;
		try
		{
			exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(Doc, UiDoc, MetaModelSettings.Instance), new MetadataFactory(Doc), new GeometryFactory(Doc), new ProgressManager(), AuthManager.Instance);
			ExportManager exportManager2 = exportManager;
			DataProjectModel dataProject = dataProjectModel;
			exportManager2.Process(SettingsStorage.Instance.Export.SaveLocal, sendModel: true, dataProject, SettingsStorage.Instance.Export.LocalPathToSaveExportModel);
		}
		catch (Exception ex)
		{
			System.Windows.Forms.MessageBox.Show(ex.Message ?? "");
		}
		finally
		{
			transaction.RollBack();
		}
		Logger currentClassLogger = LogManager.LogFactory.GetCurrentClassLogger();
		stopwatch.Stop();
		currentClassLogger.Info("Отправлена модель. Имя: " + Doc.Title + "; Компания: " + AuthManager.Instance?.SelectedCompany?.Name + "; " + $"Id компании: {AuthManager.Instance?.SelectedCompany?.Id}; " + $"Количество элементов: {exportManager?.GetTotalElementCount()}; " + $"Общее количество параметров элементов: {exportManager.ParameterCount}; " + $"Время обработки:{stopwatch.Elapsed:hh\\:mm\\:ss};");
		application.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
		return Result.Succeeded;
	}

	public string SaveExportedModelLocal(Autodesk.Revit.ApplicationServices.Application app, Document doc, MetaModelSettings metaModelSetting, string pathToSaveExportedModel = "")
	{
		MetaModelSettings.Instance = metaModelSetting;
		UploadLibraries();
		UiDoc = null;
		Doc = doc;
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		app.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
		string dataServer = BimContourCoreUrls.Instance.GetDataServer();
		string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
		if (!AuthManager.Instance.CheckPossibilityToSendModel())
		{
			return null;
		}
		if (string.IsNullOrEmpty(pathToSaveExportedModel))
		{
			pathToSaveExportedModel = Path.GetTempPath();
		}
		using Transaction transaction = new Transaction(Doc, "Создание вида");
		transaction.Start();
		try
		{
			ExportManager exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(Doc, UiDoc, metaModelSetting), new MetadataFactory(Doc), new GeometryFactory(Doc), new ProgressManager(), AuthManager.Instance);
			exportManager.Process(saveModelLocal: true, sendModel: false, null, pathToSaveExportedModel);
			pathToSaveExportedModel = exportManager.LastSavedModelPath;
		}
		catch (Exception ex)
		{
			System.Windows.Forms.MessageBox.Show(ex.Message ?? "");
		}
		finally
		{
			transaction.RollBack();
		}
		app.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
		return pathToSaveExportedModel;
	}

	public void ChangeSettings(string culture = "", bool callProductionSettingsWindow = false)
	{
		SettingsStorage.Instance.ReadSettings();
		LocalizationManager.Instance.LocalizationProvider = new ResxLocalizationProvider();
		if (string.Equals(culture.ToLowerInvariant(), "ru"))
		{
			LocalizationManager.Instance.CurrentCulture = LocalizationManager.Instance.Cultures.First();
		}
		else
		{
			LocalizationManager.Instance.CurrentCulture = LocalizationManager.Instance.Cultures.Last();
		}
		ChangeSettingsViewModel dataContext = new ChangeSettingsViewModel(SettingsStorage.Instance, callProductionSettingsWindow ? AuthManager.Instance.SelectedCompany : null, isAdmin: false);
		bool? flag = (callProductionSettingsWindow ? ((Window)new ChangeSettingsWindow()) : ((Window)new ChangeSettingsWindowNoAuth
		{
			DataContext = dataContext
		})).ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			SettingsStorage.Instance.WriteSettings();
		}
	}

	public void SendModelWithDetails(Autodesk.Revit.ApplicationServices.Application app, UIDocument uiDoc, MetaModelSettings metaModelSetting)
	{
		MetaModelSettings.Instance = metaModelSetting;
		UploadLibraries();
		UiDoc = uiDoc;
		Doc = uiDoc.Document;
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		app.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
		string dataServer = BimContourCoreUrls.Instance.GetDataServer();
		string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
		if (!AuthManager.Instance.CheckPossibilityToSendModel())
		{
			return;
		}
		using Transaction transaction = new Transaction(Doc, "Создание вида");
		transaction.Start();
		try
		{
			new ExportManager(modelsServer, dataServer, new MetaModelFactory(Doc, UiDoc, metaModelSetting), new MetadataFactory(Doc), new GeometryFactory(Doc), new ProgressManager(), AuthManager.Instance).Process(saveModelLocal: false, sendModel: true);
		}
		catch (Exception ex)
		{
			System.Windows.Forms.MessageBox.Show(ex.Message ?? "");
		}
		finally
		{
			transaction.RollBack();
		}
		app.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
	}

	public void SendModelWithDetails(Autodesk.Revit.ApplicationServices.Application app, Document doc, MetaModelSettings metaModelSetting)
	{
		MetaModelSettings.Instance = metaModelSetting;
		UploadLibraries();
		UiDoc = null;
		Doc = doc;
		FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
		app.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
		string dataServer = BimContourCoreUrls.Instance.GetDataServer();
		string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
		if (!AuthManager.Instance.CheckPossibilityToSendModel())
		{
			return;
		}
		using Transaction transaction = new Transaction(Doc, "Создание вида");
		transaction.Start();
		try
		{
			new ExportManager(modelsServer, dataServer, new MetaModelFactory(Doc, UiDoc, metaModelSetting), new MetadataFactory(Doc), new GeometryFactory(Doc), new ProgressManager(), AuthManager.Instance).Process(saveModelLocal: false, sendModel: true);
		}
		catch (Exception ex)
		{
			System.Windows.Forms.MessageBox.Show(ex.Message ?? "");
		}
		finally
		{
			transaction.RollBack();
		}
		app.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
	}

	private static void LogExportSettings(string source, string modelName, MetaModelSettings metaModelSettings)
	{
		Logger currentClassLogger = LogManager.LogFactory.GetCurrentClassLogger();
		RevitExportSettings revitExportSettings = RevitExportSettings.Create();
		currentClassLogger.Info("[EXPORT][SETTINGS] source=" + source + "; model=" + modelName + "; " + RevitExportSettings.FormatMetaModelSettings(metaModelSettings) + "; " + revitExportSettings.ToLogString());
	}

	private void UploadLibraries()
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		foreach (string item in new List<string> { "NLog.dll" })
		{
			if (File.Exists(item))
			{
				Assembly.LoadFrom(Path.Combine(directoryName, item));
			}
		}
	}
}
