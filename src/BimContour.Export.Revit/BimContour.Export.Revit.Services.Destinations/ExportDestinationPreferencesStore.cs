using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using BimContour.Export.Revit.Models.Destinations;
using NLog;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Services.Destinations;

public static class ExportDestinationPreferencesStore
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private static string GetDirectory()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "ExportDestinations");
	}

	private static string GetFilePath(Guid companyId, string userKey)
	{
		string arg = string.Concat((userKey ?? "anonymous").Select((char c) => (!Enumerable.Contains(Path.GetInvalidFileNameChars(), c)) ? c : '_'));
		return Path.Combine(GetDirectory(), $"destinations_{companyId:N}_{arg}.json");
	}

	public static string GetCurrentUserKey()
	{
		try
		{
			IEnumerable<Claim> enumerable = AuthManager.Instance?.UserInfo?.Claims ?? AuthManager.Instance?.User?.Claims;
			if (enumerable == null)
			{
				return "anonymous";
			}
			string text = enumerable.FirstOrDefault((Claim c) => string.Equals(c.Type, "email", StringComparison.OrdinalIgnoreCase) || c.Type.EndsWith("/email", StringComparison.OrdinalIgnoreCase))?.Value;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			string text2 = enumerable.FirstOrDefault((Claim c) => string.Equals(c.Type, "sub", StringComparison.OrdinalIgnoreCase))?.Value;
			return string.IsNullOrWhiteSpace(text2) ? "anonymous" : text2;
		}
		catch
		{
			return "anonymous";
		}
	}

	public static ExportDestinationPreferences Load(Guid companyId)
	{
		try
		{
			string filePath = GetFilePath(companyId, GetCurrentUserKey());
			if (!File.Exists(filePath))
			{
				return new ExportDestinationPreferences();
			}
			return JsonConvert.DeserializeObject<ExportDestinationPreferences>(File.ReadAllText(filePath)) ?? new ExportDestinationPreferences();
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "Failed to load export destination preferences");
			return new ExportDestinationPreferences();
		}
	}

	public static void Save(Guid companyId, ExportDestinationPreferences preferences)
	{
		try
		{
			Directory.CreateDirectory(GetDirectory());
			string filePath = GetFilePath(companyId, GetCurrentUserKey());
			string contents = JsonConvert.SerializeObject(preferences, Formatting.Indented);
			File.WriteAllText(filePath, contents);
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "Failed to save export destination preferences");
		}
	}

	public static ExportDestinationPath GetLast(Guid companyId, BimContourCoreServiceKind service)
	{
		if (!Load(companyId).LastPaths.TryGetValue(service.ToString().ToLowerInvariant(), out var value))
		{
			return ExportDestinationPath.Empty;
		}
		return value ?? ExportDestinationPath.Empty;
	}

	public static ExportDestinationPath GetDefault(Guid companyId, BimContourCoreServiceKind service)
	{
		if (!Load(companyId).DefaultPaths.TryGetValue(service.ToString().ToLowerInvariant(), out var value))
		{
			return ExportDestinationPath.Empty;
		}
		return value ?? ExportDestinationPath.Empty;
	}

	public static void RememberLast(Guid companyId, BimContourCoreServiceKind service, ExportDestinationPath path)
	{
		ExportDestinationPreferences exportDestinationPreferences = Load(companyId);
		string key = service.ToString().ToLowerInvariant();
		if (path == null || path.IsEmpty)
		{
			exportDestinationPreferences.LastPaths.Remove(key);
		}
		else
		{
			exportDestinationPreferences.LastPaths[key] = path.Clone();
		}
		Save(companyId, exportDestinationPreferences);
	}

	public static void SetDefault(Guid companyId, BimContourCoreServiceKind service, ExportDestinationPath path)
	{
		ExportDestinationPreferences exportDestinationPreferences = Load(companyId);
		string key = service.ToString().ToLowerInvariant();
		if (path == null || path.IsEmpty)
		{
			exportDestinationPreferences.DefaultPaths.Remove(key);
		}
		else
		{
			exportDestinationPreferences.DefaultPaths[key] = path.Clone();
		}
		Save(companyId, exportDestinationPreferences);
	}
}
