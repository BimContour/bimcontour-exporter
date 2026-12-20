using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Services;
using NLog;
using NLog.Config;
using NLog.Layouts;
using NLog.Targets;

namespace BimContour.Export.Revit;

public class LogManager
{
	private static string Path = "BimContourCore\\Revit\\logs";

	private LogFactory _logFactory;

	private static LogManager _instance = new LogManager();

	public static LogFactory LogFactory => _instance._logFactory;

	private LogManager()
	{
		string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Path);
		WebServiceTarget webServiceTarget = new WebServiceTarget
		{
			Name = "ExternalLog",
			Parameters = 
			{
				new MethodCallParameter("UserEmail", new SimpleLayout("${event-properties:item=UserEmail}")),
				new MethodCallParameter("ExceptionMessage", new SimpleLayout("${event-properties:item=ExceptionMessage}")),
				new MethodCallParameter("Service", new SimpleLayout("${event-properties:item=Service}")),
				new MethodCallParameter("CompanyId", new Layout<Guid>("${event-properties:item=CompanyId}")),
				new MethodCallParameter("AdditionalInfo", new SimpleLayout("${event-properties:item=AdditionalInfo}")),
				new MethodCallParameter("Date", new Layout<DateTime>("${date}")),
				new MethodCallParameter("req", new JsonLayout
				{
					IncludeEventProperties = true
				})
			},
			Protocol = WebServiceProtocol.JsonPost,
			Url = BimContourCoreUrls.Instance.GetModelsServer() + "/api/app/externalLog"
		};
		_logFactory = new LogFactory().Setup().LoadConfiguration((ISetupLoadConfigurationBuilder builder) =>
		{
			FileTarget target = new FileTarget("logfile")
			{
				FileName = path + "\\${shortdate}.log"
			};
			builder.Configuration.AddRule(LogLevel.Info, LogLevel.Fatal, target);
			// BimContour Exporter writes diagnostics locally only. The recovered cloud
			// telemetry target is intentionally not attached until a compatible backend exists.
		}).LogFactory;
	}

	public static void SendExternalLog(Exception e)
	{
		Logger logger = LogFactory.GetLogger("ExternalLog");
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Error, "ExternalLog", "Some error");
		string text = "";
		text = ((AuthManager.Instance.User == null) ? AuthManager.Instance.UserInfo?.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value : AuthManager.Instance.User.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value);
		logEventInfo.Properties["UserEmail"] = text;
		logEventInfo.Properties["ExceptionMessage"] = e.Message;
		logEventInfo.Properties["AdditionalInfo"] = e.StackTrace;
		logEventInfo.Properties["CompanyId"] = AuthManager.Instance?.SelectedCompany?.Id;
		logEventInfo.Properties["Service"] = "Revit";
		logger.Error(logEventInfo);
	}

	public static void SendExternalLogSendResultAutoExport(SendResultModel sendResult, string message, LogLevel logLevel)
	{
		LogEventInfo logEventInfo = new LogEventInfo(logLevel, "ExternalLog", message);
		Logger logger = LogFactory.GetLogger("ExternalLog");
		string text = "";
		text = ((AuthManager.Instance.User == null) ? AuthManager.Instance.UserInfo?.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value : AuthManager.Instance.User.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value);
		logEventInfo.Properties["UserEmail"] = text;
		logEventInfo.Properties["AdditionalInfo"] = message;
		logEventInfo.Properties["ExceptionMessage"] = sendResult.Exception?.Message;
		logEventInfo.Properties["CompanyId"] = AuthManager.Instance?.SelectedCompany?.Id;
		logEventInfo.Properties["Service"] = "Revit";
		if (logLevel == LogLevel.Info)
		{
			logger.Info(logEventInfo);
		}
		else
		{
			logger.Error(logEventInfo);
		}
	}

	public static void SendExternalLogSendResultAutoExport(string message)
	{
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Error, "ExternalLog", message);
		Logger logger = LogFactory.GetLogger("ExternalLog");
		string text = "";
		text = ((AuthManager.Instance.User == null) ? AuthManager.Instance.UserInfo?.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value : AuthManager.Instance.User.Claims.FirstOrDefault((Claim x) => x.Type == "email")?.Value);
		logEventInfo.Properties["UserEmail"] = text;
		logEventInfo.Properties["AdditionalInfo"] = message;
		logEventInfo.Properties["ExceptionMessage"] = "";
		logEventInfo.Properties["CompanyId"] = AuthManager.Instance?.SelectedCompany?.Id;
		logEventInfo.Properties["Service"] = "Revit";
		logger.Error(logEventInfo);
	}
}
