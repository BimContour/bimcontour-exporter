using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Windows.Interop;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Services.ExportPdf;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels.SendData;
using BimContour.Export.Revit.Views;
using NLog;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SendDataExCommand : IExternalCommand
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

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
		SendDataOptionsViewModel sendDataOptionsViewModel = new SendDataOptionsViewModel(Doc, UiDoc, modelsServer);
		SendDataOptionsWindow sendDataOptionsWindow = new SendDataOptionsWindow(sendDataOptionsViewModel);
		new WindowInteropHelper(sendDataOptionsWindow).Owner = commandData.Application.MainWindowHandle;
		sendDataOptionsWindow.ShowDialog();
		if (sendDataOptionsWindow.DialogResult != true || sendDataOptionsViewModel.DialogResult == null)
		{
			application.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
			return Result.Succeeded;
		}
		SendDataExportDialogResult dialogResult = sendDataOptionsViewModel.DialogResult;
		RevitExportSettings revitExportSettings = RevitExportSettings.Create();
		Logger.Info("[EXPORT][SETTINGS] model=" + Doc.Title + "; " + RevitExportSettings.FormatSendDialogOptions(dialogResult) + "; " + revitExportSettings.ToLogString());
		ExportManager exportManager = null;
		try
		{
			if (dialogResult.Export3D)
			{
				using Transaction transaction = new Transaction(Doc, "Создание вида");
				transaction.Start();
				try
				{
					View3D view3D = (dialogResult.UseDefaultGenerated3D ? null : dialogResult.ExportView3D);
					exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(Doc, UiDoc, null, view3D, dialogResult.UseDefaultGenerated3D), new MetadataFactory(Doc, view3D ?? MetaModelFactory.DefaultView3D), new GeometryFactory(Doc, MetaModelFactory.DefaultView3D), new ProgressManager(), AuthManager.Instance);
					ExportManager exportManager2 = exportManager;
					DataProjectModel dataProject = dataProjectModel;
					exportManager2.Process(SettingsStorage.Instance.Export.SaveLocal, sendModel: true, dataProject, SettingsStorage.Instance.Export.LocalPathToSaveExportModel, null, dialogResult.Destinations);
				}
				finally
				{
					transaction.RollBack();
				}
			}
			if (dialogResult.Export2D)
			{
				if (dialogResult.LinkSheetsWith3dModel && dialogResult.Export3D)
				{
					dialogResult.Attach2DToModelVersionId = exportManager.ModelVersionGuid;
					dialogResult.Attach2DToModelId = exportManager.ModelGuid;
				}
				PdfExportRunner.EnsurePrinterConfigured(Doc.Application);
				List<PdfDetail> list = PdfExportRunner.ExportSheets(Doc, dialogResult);
				if (list.Count > 0)
				{
					PdfExportRunner.UploadPdfFilesZip(modelsServer, list, DocTitle.Get(Doc));
				}
			}
		}
		catch (Exception ex)
		{
			LogManager.LogFactory.GetCurrentClassLogger().Error(ex.Message + ex.StackTrace);
			LogManager.SendExternalLog(ex);
			MessageBox.Show(ex.Message ?? "");
		}
		stopwatch.Stop();
		Logger.Info("Отправка данных. Модель: {0}; компания: {1}; элементов: {2}; метаданные Кб: {3}; параметров: {4}; время: {5}; 2D: {6}; 3D: {7}", Doc.Title, AuthManager.Instance?.SelectedCompany?.Id, exportManager?.GetTotalElementCount(), exportManager?.MetaDataFileSize, exportManager?.ParameterCount, stopwatch.Elapsed.ToString("hh\\:mm\\:ss"), dialogResult.Export2D, dialogResult.Export3D);
		application.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
		return Result.Succeeded;
	}
}
