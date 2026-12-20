using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using BimContour.Export.Domain.Companies;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.ExternalEvents.ExportBySchedule;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Resources;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels;
using BimContour.Export.Revit.ViewModels.ImportCollisions;
using BimContour.Export.Revit.Views;
using Microsoft.Win32;
using NLog;
using Newtonsoft.Json;

namespace BimContour.Export.Revit;

[Transaction(TransactionMode.Manual)]
public class App : IExternalApplication
{
	private class BimContourCoreReleaseOutputDto
	{
		public string Version { get; set; }

		public string Changes { get; set; }

		public DateTime CreationTime { get; set; }
	}

	private const string RegKey64 = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\";

	private static readonly string AssemblyName = Assembly.GetExecutingAssembly().Location;

	internal static App Instance;

	internal static UIControlledApplication UiControlledApp;

	private static AnalysisResultUserControl _control;

	private static ComplexCheckResultUserControl _controlComplexCheck;

	private RibbonButton _controlButton;

	private RibbonButton _controlButtonComplexCheck;

	private RibbonButton _connectToAgentButton;

	private RibbonPanel _importPanel;

	private static MatrixResultUserControl _controlMatrix;

	private RibbonButton _controlMatrixButton;

	public static SettingsStorage Settings;

	private RibbonButton _buttonExport;

	private RibbonButton _buttonExportWithDetails;

	private RibbonButton _buttonBatchExport;

	private RibbonButton _buttonSettings;

	private ILogger _logger;

	private static readonly TimeSpan _autoExportIdleLogInterval = TimeSpan.FromMinutes(2.0);

	private DateTime _lastIdleEnterLogUtc = DateTime.MinValue;

	private DateTime _lastIdleCheckDueLogUtc = DateTime.MinValue;

	private DateTime _lastIdleSkipAuthLogUtc = DateTime.MinValue;

	private DateTime _lastIdleSkipInProcessLogUtc = DateTime.MinValue;

	private DateTime _lastIdleSettingsReReadUtc = DateTime.MinValue;

	private DateTime _lastIdleAuthRefreshAttemptUtc = DateTime.MinValue;

	private static readonly TimeSpan _idleExportSettingsRefreshInterval = TimeSpan.FromHours(6.0);

	private static readonly TimeSpan _idleAuthRefreshWhenFalseInterval = TimeSpan.FromHours(1.0);

	private ExternalEvent _externalEvent;

	private const string INCORRECT_AUTH_TOOLTIP = "У Вас нет доступа к компании\n1. Выйдите из профиля\r\n2. Войдите через внутреннюю систему \r\nсвоей компании (Продолжить с другим источником)";

	public RibbonButton CompanyButton { get; set; }

	public RibbonButton SwitchEnvironmentButton { get; set; }

	public RibbonButton SwitchLocalizationButton { get; set; }

	private static bool ShouldLogNow(DateTime nowUtc, ref DateTime lastLogUtc, TimeSpan interval)
	{
		if (lastLogUtc == DateTime.MinValue || nowUtc - lastLogUtc >= interval)
		{
			lastLogUtc = nowUtc;
			return true;
		}
		return false;
	}

	private static RegistryKey OpenKey(string key)
	{
		return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(key);
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	public Result OnStartup(UIControlledApplication application)
	{
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		_logger.Info("[AUTOEXPORT][APP][STARTUP] " + $"plugin={version}; " + "revit=" + application?.ControlledApplication?.VersionNumber + "; " + $"pid={Process.GetCurrentProcess().Id}; " + $"now_utc={DateTime.UtcNow:O}");
		string versionNumber = application.ControlledApplication.VersionNumber;
		UploadLibraries(versionNumber);
		SettingsStorage.Instance.ReadSettings();
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		if (directoryName != null)
		{
			string path = Path.Combine(directoryName, "settings.json");
			if (File.Exists(path))
			{
				AppSettings appSettings = JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(path));
				if (appSettings != null)
				{
					if (!AbpStringExtensions.IsNullOrWhiteSpace(appSettings.ModelsServer))
					{
						BimContourCoreUrls.Instance.SetModelsServer(appSettings.ModelsServer);
					}
					if (!AbpStringExtensions.IsNullOrWhiteSpace(appSettings.DataServer))
					{
						BimContourCoreUrls.Instance.SetDataServer(appSettings.DataServer);
					}
					if (!AbpStringExtensions.IsNullOrWhiteSpace(appSettings.AuthorityServer))
					{
						BimContourCoreUrls.Instance.SetAuthorityServer(appSettings.AuthorityServer);
					}
					if (!AbpStringExtensions.IsNullOrWhiteSpace(appSettings.CompanyServer))
					{
						BimContourCoreUrls.Instance.SetCompanyServer(appSettings.CompanyServer);
					}
					if (!AbpStringExtensions.IsNullOrWhiteSpace(appSettings.ProjectControlServer))
					{
						BimContourCoreUrls.Instance.SetProjectControlServer(appSettings.ProjectControlServer);
					}
					if (!SettingsStorage.Instance.Proxy.EnableProxy.HasValue)
					{
						SettingsStorage.Instance.Proxy.EnableProxy = appSettings.ProxySettings.EnableProxy;
					}
					if (AbpStringExtensions.IsNullOrWhiteSpace(SettingsStorage.Instance.Proxy.ProxyUrl))
					{
						SettingsStorage.Instance.Proxy.ProxyUrl = appSettings.ProxySettings.ProxyUrl;
					}
					if (AbpStringExtensions.IsNullOrWhiteSpace(SettingsStorage.Instance.Proxy.UserName))
					{
						SettingsStorage.Instance.Proxy.UserName = appSettings.ProxySettings.UserName;
					}
					if (AbpStringExtensions.IsNullOrWhiteSpace(SettingsStorage.Instance.Proxy.Password))
					{
						SettingsStorage.Instance.Proxy.Password = appSettings.ProxySettings.Password;
					}
				}
			}
		}
		if (SettingsStorage.Instance.Proxy.EnableProxy.HasValue && SettingsStorage.Instance.Proxy.EnableProxy.Value && !string.IsNullOrEmpty(SettingsStorage.Instance.Proxy.ProxyUrl))
		{
			_logger.Info("Try enable proxy server settings");
			try
			{
				Uri address = new Uri(SettingsStorage.Instance.Proxy.ProxyUrl);
				WebProxy proxy = new WebProxy
				{
					Address = address,
					BypassProxyOnLocal = false,
					UseDefaultCredentials = false,
					Credentials = (SettingsStorage.Instance.Proxy.UseSystemCredentials ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(SettingsStorage.Instance.Proxy.UserName, SettingsStorage.Instance.Proxy.Password))
				};
				AuthManager.Instance.Proxy = proxy;
				AuthManager.Instance.EnableProxy = true;
				_logger.Info("Proxy server settings enabled");
			}
			catch (UriFormatException exception)
			{
				_logger.Error(exception, "Can't parse proxy server url");
			}
		}
		Instance = this;
		UiControlledApp = application;
		LocalizationManager.Instance.LocalizationProvider = new ResxLocalizationProvider();
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomainOnAssemblyResolve;
		UiControlledApp.CreateRibbonTab("BimContour");
		RibbonPanel panel = UiControlledApp.CreateRibbonPanel("BimContour", "Экспорт");
		_buttonExport = CreateButton(
			"BimContour Exporter",
			"Выгрузить в BimContour Storage",
			"Выгрузка видимых на активном виде элементов, параметров и геометрии в BimContour Storage.",
			"BimContour.Export.Revit.External.BimContourStorageExCommand",
			BimContour.Export.Revit.Resources.Resources.SendDataLarge,
			panel,
			"BimContour.Export.Revit.External.BimContourStorageCommandEnabler");
		// The recovered cloud features stay in the assembly for future backend adapters,
		// but the ribbon exposes only the BimContour Storage entry point.
		_buttonBatchExport = null;
		_buttonExportWithDetails = null;
		_buttonSettings = null;
		CompanyButton = null;
		_importPanel = null;
		_controlButton = null;
		_controlButtonComplexCheck = null;
		_controlMatrixButton = null;
		_connectToAgentButton = null;
		AuthManager.Instance.LoggedIn += AuthManager_LoggedIn;
		string accessToken = SettingsStorage.Instance.Auth.AccessToken;
		if (!string.IsNullOrEmpty(accessToken))
		{
			AuthManager.Instance.AccessToken = accessToken;
			AuthManager.Instance.FetchUserInfo();
		}
		RegisterDockablePanes(application);
		application.ViewActivated += OnViewActivated;
		if (SettingsStorage.Instance.Export.IsWorker && !string.IsNullOrEmpty(accessToken) && AgentConnectionManager.Instance != null)
		{
			AgentConnectionManager.Instance.Connect(BimContourCoreUrls.Instance.GetRevitAgentService() + "/api/app/agentHub", application.ControlledApplication.VersionNumber).GetAwaiter().GetResult();
		}
		ConfigureExportBySchedule();
		int.Parse(UiControlledApp.ControlledApplication.VersionNumber);
		return Result.Succeeded;
	}

	public Result OnShutdown(UIControlledApplication application)
	{
		_logger?.Info("[AUTOEXPORT][APP][SHUTDOWN] revit=" + application?.ControlledApplication?.VersionNumber + "; " + $"pid={Process.GetCurrentProcess().Id}; " + $"now_utc={DateTime.UtcNow:O}");
		if (BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive)
		{
			DeleteOnIdlingHandler();
		}
		_externalEvent = null;
		return Result.Succeeded;
	}

	private void ConfigureExportBySchedule()
	{
		_externalEvent = ExternalEvent.Create(new ExportByScheduleExternalEvent());
		Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
		if (selectedCompanyId != Guid.Empty)
		{
			int num = int.Parse(UiControlledApp.ControlledApplication.VersionNumber);
			BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.TryReadSettings(num, selectedCompanyId);
			_logger.Info("[AUTOEXPORT][CFG] " + $"revit={num}; " + $"company={selectedCompanyId}; " + $"active={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive}; " + $"entities={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportEntities?.Count ?? 0}; " + $"token_present={!string.IsNullOrEmpty(BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken)}");
			string personalAccessToken = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken;
			if (!string.IsNullOrEmpty(personalAccessToken))
			{
				AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(SettingsStorage.Instance.Auth.SelectedCompanyId, personalAccessToken).GetAwaiter().GetResult();
				_logger.Info("[AUTOEXPORT][AUTH][INIT] " + $"company={selectedCompanyId}; " + $"auth_ok={AuthManager.Instance.IsUserCanSendModels}");
			}
		}
		_logger.Info("[AUTOEXPORT][CFG][IDLE_HANDLER] " + $"will_attach={BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive}");
		if (BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive)
		{
			AddOnIdlingHandler();
		}
	}

	public static void DeleteOnIdlingHandler()
	{
		Instance?._logger?.Info("[AUTOEXPORT][IDLE][UNSUBSCRIBE] " + $"now_utc={DateTime.UtcNow:O}");
		UiControlledApp.Idling -= Instance.OnIdlingHandler;
	}

	internal static void AddOnIdlingHandler()
	{
		Instance._lastIdleSettingsReReadUtc = DateTime.UtcNow;
		Instance._logger?.Info("[AUTOEXPORT][IDLE][SUBSCRIBE] " + $"now_utc={DateTime.UtcNow:O}");
		UiControlledApp.Idling += Instance.OnIdlingHandler;
	}

	public void OnIdlingHandler(object sender, IdlingEventArgs e)
	{
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			if (ShouldLogNow(utcNow, ref _lastIdleEnterLogUtc, _autoExportIdleLogInterval))
			{
				_logger.Info("[AUTOEXPORT][IDLE][ENTER] " + $"now_utc={utcNow:O}; " + $"auth_ok={AuthManager.Instance.IsUserCanSendModels}; " + $"export_in_process={ExportByScheduleManager.Instance.ExportInProcess}");
			}
			Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
			if (selectedCompanyId != Guid.Empty)
			{
				int num = int.Parse(UiControlledApp.ControlledApplication.VersionNumber);
				if (utcNow - _lastIdleSettingsReReadUtc >= _idleExportSettingsRefreshInterval)
				{
					_lastIdleSettingsReReadUtc = utcNow;
					bool flag = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.TryReadSettings(num, selectedCompanyId);
					_logger.Info("[AUTOEXPORT][IDLE][SETTINGS_RELOAD] " + $"now_utc={utcNow:O}; " + $"read_ok={flag}; " + $"revit={num}; " + $"company={selectedCompanyId}");
				}
			}
			string personalAccessToken = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken;
			if (string.IsNullOrEmpty(personalAccessToken))
			{
				if (ShouldLogNow(utcNow, ref _lastIdleSkipAuthLogUtc, _autoExportIdleLogInterval))
				{
					_logger.Info("[AUTOEXPORT][IDLE][SKIP] " + $"reason=no_personal_token; now_utc={utcNow:O}");
				}
				return;
			}
			bool isUserCanSendModels = AuthManager.Instance.IsUserCanSendModels;
			if (!isUserCanSendModels && (_lastIdleAuthRefreshAttemptUtc == DateTime.MinValue || utcNow - _lastIdleAuthRefreshAttemptUtc >= _idleAuthRefreshWhenFalseInterval))
			{
				_lastIdleAuthRefreshAttemptUtc = utcNow;
				AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(SettingsStorage.Instance.Auth.SelectedCompanyId, personalAccessToken).GetAwaiter().GetResult();
				isUserCanSendModels = AuthManager.Instance.IsUserCanSendModels;
				_logger.Info("[AUTOEXPORT][IDLE][AUTH_RETRY] " + $"now_utc={utcNow:O}; " + $"auth_ok={isUserCanSendModels}");
			}
			if (!isUserCanSendModels)
			{
				if (ShouldLogNow(utcNow, ref _lastIdleSkipAuthLogUtc, _autoExportIdleLogInterval))
				{
					_logger.Info("[AUTOEXPORT][IDLE][SKIP] " + $"reason=auth_false; now_utc={utcNow:O}");
				}
				return;
			}
			if (ExportByScheduleManager.Instance.ExportInProcess)
			{
				if (ShouldLogNow(utcNow, ref _lastIdleSkipInProcessLogUtc, _autoExportIdleLogInterval))
				{
					_logger.Info("[AUTOEXPORT][IDLE][SKIP] " + $"reason=export_in_process; now_utc={utcNow:O}");
				}
				return;
			}
			bool flag2 = ExportByScheduleManager.Instance.IsNeedExport();
			int count = ExportByScheduleManager.Instance.GetNeedExportEntities().Count;
			if (flag2 || ShouldLogNow(utcNow, ref _lastIdleCheckDueLogUtc, _autoExportIdleLogInterval))
			{
				_logger.Info("[AUTOEXPORT][IDLE][CHECK_DUE] " + $"now_utc={utcNow:O}; " + $"need_export={flag2}; " + $"due_count={count}");
			}
			if (flag2)
			{
				_logger.Info("[AUTOEXPORT][IDLE][RAISE] event=ExportByScheduleExternalEvent");
				_externalEvent.Raise();
			}
		}
		catch (Exception ex)
		{
			LogManager.SendExternalLog(ex);
			MessageBox.Show("Ошибка при фоновой обработке автоэкспорта: " + ex.Message + ex.StackTrace);
		}
	}

	private void UploadLibraries(string versionNumber)
	{
		string path = "c:\\ProgramData\\Autodesk\\Revit\\Addins\\" + versionNumber + "\\BimContour.Export.Revit\\";
		foreach (string item in new List<string> { "NLog.dll" })
		{
			string text = Path.Combine(path, item);
			if (File.Exists(text))
			{
				Assembly.LoadFrom(text);
			}
		}
	}

	private void AuthManager_LoggedIn(object sender, EventArgs e)
	{
		UpdateCompanyButtonDisplay();
		CommandManager.InvalidateRequerySuggested();
	}

	public void UpdateCompanyButtonDisplay()
	{
		if (CompanyButton == null)
		{
			return;
		}
		CompanyDto selectedCompany = AuthManager.Instance.SelectedCompany;
		string text = null;
		if (AuthManager.Instance.UserInfo != null)
		{
			text = AuthManager.Instance.UserInfo.Claims.FirstOrDefault((Claim x) => x.Type == "name")?.Value;
		}
		else if (AuthManager.Instance.User != null)
		{
			text = AuthManager.Instance.User.Identity?.Name;
		}
		if (string.IsNullOrEmpty(text) || selectedCompany == null)
		{
			CompanyButton.ItemText = "Выбор компании";
			CompanyButton.ToolTip = Strings.BtnCompanyDesc;
		}
		else
		{
			string text2 = CompanyNameDisplay.TruncateForRibbon(selectedCompany.Name, text);
			CompanyButton.ItemText = text + "\n" + text2;
			CompanyButton.ToolTip = selectedCompany.Name;
		}
	}

	internal static Assembly CurrentDomainOnAssemblyResolve(object sender, ResolveEventArgs args)
	{
		switch (new AssemblyName(args.Name).Name)
		{
		case "BimContour.Export.Domain":
		case "BimContour.Export.Gltf":
		case "BimContour.Domain.Shared":
		case "BimContour.Value.Domain.Shared":
		case "BimContourCore.Domain.Shared":
		case "BimContourCore.Storage.Shared":
			return Assembly.GetExecutingAssembly();
		default:
		{
			if (!args.Name.Contains("System.Runtime.CompilerServices.Unsafe") && !args.Name.Contains("System.Numerics.Vectors") && !args.Name.Contains("System.Memory") && !args.Name.Contains("System.Buffers"))
			{
				return null;
			}
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			directoryName = Path.Combine(directoryName ?? throw new InvalidOperationException(), args.Name.Split(',').First() + ".dll");
			if (!File.Exists(directoryName))
			{
				return null;
			}
			return Assembly.LoadFrom(directoryName);
		}
		}
	}

	private static RibbonButton CreateButton(string name, string text, string desc, string command, Bitmap logo, RibbonPanel panel, string availabilityClassName = null)
	{
		PushButtonData pushButtonData = new PushButtonData(name, text, AssemblyName, command)
		{
			LongDescription = desc
		};
		if (availabilityClassName != null)
		{
			pushButtonData.AvailabilityClassName = availabilityClassName;
		}
		RibbonButton ribbonButton = panel.AddItem(pushButtonData) as RibbonButton;
		SetButtonBitmapFromResource(logo, ribbonButton);
		return ribbonButton;
	}

	internal static void SetButtonBitmapFromResource(Bitmap logo, RibbonButton button)
	{
		BitmapSource image = (BitmapSource)(button.LargeImage = Imaging.CreateBitmapSourceFromHBitmap(logo.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()));
		button.Image = image;
	}

	private void RegisterDockablePanes(UIControlledApplication uiapp)
	{
		_control = new AnalysisResultUserControl
		{
			DataContext = new AnalysisResultViewModel()
		};
		if (!DockablePane.PaneIsRegistered(AnalysisResultUserControl.PaneId))
		{
			uiapp.RegisterDockablePane(AnalysisResultUserControl.PaneId, AnalysisResultUserControl.PaneName, _control);
		}
		_controlComplexCheck = new ComplexCheckResultUserControl
		{
			DataContext = new ComplexCheckResultViewModel()
		};
		if (!DockablePane.PaneIsRegistered(ComplexCheckResultUserControl.PaneId))
		{
			uiapp.RegisterDockablePane(ComplexCheckResultUserControl.PaneId, ComplexCheckResultUserControl.PaneName, _controlComplexCheck);
		}
		_controlMatrix = new MatrixResultUserControl
		{
			DataContext = new MatrixResultViewModel()
		};
		if (!DockablePane.PaneIsRegistered(MatrixResultUserControl.PaneId))
		{
			uiapp.RegisterDockablePane(MatrixResultUserControl.PaneId, MatrixResultUserControl.PaneName, _controlMatrix);
		}
	}

	public void SetDefaultToolTipForAllButton()
	{
		if (_buttonExport != null)
		{
			_buttonExport.ToolTip = "Выгрузка видимых на активном виде элементов, параметров и геометрии в BimContour Storage.";
		}
	}

	public void SetIncorrectAuthToolTipForImportButton()
	{
	}

	public void SetIncorrectAuthToolTipForExportButton()
	{
	}

	private void OnViewActivated(object sender, ViewActivatedEventArgs e)
	{
		if (e.Document != null)
		{
			if (_control.DataContext is AnalysisResultViewModel analysisResultViewModel)
			{
				analysisResultViewModel.Document = e.Document;
			}
			if (_controlComplexCheck.DataContext is ComplexCheckResultViewModel complexCheckResultViewModel)
			{
				complexCheckResultViewModel.Document = e.Document;
			}
			if (_controlMatrix.DataContext is MatrixResultViewModel matrixResultViewModel)
			{
				matrixResultViewModel.Document = e.Document;
			}
		}
	}

	private void CreateNewVersionAvailableButton(RibbonPanel toolsPanel)
	{
		try
		{
			Version version = Assembly.GetAssembly(typeof(App)).GetName().Version;
			using HttpClient httpClient = AuthManager.Instance.GetAuthorizedHttpClient();
			string text = BimContourCoreUrls.Instance.GetAuthorityServer() + "/api/app/release/exportRevitList";
			_logger.Info("Маршрут для подключения - " + text);
			HttpResponseMessage result = httpClient.GetAsync(text).GetAwaiter().GetResult();
			_logger.Info(result.StatusCode);
			if (!result.IsSuccessStatusCode)
			{
				_logger.Warn($"CreateNewVersionAvailableButton: Can not send data to server. Server URL: {text}. Response StatusCode - {result.StatusCode}");
				string text2 = ((result.Content != null) ? result.Content.ReadAsStringAsync().GetAwaiter().GetResult() : "");
				MessageBox.Show("CreateNewVersionAvailableButton: Ошибка:" + Environment.NewLine + "Код ошибки:" + $"{Environment.NewLine}{result.StatusCode} ({(int)result.StatusCode})" + Environment.NewLine + Environment.NewLine + "Сообщение ошибки:" + Environment.NewLine + text2);
				return;
			}
			List<BimContourCoreReleaseOutputDto> list = JsonConvert.DeserializeObject<List<BimContourCoreReleaseOutputDto>>(result.Content.ReadAsStringAsync().GetAwaiter().GetResult());
			_logger.Info(list.Count);
			_logger.Info(list);
			if (list != null && list.Any())
			{
				BimContourCoreReleaseOutputDto bimcontourReleaseOutputDto = list.OrderBy((BimContourCoreReleaseOutputDto r) => r.CreationTime).Reverse().First();
				Version version2 = new Version(bimcontourReleaseOutputDto.Version);
				_logger.Info(version2);
				if (version < version2)
				{
					CreateButton(Strings.BtnNewVersion, Strings.BtnNewVersion, Strings.BtnNewVersionDesc + "\r\n" + bimcontourReleaseOutputDto.Changes, "BimContour.Export.Revit.External.DownloadNewVersion", BimContour.Export.Revit.Resources.Resources.DowloadMsiLarge, toolsPanel, "BimContour.Export.Revit.External.AlwaysCommandEnabler");
					_logger.Info("CreateNewVersionAvailableButton: кнопка добавлена на панель");
				}
			}
		}
		catch (Exception ex)
		{
			_logger.Info("CreateNewVersionAvailableButton: кнопка не была добавлена на панель");
			_logger.Error(ex.Message);
			_logger.Error(ex.StackTrace);
			_logger.Error(ex.Source);
			_logger.Error(ex.InnerException?.Message);
			_logger.Error(ex.InnerException?.StackTrace);
		}
	}

	internal void SetAgentButtonVisible(bool value)
	{
		if (_connectToAgentButton != null)
		{
			_connectToAgentButton.Visible = value;
		}
	}

	internal void SetControlButtonVisible(bool value)
	{
		if (_controlButton != null)
		{
			_controlButton.Visible = value;
		}
		if (_controlButtonComplexCheck != null)
		{
			_controlButtonComplexCheck.Visible = value;
		}
		if (_controlMatrixButton != null)
		{
			_controlMatrixButton.Visible = value;
		}
		if (_importPanel != null)
		{
			_importPanel.Visible = value;
		}
	}

	internal void UpdateRole(bool globalAdmin)
	{
		if (_controlMatrix.DataContext is MatrixResultViewModel matrixResultViewModel)
		{
			matrixResultViewModel.IsAdmin = globalAdmin;
		}
	}
}
