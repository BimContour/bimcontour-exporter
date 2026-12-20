using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BimContour.Domain.Shared.Settings;
using BimContour.Export.Domain.Companies;
using BimContour.Export.Domain.Services;
using BimContour.Export.Revit.Dto.Folder;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Models;
using BimContour.Export.Revit.Dtos.Projects;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.Resources;
using BimContour.Export.Revit.Utils;
using IdentityModel.Client;
using IdentityModel.OidcClient;
using IdentityModel.OidcClient.Browser;
using Microsoft.IdentityModel.Logging;
using Microsoft.Net.Http.Server;
using NLog;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Revit.Services;

public class AuthManager : IAuthorizationService
{
	private class AccessRight
	{
		public bool Get { get; set; }

		public bool Create { get; set; }

		public bool Delete { get; set; }

		public bool UpdateProperties { get; set; }
	}

	private const int _port = 5024;

	private string _redirectUri = $"http://127.0.0.1:{5024}";

	private readonly BimContourCoreUrls _bimcontourUrls;

	private const string ROOT_FOLDER = "BimContourCore";

	private readonly ILogger _logger;

	private CompanyDto _selectedCompany;

	public string AccessToken = "";

	public string LastError = "";

	public string IdentityToken;

	private WebListener _webListener;

	private OidcClient _client;

	private bool _isAutoLogin;

	private const int MaxRetryCount = 5;

	private const string ProcessName = "Revit";

	public bool IsAutoLogin
	{
		get
		{
			return _isAutoLogin;
		}
		set
		{
			_isAutoLogin = value;
		}
	}

	public bool IsLogged { get; set; }

	public bool IsUserCanSendModels { get; set; }

	public bool IsAdmin { get; set; }

	public bool IsLogging { get; set; }

	public bool EnableProxy { get; set; }

	public WebProxy Proxy { get; set; }

	public List<CompanyDto> Companies { get; set; } = new List<CompanyDto>();

	public List<ProjectDto> Projects { get; set; } = new List<ProjectDto>();

	public CompanyDto SelectedCompany
	{
		get
		{
			return _selectedCompany;
		}
		set
		{
			_selectedCompany = value;
			if (_selectedCompany != null)
			{
				try
				{
					using HttpClient httpClient = GetAuthorizedHttpClient();
					SetAuthorization(httpClient);
					if (!TryParseCompanyCheckAuthorizationResponse(httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/company/check-authorization-method/{_selectedCompany.Id}").GetAwaiter().GetResult()
						.Content.ReadAsStringAsync().GetAwaiter().GetResult(), out var authorizationSucceeded, out var errorMessage))
					{
						_logger.Error(errorMessage ?? "Не удалось разобрать ответ check-authorization-method.");
						authorizationSucceeded = false;
					}
					else if (errorMessage != null)
					{
						_logger.Error(errorMessage);
						authorizationSucceeded = false;
					}
					if (authorizationSucceeded)
					{
						HttpResponseMessage result = httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/bimcontourLicense/companyHasDesignerLicense/{SelectedCompany.Id}").GetAwaiter().GetResult();
						_selectedCompany.IsImportEnable = JsonConvert.DeserializeObject<bool>(result.Content.ReadAsStringAsync().GetAwaiter().GetResult());
						_selectedCompany.IsExportEnable = true;
					}
					else
					{
						_selectedCompany.IsImportEnable = false;
						_selectedCompany.IsExportEnable = false;
					}
					if (!TryLoadGlobalSettingsForCompany(httpClient, _selectedCompany.Id, AccessToken, "session", "[EXPORT][GLOBAL_SETTINGS]", out var settings))
					{
						_logger.Warn("[EXPORT][GLOBAL_SETTINGS] " + $"не удалось загрузить глобальные настройки; company={_selectedCompany.Id}");
						MessageBox.Show("Не удалось загрузить глобальные настройки экспорта с сервера. До следующей успешной загрузки могут использоваться значения по умолчанию.", "BimContourCore", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					_selectedCompany.GlobalSettings = settings ?? new GlobalSettings();
				}
				catch (Exception ex)
				{
					_logger.Error("SelectedCompany set: не удалось получить настройки для выбранной компании");
					_logger.Error(ex.Message);
					_logger.Error(ex.StackTrace);
					_logger.Error(ex.Source);
				}
			}
			App.Instance.SetDefaultToolTipForAllButton();
			if (_selectedCompany != null)
			{
				if (!_selectedCompany.IsExportEnable)
				{
					App.Instance.SetIncorrectAuthToolTipForExportButton();
				}
				if (!_selectedCompany.IsImportEnable)
				{
					App.Instance.SetIncorrectAuthToolTipForImportButton();
				}
			}
		}
	}

	public bool IsCorrectLoginInCompany { get; set; }

	public static AuthManager Instance { get; } = new AuthManager();

	public ClaimsPrincipal User { get; set; }

	public UserInfoResponse UserInfo { get; set; }

	public bool NeedToUpdateCompanies { get; internal set; }

	public event EventHandler LoggedIn;

	private AuthManager()
	{
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
		_bimcontourUrls = BimContourCoreUrls.Instance;
	}

	public async Task LoginAsync()
	{
		IdentityModelEventSource.ShowPII = true;
		if (IsLogged)
		{
			return;
		}
		if (IsPortInUse())
		{
			_logger.Error($"Port {5024} is already in use.");
			MessageBox.Show($"Port {5024} is already in use.");
		}
		User = null;
		IsAdmin = false;
		LastError = "";
		IsLogged = false;
		IsLogging = true;
		WebListenerSettings settings = new WebListenerSettings
		{
			UrlPrefixes = { _redirectUri }
		};
		TimeComparer.CheckAutoSetTime(showMessage: false);
		try
		{
			OidcClientOptions options = new OidcClientOptions
			{
				Authority = _bimcontourUrls.GetAuthorityServer(),
				ClientId = "BimContourExport_Revit",
				RedirectUri = _redirectUri,
				PostLogoutRedirectUri = _redirectUri,
				Scope = "openid email profile role IdentityServerApi BimContourCore.Server BimContour.Value.Server BimContour.Control.Server",
				Policy = new Policy
				{
					Discovery = new DiscoveryPolicy
					{
						RequireHttps = false
					}
				},
				BackchannelHandler = GetHttpClientHandler()
			};
			_client = new OidcClient(options);
			AuthorizeState state = await _client.PrepareLoginAsync();
			try
			{
				_webListener = new WebListener(settings);
				_webListener.Start();
				OpenBrowser(state.StartUrl);
				_logger.Info("http.AcceptAsync start");
				RequestContext context = await _webListener.AcceptAsync();
				_logger.Info("http.AcceptAsync finish");
				BringWindowToFront();
				_logger.Info("SendResponseAsync start");
				await SendResponseAsync(context.Response);
				LogProperties(context);
				_logger.Info("SendResponseAsync finish");
				_logger.Info("ProcessResponseAsync start");
				LoginResult loginResult = await _client.ProcessResponseAsync(context.Request.QueryString, state);
				_logger.Info("ProcessResponseAsync finish");
				LogProperties(context);
				LogProperties(context.Response);
				LogProperties(context.Request);
				LogProperties(loginResult);
				LogProperties(loginResult.User);
				LogProperties(loginResult.TokenResponse);
				if (loginResult.IsError)
				{
					LastError = loginResult.Error;
					_logger.Error("Авторизация прошла с ошибкой: " + LastError);
					MessageBox.Show("Авторизация прошла с ошибкой: " + LastError);
					IsLogging = false;
					return;
				}
				AccessToken = loginResult.AccessToken;
				IdentityToken = loginResult.IdentityToken;
				User = loginResult.User;
				IsAdmin = User.Claims.FirstOrDefault((Claim x) => x.Type == "role")?.Value == "admin";
				SettingsStorage.Instance.Auth.AccessToken = AccessToken;
				SettingsStorage.Instance.WriteSettings();
				App.Instance.UpdateRole(IsAdmin);
				_logger.Info("Settings init");
			}
			catch (WebListenerException arg)
			{
				if (_webListener != null)
				{
					TimeComparer.CheckAutoSetTime(showMessage: true);
					IsLogging = false;
					_logger.Error($"LoginAsync WebListenerException: {arg}");
					MessageBox.Show($"LoginAsync WebListenerException: {arg}");
				}
				return;
			}
			catch (Exception arg2)
			{
				TimeComparer.CheckAutoSetTime(showMessage: true);
				IsLogging = false;
				_logger.Error($"LoginAsync Exception: {arg2}");
				MessageBox.Show($"LoginAsync Exception: {arg2}");
				return;
			}
			finally
			{
				_webListener?.Dispose();
				_webListener = null;
			}
			if (!FetchCompanies())
			{
				MessageBox.Show("Не удалось получить список компаний для пользователя");
				_logger.Error("Не удалось получить список компаний для пользователя");
			}
			else
			{
				IsLogged = true;
				IsLogging = false;
				OnLoggedIn();
			}
		}
		catch (Exception ex)
		{
			TimeComparer.CheckAutoSetTime(showMessage: true);
			LastError = ex.Message;
			IsLogging = false;
			_logger.Error($"LoginAsync Authorization error: {ex}");
			MessageBox.Show($"LoginAsync Authorization error: {ex}");
		}
	}

	internal void CancelLogin()
	{
		IsLogging = false;
		_webListener?.Dispose();
		_webListener = null;
	}

	private void LogProperties(object obj)
	{
		if (obj == null)
		{
			_logger.Info("Object is null");
			return;
		}
		Type type = obj.GetType();
		PropertyInfo[] properties = type.GetProperties();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Logging properties for: " + type.Name);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.Name == "IdentityToken" || propertyInfo.Name == "AccessToken" || propertyInfo.Name == "RefreshToken" || propertyInfo.Name == "Raw" || propertyInfo.Name == "Json" || propertyInfo.Name == "RefreshToken" || propertyInfo.Name == "RawUrl" || propertyInfo.Name == "QueryString")
			{
				object value = propertyInfo.GetValue(obj);
				if (value != null)
				{
					string text = (string.IsNullOrWhiteSpace(value.ToString()) ? "Пусто" : "Есть значение");
					stringBuilder.AppendLine(propertyInfo.Name + ": " + text);
				}
				else
				{
					stringBuilder.AppendLine($"{propertyInfo.Name}: {null}");
				}
			}
			else
			{
				object value = propertyInfo.GetValue(obj);
				stringBuilder.AppendLine($"{propertyInfo.Name}: {value}");
			}
		}
		_logger.Info(stringBuilder.ToString());
	}

	private bool IsPortInUse()
	{
		bool flag = true;
		TcpListener tcpListener = null;
		try
		{
			tcpListener = new TcpListener(IPAddress.Loopback, 5024);
			tcpListener.Start();
		}
		catch (SocketException)
		{
			flag = false;
		}
		finally
		{
			tcpListener?.Stop();
		}
		return !flag;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	public void BringWindowToFront()
	{
		IntPtr windowByProcessName = GetWindowByProcessName("Revit");
		if (windowByProcessName != IntPtr.Zero)
		{
			SetForegroundWindow(windowByProcessName);
		}
	}

	private static IntPtr GetWindowByProcessName(string processName)
	{
		return Process.GetProcessesByName(processName).FirstOrDefault().MainWindowHandle;
	}

	public void OpenBrowser(string url)
	{
		try
		{
			Process.Start(url);
		}
		catch
		{
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				url = url.Replace("&", "^&");
				Process.Start(new ProcessStartInfo("cmd", "/c start " + url)
				{
					CreateNoWindow = true
				});
				return;
			}
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				Process.Start("xdg-open", url);
				return;
			}
			if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
			{
				Process.Start("open", url);
				return;
			}
			throw;
		}
	}

	private async Task SendResponseAsync(Response response)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = executingAssembly.GetManifestResourceNames().Single((string str) => str.EndsWith("logged.html"));
		using Stream stream = executingAssembly.GetManifestResourceStream(name);
		using StreamReader reader = new StreamReader(stream);
		string s = reader.ReadToEnd();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		response.ContentLength = bytes.Length;
		Stream responseOutput = response.Body;
		await responseOutput.WriteAsync(bytes, 0, bytes.Length);
		responseOutput.Flush();
	}

	private void OnLoggedIn()
	{
		LoggedIn?.Invoke(null, EventArgs.Empty);
	}

	public async Task LogoutAsync()
	{
		App.Instance.UpdateRole(globalAdmin: false);
		SettingsStorage.Instance.Auth.AccessToken = "";
		SettingsStorage.Instance.WriteSettings();
		if (User == null)
		{
			IsLogged = false;
			return;
		}
		if (User != null && !User.Identity.IsAuthenticated)
		{
			IsLogged = false;
			return;
		}
		IsAutoLogin = false;
		try
		{
			LogoutRequest request = new LogoutRequest
			{
				BrowserDisplayMode = DisplayMode.Hidden,
				IdTokenHint = IdentityToken
			};
			string url = await _client.PrepareLogoutAsync(request);
			WebListenerSettings webListenerSettings = new WebListenerSettings();
			webListenerSettings.UrlPrefixes.Add(_redirectUri);
			using WebListener http = new WebListener(webListenerSettings);
			http.Start();
			OpenBrowser(url);
			RequestContext requestContext = await http.AcceptAsync();
			BringWindowToFront();
			await SendResponseAsync(requestContext.Response);
			IsLogged = false;
			User = null;
			IsAdmin = false;
			UserInfo = null;
			AccessToken = "";
			IdentityToken = "";
			Companies.Clear();
			SelectedCompany = null;
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
		}
	}

	public HttpClient GetAuthorizedHttpClient()
	{
		HttpClientHandler httpClientHandler = GetHttpClientHandler();
		if (httpClientHandler != null)
		{
			return new HttpClient(httpClientHandler);
		}
		return new HttpClient();
	}

	private HttpClientHandler GetHttpClientHandler()
	{
		if (EnableProxy)
		{
			return (SettingsStorage.Instance.Proxy.AuthProvider != ProxyAuthProvider.Kerberos) ? new HttpClientHandler
			{
				Proxy = Proxy,
				UseProxy = true
			} : new HttpClientHandler
			{
				Proxy = Proxy,
				UseProxy = true,
				Credentials = new CredentialCache { 
				{
					new Uri(SettingsStorage.Instance.Proxy.ProxyUrl),
					"Negotiate",
					SettingsStorage.Instance.Proxy.UseSystemCredentials ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(SettingsStorage.Instance.Proxy.UserName, SettingsStorage.Instance.Proxy.Password)
				} }
			};
		}
		return null;
	}

	public ObservableCollection<BaseModel> GetAllModelsByFolder(FolderDto outerFolder, ObservableCollection<BaseModel> allModels = null)
	{
		if (allModels == null)
		{
			allModels = new ObservableCollection<BaseModel>();
		}
		foreach (ModelDto model in outerFolder.Models)
		{
			allModels.Add(model);
		}
		foreach (UnionModelDto unionModel in outerFolder.UnionModels)
		{
			allModels.Add(unionModel);
		}
		foreach (FolderDto folder in outerFolder.Folders)
		{
			GetAllModelsByFolder(folder, allModels);
		}
		return allModels;
	}

	public bool FetchCompanies()
	{
		try
		{
			using (HttpClient httpClient = GetAuthorizedHttpClient())
			{
				SetAuthorization(httpClient);
				HttpResponseMessage result = httpClient.GetAsync(_bimcontourUrls.GetAuthorityServer() + "/api/app/company").GetAwaiter().GetResult();
				if (!result.IsSuccessStatusCode)
				{
					return false;
				}
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				_logger.Info("[AUTOEXPORT][COMPANY][FETCH] company_list_body_prefix=" + result2.Substring(0, Math.Min(result2.Length, 120)).Replace(Environment.NewLine, " "));
				JArray jArray = JArray.Parse(result2);
				SettingsStorage.Instance.ReadSettings();
				Companies.Clear();
				Claim claim = null;
				if (User != null)
				{
					claim = User.Claims.FirstOrDefault((Claim x) => x.Type == "role");
				}
				else if (UserInfo != null)
				{
					claim = UserInfo.Claims.FirstOrDefault((Claim x) => x.Type == "role");
				}
				bool flag = claim == null || !(claim.Value == "admin") || SettingsStorage.Instance.Export.LoadPersonalCompany;
				int num = 0;
				foreach (JToken item in jArray)
				{
					bool flag2 = Convert.ToBoolean(item["isPersonal"].ToString());
					if (!(!flag & flag2))
					{
						Companies.Add(new CompanyDto
						{
							Id = new Guid(item["id"].ToString()),
							Name = item["name"].ToString(),
							IsPersonal = flag2,
							GlobalSettings = new GlobalSettings()
						});
						num++;
					}
				}
				CompanyDto companyDto = Companies?.FirstOrDefault((CompanyDto x) => x.Id == SettingsStorage.Instance.Auth.SelectedCompanyId);
				SelectedCompany = companyDto ?? Companies?.FirstOrDefault();
			}
			SetControlButtonVisible();
			SetAgentButtonVisible();
			_logger.Info("FetchCompanies: компании успешно получены");
		}
		catch (Exception ex)
		{
			_logger.Error("FetchCompanies: не удалось получить компании");
			_logger.Error(ex.Message);
			_logger.Error(ex.StackTrace);
			_logger.Error(ex.Source);
			return false;
		}
		return true;
	}

	internal bool FetchSelectedCompanyByPersonalToken(string personalAccessToken)
	{
		Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
		try
		{
			using HttpClient httpClient = GetAuthorizedHttpClient();
			httpClient.SetBearerToken(personalAccessToken);
			HttpResponseMessage result = httpClient.GetAsync(_bimcontourUrls.GetAuthorityServer() + "/api/app/company").GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				_logger.Warn("[AUTOEXPORT][COMPANY][FETCH][FAIL] reason=company_list_http_status; " + $"status={(int)result.StatusCode}; " + $"selected_company={selectedCompanyId}");
				return false;
			}
			JArray jArray = JArray.Parse(result.Content.ReadAsStringAsync().GetAwaiter().GetResult());
			SettingsStorage.Instance.ReadSettings();
			Claim claim = null;
			if (User != null)
			{
				claim = User.Claims.FirstOrDefault((Claim x) => x.Type == "role");
			}
			else if (UserInfo != null)
			{
				claim = UserInfo.Claims.FirstOrDefault((Claim x) => x.Type == "role");
			}
			bool flag = claim == null || !(claim.Value == "admin") || SettingsStorage.Instance.Export.LoadPersonalCompany;
			_logger.Info("[AUTOEXPORT][COMPANY][FETCH][START] " + $"selected_company={selectedCompanyId}");
			foreach (JToken item in jArray)
			{
				bool flag2 = Convert.ToBoolean(item["isPersonal"].ToString());
				if (!(!flag & flag2) && selectedCompanyId == new Guid(item["id"].ToString()))
				{
					if (!TryLoadGlobalSettingsPersonalThenAccess(httpClient, selectedCompanyId, personalAccessToken, out var settings))
					{
						_logger.Warn("[AUTOEXPORT][COMPANY][FETCH][FAIL] reason=globalSettings_all_tokens_failed; " + $"selected_company={selectedCompanyId}");
						return false;
					}
					if (!TryParseCompanyCheckAuthorizationResponse(httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/company/check-authorization-method/{selectedCompanyId}").GetAwaiter().GetResult()
						.Content.ReadAsStringAsync().GetAwaiter().GetResult(), out var authorizationSucceeded, out var errorMessage))
					{
						_logger.Error(errorMessage ?? "Не удалось разобрать ответ check-authorization-method.");
						authorizationSucceeded = false;
					}
					else if (errorMessage != null)
					{
						_logger.Error(errorMessage);
						authorizationSucceeded = false;
					}
					bool isImportEnable = false;
					bool isExportEnable = false;
					if (authorizationSucceeded)
					{
						isImportEnable = JsonConvert.DeserializeObject<bool>(httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/bimcontourLicense/companyHasDesignerLicense/{selectedCompanyId}").GetAwaiter().GetResult()
							.Content.ReadAsStringAsync().GetAwaiter().GetResult());
						isExportEnable = true;
					}
					_selectedCompany = new CompanyDto
					{
						Id = selectedCompanyId,
						Name = item["name"].ToString(),
						IsPersonal = flag2,
						GlobalSettings = (settings ?? new GlobalSettings()),
						IsExportEnable = isExportEnable,
						IsImportEnable = isImportEnable
					};
					return true;
				}
			}
			_logger.Warn("[AUTOEXPORT][COMPANY][FETCH][FAIL] reason=company_not_found_in_list; " + $"selected_company={selectedCompanyId}");
		}
		catch (Exception ex)
		{
			_logger.Error("[AUTOEXPORT][COMPANY][FETCH][EX] " + $"selected_company={SettingsStorage.Instance.Auth.SelectedCompanyId}; " + "message=" + ex.Message);
			_logger.Error("FetchCompanies: не удалось получить компании");
			_logger.Error(ex.Message);
			_logger.Error(ex.StackTrace);
			_logger.Error(ex.Source);
			return false;
		}
		return false;
	}

	private static bool IsTransientGlobalSettingsHttpError(System.Net.HttpStatusCode statusCode)
	{
		if (statusCode != System.Net.HttpStatusCode.RequestTimeout && statusCode != (System.Net.HttpStatusCode)429 && statusCode != System.Net.HttpStatusCode.InternalServerError && statusCode != System.Net.HttpStatusCode.BadGateway && statusCode != System.Net.HttpStatusCode.ServiceUnavailable)
		{
			return statusCode == System.Net.HttpStatusCode.GatewayTimeout;
		}
		return true;
	}

	private void WaitBeforeGlobalSettingsRetry(int attempt, string logArea)
	{
		int num = attempt * 10;
		_logger.Info($"{logArea} retry after {num}s (attempt {attempt})");
		Thread.Sleep(num * 1000);
	}

	private bool TryLoadGlobalSettingsForCompany(HttpClient client, Guid companyId, string bearerToken, string tokenKindLog, string logArea, out GlobalSettings settings)
	{
		if (TryFetchGlobalSettingsValueWithRetries(client, companyId, bearerToken, tokenKindLog, logArea, out settings))
		{
			return true;
		}
		_logger.Info($"{logArea} [globalSettings] btv failed or empty; fallback Control GET btcCompany/{companyId} ({tokenKindLog})");
		return TryFetchGlobalSettingsControlCompanyWithRetries(client, companyId, bearerToken, tokenKindLog, logArea, out settings);
	}

	private bool TryFetchGlobalSettingsValueWithRetries(HttpClient client, Guid companyId, string bearerToken, string tokenKindLog, string logArea, out GlobalSettings settings)
	{
		settings = null;
		int num = 3;
		string text = $"{_bimcontourUrls.GetCompanyServer()}/api/app/btvCompany/{companyId}/globalSettings";
		for (int i = 1; i <= num; i++)
		{
			try
			{
				client.SetBearerToken(bearerToken);
				Stopwatch stopwatch = Stopwatch.StartNew();
				HttpResponseMessage result = client.GetAsync(text).GetAwaiter().GetResult();
				string text2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult() ?? string.Empty;
				stopwatch.Stop();
				_logger.Info(logArea + "[COMPANY][FETCH] endpoint=btv_globalSettings; " + $"token={tokenKindLog}; company={companyId}; " + $"status={(int)result.StatusCode}; " + "content_type=" + result.Content.Headers.ContentType?.MediaType + "; " + $"attempt={i}/{num}; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}");
				if (result.IsSuccessStatusCode)
				{
					try
					{
						settings = JsonConvert.DeserializeObject<GlobalSettings>(text2);
						if (settings == null)
						{
							_logger.Warn(logArea + "[globalSettings] btv: deserialized null");
							return false;
						}
						return true;
					}
					catch (JsonException ex)
					{
						_logger.Warn(logArea + "[globalSettings] btv JSON error: " + ex.Message + "; body_prefix=" + text2.Substring(0, Math.Min(text2.Length, 240)).Replace("\r", " ").Replace("\n", " "));
						return false;
					}
				}
				LogGlobalSettingsHttpFailureDiagnostics(logArea, result, text, tokenKindLog, i, num, stopwatch.ElapsedMilliseconds, text2);
				if (IsTransientGlobalSettingsHttpError(result.StatusCode) && i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
					continue;
				}
				_logger.Warn(logArea + "[COMPANY][FETCH][FAIL] reason=btv_globalSettings_http_status; " + $"token={tokenKindLog}; status={(int)result.StatusCode}; company={companyId}");
			}
			catch (HttpRequestException ex2)
			{
				_logger.Warn($"{logArea}[globalSettings] btv HttpRequestException ({tokenKindLog}) attempt {i}/{num}: {ex2.Message}");
				if (i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
				}
				continue;
			}
			catch (TaskCanceledException ex3)
			{
				_logger.Warn($"{logArea}[globalSettings] btv timeout ({tokenKindLog}) attempt {i}/{num}: {ex3.Message}");
				if (i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
				}
				continue;
			}
			break;
		}
		return false;
	}

	private bool TryFetchGlobalSettingsControlCompanyWithRetries(HttpClient client, Guid companyId, string bearerToken, string tokenKindLog, string logArea, out GlobalSettings settings)
	{
		settings = null;
		int num = 3;
		string text = $"{_bimcontourUrls.GetProjectControlServer()}/api/app/btcCompany/{companyId}";
		for (int i = 1; i <= num; i++)
		{
			try
			{
				client.SetBearerToken(bearerToken);
				Stopwatch stopwatch = Stopwatch.StartNew();
				HttpResponseMessage result = client.GetAsync(text).GetAwaiter().GetResult();
				string text2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult() ?? string.Empty;
				stopwatch.Stop();
				_logger.Info(logArea + "[COMPANY][FETCH] endpoint=btcCompany_get; " + $"token={tokenKindLog}; company={companyId}; " + $"status={(int)result.StatusCode}; " + "content_type=" + result.Content.Headers.ContentType?.MediaType + "; " + $"attempt={i}/{num}; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}");
				if (result.IsSuccessStatusCode)
				{
					try
					{
						JToken jToken = JObject.Parse(text2)["globalSettings"];
						settings = ((jToken == null || jToken.Type == JTokenType.Null) ? new GlobalSettings() : (jToken.ToObject<GlobalSettings>() ?? new GlobalSettings()));
						return true;
					}
					catch (JsonException ex)
					{
						_logger.Warn(logArea + "[globalSettings] btc JSON error: " + ex.Message + "; body_prefix=" + text2.Substring(0, Math.Min(text2.Length, 240)).Replace("\r", " ").Replace("\n", " "));
						return false;
					}
				}
				LogGlobalSettingsHttpFailureDiagnostics(logArea, result, text, tokenKindLog, i, num, stopwatch.ElapsedMilliseconds, text2);
				if (IsTransientGlobalSettingsHttpError(result.StatusCode) && i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
					continue;
				}
				_logger.Warn(logArea + "[COMPANY][FETCH][FAIL] reason=btcCompany_get_http_status; " + $"token={tokenKindLog}; status={(int)result.StatusCode}; company={companyId}");
			}
			catch (HttpRequestException ex2)
			{
				_logger.Warn($"{logArea}[globalSettings] btc HttpRequestException ({tokenKindLog}) attempt {i}/{num}: {ex2.Message}");
				if (i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
				}
				continue;
			}
			catch (TaskCanceledException ex3)
			{
				_logger.Warn($"{logArea}[globalSettings] btc timeout ({tokenKindLog}) attempt {i}/{num}: {ex3.Message}");
				if (i < num)
				{
					WaitBeforeGlobalSettingsRetry(i, logArea);
				}
				continue;
			}
			break;
		}
		return false;
	}

	private bool TryLoadGlobalSettingsPersonalThenAccess(HttpClient client, Guid companyId, string personalAccessToken, out GlobalSettings settings)
	{
		settings = null;
		try
		{
			string accessToken = SettingsStorage.Instance.Auth.AccessToken;
			if (TryLoadGlobalSettingsForCompany(client, companyId, personalAccessToken, "personal", "[AUTOEXPORT][GLOBAL_SETTINGS]", out settings))
			{
				return true;
			}
			if (string.IsNullOrWhiteSpace(accessToken))
			{
				_logger.Warn("[AUTOEXPORT][GLOBAL_SETTINGS] personal phase failed; no AccessToken in SettingsStorage.Auth for fallback");
				return false;
			}
			_logger.Info("[AUTOEXPORT][GLOBAL_SETTINGS] fallback: trying AccessToken from settings (Value then Control)");
			return TryLoadGlobalSettingsForCompany(client, companyId, accessToken, "access", "[AUTOEXPORT][GLOBAL_SETTINGS]", out settings);
		}
		finally
		{
			client.SetBearerToken(personalAccessToken);
		}
	}

	private void LogGlobalSettingsHttpFailureDiagnostics(string logArea, HttpResponseMessage response, string url, string tokenKindLog, int attempt, int maxAttempts, long elapsedMs, string responseBody)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(logArea + "[HTTP_DIAG] ");
		stringBuilder.Append("url=" + url + "; ");
		stringBuilder.Append("token=" + tokenKindLog + "; ");
		stringBuilder.Append($"attempt={attempt}/{maxAttempts}; ");
		stringBuilder.Append($"elapsed_ms={elapsedMs}; ");
		stringBuilder.Append($"status={(int)response.StatusCode}; ");
		if (!string.IsNullOrEmpty(response.ReasonPhrase))
		{
			stringBuilder.Append("reason=" + response.ReasonPhrase + "; ");
		}
		stringBuilder.Append($"http_ver={response.Version}; ");
		stringBuilder.Append("content_type=" + response.Content.Headers.ContentType?.MediaType + "; ");
		string[] array = new string[7] { "Server", "Via", "Date", "X-Request-Id", "X-Correlation-Id", "Request-Id", "CF-RAY" };
		foreach (string text in array)
		{
			if (response.Headers.TryGetValues(text, out var values))
			{
				stringBuilder.Append(text + "=" + string.Join(",", values) + "; ");
			}
		}
		string value = (string.IsNullOrEmpty(responseBody) ? "" : responseBody.Substring(0, Math.Min(responseBody.Length, 600)).Replace("\r", " ").Replace("\n", " "));
		stringBuilder.Append("body_prefix=").Append(value);
		_logger.Warn(stringBuilder.ToString());
	}

	public bool FetchUserInfo()
	{
		using (HttpClient client = GetAuthorizedHttpClient())
		{
			DiscoveryDocumentResponse result = client.GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest
			{
				Address = _bimcontourUrls.GetAuthorityServer()
			}).GetAwaiter().GetResult();
			if (result.IsError)
			{
				return false;
			}
			try
			{
				UserInfoResponse result2 = client.GetUserInfoAsync(new UserInfoRequest
				{
					Address = result.UserInfoEndpoint,
					Token = AccessToken
				}).GetAwaiter().GetResult();
				if (result2.IsError)
				{
					return false;
				}
				UserInfo = result2;
				IsAdmin = UserInfo.Claims.FirstOrDefault((Claim x) => x.Type == "role")?.Value == "admin";
				if (!FetchCompanies())
				{
					return false;
				}
				IsLogged = true;
				OnLoggedIn();
			}
			catch (Exception ex)
			{
				_logger.Error("FetchUserInfo вызов не удался");
				_logger.Error(ex.Message);
				_logger.Error(ex.StackTrace);
				_logger.Error(ex.Source);
				return false;
			}
		}
		return true;
	}

	public void SetAgentButtonVisible()
	{
		try
		{
			if (IsAdmin)
			{
				App.Instance.SetAgentButtonVisible(value: true);
			}
			else
			{
				App.Instance.SetAgentButtonVisible(value: false);
			}
		}
		catch (Exception ex)
		{
			_logger.Error(ex.Message);
			App.Instance.SetControlButtonVisible(value: false);
		}
	}

	public void SetControlButtonVisible()
	{
		try
		{
			if (SelectedCompany == null)
			{
				return;
			}
			if (SelectedCompany.IsImportEnable)
			{
				using (HttpClient httpClient = GetAuthorizedHttpClient())
				{
					SetAuthorization(httpClient);
					bool controlButtonVisible = bool.Parse(JToken.Parse(httpClient.GetStringAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/resourceRoleDashboard/hasAccessDesignerPlugin/{SelectedCompany.Id}").GetAwaiter().GetResult())["result"].ToString());
					App.Instance.SetControlButtonVisible(controlButtonVisible);
					return;
				}
			}
			App.Instance.SetControlButtonVisible(value: false);
		}
		catch (Exception ex)
		{
			_logger.Error("SetControlButtonVisible запрос resourceRoleDashboard/hasAccessDesignerPlugin прошел с ошибкой");
			_logger.Error(ex.Message);
			_logger.Error(ex.StackTrace);
			_logger.Error(ex.Source);
			App.Instance.SetControlButtonVisible(value: false);
		}
	}

	public void SetAuthorization(HttpClient client)
	{
		client.SetBearerToken(AccessToken);
	}

	public Guid GetCompanyId()
	{
		if (SelectedCompany == null)
		{
			return Guid.Empty;
		}
		return SelectedCompany.Id;
	}

	public bool FetchProjects()
	{
		try
		{
			using HttpClient httpClient = new HttpClient();
			SetAuthorization(httpClient);
			HttpResponseMessage result = httpClient.GetAsync($"{_bimcontourUrls.GetProjectControlServer()}/api/app/project/{SelectedCompany.Id}/byCompanyId").GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				return false;
			}
			JArray jArray = JArray.Parse(result.Content.ReadAsStringAsync().GetAwaiter().GetResult());
			Projects = jArray.ToObject<List<ProjectDto>>();
			HttpResponseMessage result2 = httpClient.GetAsync($"{_bimcontourUrls.GetProjectControlServer()}/api/app/analysis/byCompanyId/{SelectedCompany.Id}").GetAwaiter().GetResult();
			if (!result2.IsSuccessStatusCode)
			{
				return false;
			}
			ObservableCollection<BtcAnalysisResultDto> source = JArray.Parse(result2.Content.ReadAsStringAsync().GetAwaiter().GetResult()).ToObject<ObservableCollection<BtcAnalysisResultDto>>();
			foreach (ProjectDto project in Projects)
			{
				foreach (UnionModelDto unionModel in project.UnionModels)
				{
					unionModel.AnalysisResults = new ObservableCollection<BtcAnalysisResultDto>(source.Where((BtcAnalysisResultDto x) => x.ProjId == project.Id && x.ModelId == unionModel.Id));
					project.AllModels.Add(unionModel);
				}
				foreach (FolderDto folder in project.Folders)
				{
					foreach (BaseModel model in GetAllModelsByFolder(folder))
					{
						model.AnalysisResults = new ObservableCollection<BtcAnalysisResultDto>(source.Where((BtcAnalysisResultDto x) => x.ProjId == project.Id && x.ModelId == model.Id));
						project.AllModels.Add(model);
					}
				}
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public List<BtcAnalysisResultDto> GetAnalysis()
	{
		try
		{
			using HttpClient httpClient = new HttpClient();
			SetAuthorization(httpClient);
			HttpResponseMessage result = httpClient.GetAsync($"{_bimcontourUrls.GetProjectControlServer()}/api/app/analysis/byCompanyId/{SelectedCompany.Id}").GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				return new List<BtcAnalysisResultDto>();
			}
			return JArray.Parse(result.Content.ReadAsStringAsync().GetAwaiter().GetResult()).ToObject<List<BtcAnalysisResultDto>>();
		}
		catch (Exception)
		{
			return new List<BtcAnalysisResultDto>();
		}
	}

	internal bool CheckPossibilityToSendModel()
	{
		try
		{
			using HttpClient httpClient = GetAuthorizedHttpClient();
			SetAuthorization(httpClient);
			HttpResponseMessage result = httpClient.GetAsync($"{_bimcontourUrls.GetModelsServer()}/api/app/metaModels/{SelectedCompany.Id}/canCRUD").GetAwaiter().GetResult();
			int statusCode = (int)result.StatusCode;
			switch (statusCode)
			{
			case 403:
				MessageBox.Show(Strings.CompanyHasNoActiveLicenses);
				return false;
			case 400:
			case 401:
			case 402:
			case 404:
			case 405:
			case 406:
			case 407:
			case 408:
			case 409:
			case 410:
			case 411:
			case 412:
			case 413:
			case 414:
			case 415:
			case 416:
			case 417:
			case 418:
			case 419:
			case 420:
			case 421:
			case 422:
			case 423:
			case 424:
			case 425:
			case 426:
			case 427:
			case 428:
			case 429:
			case 430:
			case 431:
			case 432:
			case 433:
			case 434:
			case 435:
			case 436:
			case 437:
			case 438:
			case 439:
			case 440:
			case 441:
			case 442:
			case 443:
			case 444:
			case 445:
			case 446:
			case 447:
			case 448:
			case 449:
			case 450:
			case 451:
			case 452:
			case 453:
			case 454:
			case 455:
			case 456:
			case 457:
			case 458:
			case 459:
			case 460:
			case 461:
			case 462:
			case 463:
			case 464:
			case 465:
			case 466:
			case 467:
			case 468:
			case 469:
			case 470:
			case 471:
			case 472:
			case 473:
			case 474:
			case 475:
			case 476:
			case 477:
			case 478:
			case 479:
			case 480:
			case 481:
			case 482:
			case 483:
			case 484:
			case 485:
			case 486:
			case 487:
			case 488:
			case 489:
			case 490:
			case 491:
			case 492:
			case 493:
			case 494:
			case 495:
			case 496:
			case 497:
			case 498:
			case 499:
				MessageBox.Show(Strings.InvalidToken);
				LogoutAsync();
				return false;
			default:
				if (statusCode >= 500)
				{
					MessageBox.Show(Strings.ModelServerNowUpdate);
					return false;
				}
				if (!result.IsSuccessStatusCode)
				{
					MessageBox.Show(Strings.ModelServerNowUpdate);
					return false;
				}
				if (!JsonConvert.DeserializeObject<AccessRight>(result.Content.ReadAsStringAsync().GetAwaiter().GetResult()).Create)
				{
					string result2 = httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/company/{SelectedCompany.Id}/role").GetAwaiter().GetResult()
						.Content.ReadAsStringAsync().GetAwaiter().GetResult();
					MessageBox.Show(Strings.UserWithThisRoleCanNotCreateModels + " " + result2);
					return false;
				}
				break;
			}
		}
		catch (Exception)
		{
			MessageBox.Show(Strings.ModelServerNowUpdate);
			return false;
		}
		return true;
	}

	internal async Task<bool> CheckAuthByPersonalToken(Guid selectedCompanyId, string token)
	{
		try
		{
			_logger.Info("[AUTOEXPORT][AUTH][CHECK][START] " + $"company={selectedCompanyId}; " + $"token_present={!string.IsNullOrEmpty(token)}");
			using HttpClient httpClient = GetAuthorizedHttpClient();
			string authorityServer = _bimcontourUrls.GetAuthorityServer();
			httpClient.SetBearerToken(token);
			HttpResponseMessage result = httpClient.GetAsync($"{authorityServer}/api/app/company/check-authorization-method/{selectedCompanyId}").GetAwaiter().GetResult();
			_logger.Info("[AUTOEXPORT][AUTH][CHECK] endpoint=check-authorization-method; " + $"status={(int)result.StatusCode}; " + $"company={selectedCompanyId}");
			if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
			{
				MessageBox.Show("Персональный токен просрочен, требуется создать новый в личном кабинете.");
				_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=unauthorized_401; " + $"company={selectedCompanyId}");
				return false;
			}
			string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
			_logger.Info("[AUTOEXPORT][AUTH][CHECK] body_prefix=" + result2.Substring(0, Math.Min(result2.Length, 160)).Replace(Environment.NewLine, " "));
			if (!TryParseCompanyCheckAuthorizationResponse(result2, out var authorizationSucceeded, out var errorMessage))
			{
				MessageBox.Show(errorMessage ?? "Не удалось разобрать ответ сервера при проверке токена.");
				return false;
			}
			if (errorMessage != null)
			{
				MessageBox.Show(errorMessage);
				return false;
			}
			if (authorizationSucceeded)
			{
				HttpResponseMessage result3 = httpClient.GetAsync($"{_bimcontourUrls.GetModelsServer()}/api/app/metaModels/{selectedCompanyId}/canCRUD").GetAwaiter().GetResult();
				_logger.Info("[AUTOEXPORT][AUTH][CHECK] endpoint=canCRUD; " + $"status={(int)result3.StatusCode}; " + $"company={selectedCompanyId}");
				int statusCode = (int)result3.StatusCode;
				switch (statusCode)
				{
				case 403:
					MessageBox.Show("В компании нет действующих лицензий.");
					_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=no_license_403; " + $"company={selectedCompanyId}");
					return false;
				case 400:
				case 401:
				case 402:
				case 404:
				case 405:
				case 406:
				case 407:
				case 408:
				case 409:
				case 410:
				case 411:
				case 412:
				case 413:
				case 414:
				case 415:
				case 416:
				case 417:
				case 418:
				case 419:
				case 420:
				case 421:
				case 422:
				case 423:
				case 424:
				case 425:
				case 426:
				case 427:
				case 428:
				case 429:
				case 430:
				case 431:
				case 432:
				case 433:
				case 434:
				case 435:
				case 436:
				case 437:
				case 438:
				case 439:
				case 440:
				case 441:
				case 442:
				case 443:
				case 444:
				case 445:
				case 446:
				case 447:
				case 448:
				case 449:
				case 450:
				case 451:
				case 452:
				case 453:
				case 454:
				case 455:
				case 456:
				case 457:
				case 458:
				case 459:
				case 460:
				case 461:
				case 462:
				case 463:
				case 464:
				case 465:
				case 466:
				case 467:
				case 468:
				case 469:
				case 470:
				case 471:
				case 472:
				case 473:
				case 474:
				case 475:
				case 476:
				case 477:
				case 478:
				case 479:
				case 480:
				case 481:
				case 482:
				case 483:
				case 484:
				case 485:
				case 486:
				case 487:
				case 488:
				case 489:
				case 490:
				case 491:
				case 492:
				case 493:
				case 494:
				case 495:
				case 496:
				case 497:
				case 498:
				case 499:
					MessageBox.Show(Strings.InvalidToken);
					_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=client_error_4xx; " + $"status={statusCode}; " + $"company={selectedCompanyId}");
					return false;
				default:
					if (statusCode >= 500 || !result3.IsSuccessStatusCode)
					{
						MessageBox.Show(Strings.ModelServerNowUpdate);
						_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=server_error_5xx; " + $"status={statusCode}; " + $"company={selectedCompanyId}");
						return false;
					}
					if (!JsonConvert.DeserializeObject<AccessRight>(result3.Content.ReadAsStringAsync().GetAwaiter().GetResult()).Create)
					{
						string result4 = httpClient.GetAsync($"{_bimcontourUrls.GetAuthorityServer()}/api/app/company/{SelectedCompany.Id}/role").GetAwaiter().GetResult()
							.Content.ReadAsStringAsync().GetAwaiter().GetResult();
						MessageBox.Show(Strings.UserWithThisRoleCanNotCreateModels + " " + result4);
						_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=role_create_denied; " + $"company={selectedCompanyId}; " + "role=" + result4);
						return false;
					}
					_logger.Info("[AUTOEXPORT][AUTH][CHECK][OK] " + $"company={selectedCompanyId}");
					return true;
				}
			}
			_logger.Warn("[AUTOEXPORT][AUTH][CHECK][FAIL] reason=authorization_false; " + $"company={selectedCompanyId}");
			return false;
		}
		catch (Exception ex)
		{
			_logger.Error("[AUTOEXPORT][AUTH][CHECK][EX] " + $"company={selectedCompanyId}; " + "message=" + ex.Message);
			LogManager.LogFactory.GetCurrentClassLogger().Error(ex.Message + ex.StackTrace);
			LogManager.SendExternalLog(ex);
			MessageBox.Show("Ошибка при проверке персонального токена: " + ex.Message + ex.StackTrace);
			return false;
		}
	}

	private static bool TryParseCompanyCheckAuthorizationResponse(string responseBody, out bool authorizationSucceeded, out string errorMessage)
	{
		authorizationSucceeded = false;
		errorMessage = null;
		if (string.IsNullOrWhiteSpace(responseBody))
		{
			errorMessage = "Пустой ответ сервера.";
			return false;
		}
		JObject jObject;
		try
		{
			jObject = JObject.Parse(responseBody);
		}
		catch (JsonException)
		{
			errorMessage = "Некорректный ответ сервера (не JSON).";
			return false;
		}
		if (jObject["error"] is JObject jObject2)
		{
			errorMessage = jObject2["message"]?.Value<string>() ?? "Ошибка сервера.";
			return true;
		}
		JToken jToken = jObject["succeeded"];
		if (jToken != null && jToken.Type != JTokenType.Null)
		{
			authorizationSucceeded = jToken.Value<bool>();
			return true;
		}
		errorMessage = "Неожиданный формат ответа сервера.";
		return false;
	}
}
