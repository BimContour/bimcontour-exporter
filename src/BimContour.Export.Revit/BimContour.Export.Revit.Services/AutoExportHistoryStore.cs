using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Models.ExportBySchedule;
using NLog;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Services;

public static class AutoExportHistoryStore
{
	private const int MaxEntries = 3000;

	private static readonly object Sync = new object();

	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	public static string GetHistoryFilePath(int revitVersion, Guid companyGuid)
	{
		return Path.Combine(Settings.Instance._directoryPath, $"autoexport_history_{revitVersion}_{companyGuid:N}.json");
	}

	public static void Append(int revitVersion, Guid companyGuid, AutoExportHistoryEntry entry)
	{
		if (companyGuid == Guid.Empty)
		{
			return;
		}
		try
		{
			lock (Sync)
			{
				string historyFilePath = GetHistoryFilePath(revitVersion, companyGuid);
				string directoryName = Path.GetDirectoryName(historyFilePath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				AutoExportHistoryFile autoExportHistoryFile;
				if (File.Exists(historyFilePath))
				{
					string value = File.ReadAllText(historyFilePath);
					autoExportHistoryFile = (string.IsNullOrWhiteSpace(value) ? new AutoExportHistoryFile() : (JsonConvert.DeserializeObject<AutoExportHistoryFile>(value) ?? new AutoExportHistoryFile()));
				}
				else
				{
					autoExportHistoryFile = new AutoExportHistoryFile();
				}
				autoExportHistoryFile.Entries.Add(entry);
				if (autoExportHistoryFile.Entries.Count > 3000)
				{
					int count = autoExportHistoryFile.Entries.Count - 3000;
					autoExportHistoryFile.Entries = autoExportHistoryFile.Entries.Skip(count).ToList();
				}
				string contents = JsonConvert.SerializeObject(autoExportHistoryFile, new JsonSerializerSettings
				{
					Formatting = Formatting.Indented
				});
				File.WriteAllText(historyFilePath, contents);
			}
		}
		catch (Exception exception)
		{
			Logger.Error(exception, "[AUTOEXPORT][HISTORY][APPEND][FAIL] не удалось записать журнал (Revit {0}, компания {1}).", revitVersion, companyGuid);
		}
	}

	public static IReadOnlyList<AutoExportHistoryEntry> Load(int revitVersion, Guid companyGuid)
	{
		if (companyGuid == Guid.Empty)
		{
			return Array.Empty<AutoExportHistoryEntry>();
		}
		try
		{
			string historyFilePath = GetHistoryFilePath(revitVersion, companyGuid);
			if (!File.Exists(historyFilePath))
			{
				return Array.Empty<AutoExportHistoryEntry>();
			}
			string value = File.ReadAllText(historyFilePath);
			if (string.IsNullOrWhiteSpace(value))
			{
				return Array.Empty<AutoExportHistoryEntry>();
			}
			AutoExportHistoryFile autoExportHistoryFile = JsonConvert.DeserializeObject<AutoExportHistoryFile>(value);
			if (autoExportHistoryFile?.Entries == null || autoExportHistoryFile.Entries.Count == 0)
			{
				return Array.Empty<AutoExportHistoryEntry>();
			}
			return autoExportHistoryFile.Entries;
		}
		catch (Exception exception)
		{
			string historyFilePath2 = GetHistoryFilePath(revitVersion, companyGuid);
			Logger.Error(exception, "[AUTOEXPORT][HISTORY][LOAD][FAIL] не удалось прочитать журнал (файл {0}).", historyFilePath2);
			return Array.Empty<AutoExportHistoryEntry>();
		}
	}
}
