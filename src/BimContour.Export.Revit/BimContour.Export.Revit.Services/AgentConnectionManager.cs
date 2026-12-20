using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Dtos;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Utils;
using Microsoft.AspNetCore.Http.Connections.Client;
using Microsoft.AspNetCore.SignalR.Client;
using NLog;
using Newtonsoft.Json;
using Revit.Async;

namespace BimContour.Export.Revit.Services;

public class AgentConnectionManager
{
	private ProgressManager _currentPm;

	private bool _personalAccessTokenChecked;

	private readonly Logger _logger = LogManager.LogFactory.GetCurrentClassLogger();

	private int _retryConnectCount;

	private HubConnection _connection;

	private List<int> list = new List<int>();

	private string _serverAdress;

	private string _revitVersion;

	private bool _isCurrentModelLocal;

	private Guid UniqueWorkerId { get; set; }

	public Guid CurrentJobId { get; set; }

	private string AccessToken { get; set; }

	public Guid LastExportedModelVersionId { get; set; }

	public Guid LastExportModelId { get; set; }

	public static AgentConnectionManager Instance { get; } = new AgentConnectionManager();

	public bool IsBusy { get; set; }

	public bool IsOnline
	{
		get
		{
			HubConnection connection = _connection;
			if (connection == null)
			{
				return false;
			}
			return connection.State == HubConnectionState.Connected;
		}
	}

	private void CreateOrReadUniqueWorkerId()
	{
		UniqueWorkerId = Guid.NewGuid();
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore\\Revit\\WorkerIDs\\");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, $"{UniqueWorkerId}.{_revitVersion}"), Process.GetCurrentProcess().Id.ToString());
		}
		catch (Exception exception)
		{
			_logger.Warn(exception, "Failed to persist worker id file; continuing with in-memory id.");
		}
	}

	public async Task Connect(string serverAdress, string revitVersion)
	{
		if (IsOnline)
		{
			return;
		}
		try
		{
			_revitVersion = revitVersion;
			CreateOrReadUniqueWorkerId();
			_serverAdress = serverAdress;
			_logger.Info("Build connection to coordinator, server adress: {uri}", serverAdress);
			AccessToken = AuthManager.Instance.AccessToken;
			if (!string.IsNullOrEmpty(SettingsStorage.Instance.Auth.PersonalAccessToken) && !_personalAccessTokenChecked && await AuthManager.Instance.CheckAuthByPersonalToken(AuthManager.Instance.GetCompanyId(), SettingsStorage.Instance.Auth.PersonalAccessToken))
			{
				AccessToken = SettingsStorage.Instance.Auth.PersonalAccessToken;
				AuthManager.Instance.AccessToken = SettingsStorage.Instance.Auth.PersonalAccessToken;
			}
			_connection = new HubConnectionBuilder().WithUrl(serverAdress, (HttpConnectionOptions options) =>
			{
				options.AccessTokenProvider = () => Task.FromResult(AccessToken);
			}).Build();
			_connection.On("StartExport", (Action<string>)StartExport);
			_connection.On("CancelExport", (Action<string>)CancelExport);
			_connection.On("ShutdownWorker", (Action)ShutdownWorker);
			_connection.Closed += async (Exception? exception) =>
			{
				if (exception == null)
				{
					_logger.Error("Connection closed without error.");
					Console.WriteLine("Connection closed without error.");
				}
				else
				{
					_logger.Error("Connection closed due to an error: {exception}", exception);
					Console.WriteLine($"Connection closed due to an error: {exception}");
					await Task.Delay(TimeSpan.FromSeconds(2.0));
					if (_retryConnectCount < 5)
					{
						_retryConnectCount++;
						await Connect(_serverAdress, _revitVersion);
					}
				}
			};
			_logger.Info("Starting connection to coordinator, server adress: {uri}", serverAdress);
			_connection.StartAsync().GetAwaiter().GetResult();
			WorkerOnline(revitVersion);
		}
		catch (Exception ex)
		{
			_logger.Error("Can't connect to server {uri}: {exception}", serverAdress, ex);
			if (_retryConnectCount < 5)
			{
				_retryConnectCount++;
				Close();
				Thread.Sleep(TimeSpan.FromSeconds(1.0));
				await Connect(_serverAdress, _revitVersion);
				return;
			}
			_retryConnectCount = 0;
			MessageBox.Show("Не удалось подключиться к службе BimContourCoreRevitAgent и серверу координатора " + ex.Message);
		}
	}

	public void Close()
	{
		try
		{
			_logger.Error("Close connection");
			_connection?.DisposeAsync();
		}
		catch (Exception)
		{
		}
		finally
		{
			_connection = null;
		}
	}

	public void WorkerOnline(string revitVersion)
	{
		_logger.Info("Send request to coordinator, method: WorkerOnline, revitVersion: {revitVersion}", revitVersion);
		try
		{
			if (AuthManager.Instance.SelectedCompany.Id == Guid.Empty)
			{
				throw new ArgumentException("Company Guid is empty");
			}
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerOnline", revitVersion, AuthManager.Instance.SelectedCompany.Id, AccessToken, UniqueWorkerId.ToString(), Process.GetCurrentProcess().Id).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	private async void ShutdownWorker()
	{
		_logger.Info("Received ShutdownWorker request from agent");
		try
		{
			if (IsBusy)
			{
				_currentPm?.Stop();
			}
			Close();
			await RevitTask.RunAsync((UIApplication app) =>
			{
				try
				{
					Process.GetCurrentProcess().Kill();
				}
				catch (Exception exception2)
				{
					_logger.Error(exception2, "Failed to exit Revit process on ShutdownWorker");
				}
			});
		}
		catch (Exception exception)
		{
			_logger.Error(exception, "ShutdownWorker failed");
			try
			{
				Process.GetCurrentProcess().Kill();
			}
			catch
			{
			}
		}
	}

	public void WorkerSendJobStatus(ExportJobStatusValue status)
	{
		_logger.Info("Send request to coordinator, method: WorkerSendJobStatus, CurrentJobId: {CurrentJobId}, Current Status: {status}", CurrentJobId, status);
		try
		{
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerSendJobStatus", CurrentJobId.ToString(), status).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void WorkerSendJobProgress(int progress)
	{
		_logger.Info("Send request to coordinator, method: WorkerSendJobProgress, CurrentJobId: {CurrentJobId}, Current Progress {progress}", CurrentJobId, progress);
		try
		{
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerSendJobProgress", CurrentJobId.ToString(), progress).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void WorkerSendJobModelVersion()
	{
		_logger.Info("Send request to coordinator, method: WorkerSendJobModelVersion, CurrentJobId: {CurrentJobId}, Model Version Id {modelVersionId}", CurrentJobId, LastExportedModelVersionId);
		try
		{
			if (IsOnline && LastExportedModelVersionId != Guid.Empty)
			{
				_connection.InvokeAsync("WorkerSendJobModelVersion", CurrentJobId.ToString(), LastExportedModelVersionId.ToString(), LastExportModelId.ToString());
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void WorkerSetBusyStatus()
	{
		IsBusy = true;
		_logger.Info("Send request to coordinator, method: WorkerSetBusyStatus, CurrentJobId: {CurrentJobId}", CurrentJobId);
		try
		{
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerSetBusyStatus", CurrentJobId.ToString()).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void WorkerUnsetBusyStatus()
	{
		IsBusy = false;
		_logger.Info("Send request to coordinator, method: WorkerUnsetBusyStatus, CurrentJobId: {CurrentJobId}", CurrentJobId);
		try
		{
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerUnsetBusyStatus", CurrentJobId.ToString()).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void WorkerSendException(string message)
	{
		_logger.Info("Send request to coordinator, method: WorkerException, CurrentJobId: {CurrentJobId}, message: {message}", CurrentJobId, message);
		try
		{
			if (IsOnline)
			{
				_connection.InvokeAsync("WorkerException", message, CurrentJobId.ToString()).GetAwaiter().GetResult();
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't send command, exception {arg}");
		}
	}

	public void CancelExport(string message)
	{
		_logger.Info("Received stop export, CurrentJobId: {CurrentJobId}, message: {message}", CurrentJobId, message);
		try
		{
			if (_currentPm != null)
			{
				_currentPm.Stop();
				_currentPm.IsCanceled = true;
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"Can't cancel export command, exception {arg}");
		}
	}

	private async void StartExport(string jsonRequest)
	{
		_logger.Info("Received start export message");
		string path = null;
		Document doc = null;
		if (IsBusy)
		{
			_logger.Error("This revit was still busy when it received new job!");
			return;
		}
		object obj = null;
		try
		{
			try
			{
				await RevitTask.RunAsync((UIApplication app) =>
				{
					_logger.Info("Starting export...");
					StartExportDto startExportDto = JsonConvert.DeserializeObject<StartExportDto>(jsonRequest);
					_logger.Info("Starting export, modelName: {0}, modelUrl: {1}, modelVersionId: {2}, jobId: {3}", CurrentJobId, startExportDto.ModelUrl, startExportDto.VersionId, startExportDto.JobId);
					CurrentJobId = startExportDto.JobId;
					WorkerSetBusyStatus();
					(string, bool) tuple = new ModelLoader().LoadModel(startExportDto.ModelUrl);
					(path, _) = tuple;
					_isCurrentModelLocal = tuple.Item2;
					Document document = app.ActiveUIDocument?.Document;
					_currentPm = new ProgressManager();
					app.DialogBoxShowing += RevitDialogAutoAnswer.OnDialogBoxShowing;
					FailureAndWarningHandler failureAndWarningHandler = new FailureAndWarningHandler();
					app.Application.FailuresProcessing += failureAndWarningHandler.OnFailuresProcessing;
					if (document != null && path.Equals(document.PathName))
					{
						doc = document;
					}
					else
					{
						doc = app.Application.OpenDocumentFile(new FilePath(path), new OpenOptions
						{
							AllowOpeningLocalByWrongUser = true
						});
					}
					string dataServer = BimContourCoreUrls.Instance.GetDataServer();
					string modelsServer = BimContourCoreUrls.Instance.GetModelsServer();
					RevitExportSettings revitExportSettings = RevitExportSettings.Create();
					_logger.Info("[EXPORT][SETTINGS] source=worker; model=" + startExportDto.ModelName + "; " + $"job_id={startExportDto.JobId}; " + revitExportSettings.ToLogString());
					using Transaction transaction = new Transaction(doc, "Создание вида");
					transaction.Start();
					ExportManager exportManager = new ExportManager(modelsServer, dataServer, new MetaModelFactory(doc), new MetadataFactory(doc), new GeometryFactory(doc), _currentPm, AuthManager.Instance);
					exportManager.Process(saveModelLocal: false, sendModel: true, null, null, startExportDto.ModelName);
					LastExportedModelVersionId = exportManager.ModelVersionGuid;
					LastExportModelId = exportManager.ModelGuid;
					transaction.RollBack();
					app.Application.FailuresProcessing -= failureAndWarningHandler.OnFailuresProcessing;
					app.DialogBoxShowing -= RevitDialogAutoAnswer.OnDialogBoxShowing;
					if (_currentPm.IsCanceled)
					{
						throw new Exception("Экспорт отменен");
					}
				});
				HandleSuccess().GetAwaiter().GetResult();
			}
			catch (Exception ex)
			{
				LastExportedModelVersionId = Guid.Empty;
				LastExportModelId = Guid.Empty;
				WorkerSendException(ex.Message);
				WorkerUnsetBusyStatus();
			}
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await RevitTask.RunAsync((UIApplication app) =>
		{
			doc?.Close(saveModified: false);
		});
		_currentPm = null;
		if (path != null && !_isCurrentModelLocal)
		{
			File.Delete(path);
		}
		object obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture((Exception)obj3).Throw();
		}
	}

	public async Task HandleSuccess()
	{
		if (!IsOnline)
		{
			Connect(_serverAdress, _revitVersion).GetAwaiter().GetResult();
		}
		if (IsOnline)
		{
			WorkerSendJobStatus(ExportJobStatusValue.Succeeded);
			WorkerSendJobModelVersion();
			WorkerUnsetBusyStatus();
		}
	}
}
