using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Forms;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Dtos.ExportBySchedule;

public class Settings : ObservableValidator
{
	[ObservableProperty]
	public bool exportByScheduleIsActive;

	[ObservableProperty]
	public int minutesInDay = 1440;

	[ObservableProperty]
	public bool allowUpgradeFromOlderModel;

	[ObservableProperty]
	public string personalAccessToken = "";

	[ObservableProperty]
	public ObservableCollection<ExportEntity> exportEntities = new ObservableCollection<ExportEntity>();

	private SettingsFileLock _settingsLock;

	public readonly string _directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "ExportBySchedule");

	public static Settings Instance { get; private set; } = new Settings();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ExportByScheduleIsActive
	{
		get
		{
			return exportByScheduleIsActive;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(exportByScheduleIsActive, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportByScheduleIsActive);
				exportByScheduleIsActive = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportByScheduleIsActive);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int MinutesInDay
	{
		get
		{
			return minutesInDay;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(minutesInDay, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MinutesInDay);
				minutesInDay = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MinutesInDay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AllowUpgradeFromOlderModel
	{
		get
		{
			return allowUpgradeFromOlderModel;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(allowUpgradeFromOlderModel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AllowUpgradeFromOlderModel);
				allowUpgradeFromOlderModel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AllowUpgradeFromOlderModel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PersonalAccessToken
	{
		get
		{
			return personalAccessToken;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(personalAccessToken, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PersonalAccessToken);
				personalAccessToken = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PersonalAccessToken);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<ExportEntity> ExportEntities
	{
		get
		{
			return exportEntities;
		}
		set
		{
			if (!EqualityComparer<ObservableCollection<ExportEntity>>.Default.Equals(exportEntities, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportEntities);
				exportEntities = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportEntities);
			}
		}
	}

	public bool TryReadSettings(int revitVersion, Guid selectedCompanyGuid)
	{
		string path = Path.Combine(_directoryPath, $"settings_{revitVersion}_{selectedCompanyGuid}.json");
		if (!File.Exists(path))
		{
			Instance = new Settings();
			return true;
		}
		try
		{
			using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				using StreamReader streamReader = new StreamReader(stream);
				string value = streamReader.ReadToEnd();
				Instance.ExportEntities.Clear();
				JsonConvert.PopulateObject(value, Instance, new JsonSerializerSettings
				{
					TypeNameHandling = TypeNameHandling.All
				});
				foreach (ExportEntity exportEntity in Instance.ExportEntities)
				{
					exportEntity.Initialize();
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void LockSettingFile(int revitVersion, Guid selectedCompanyGuid)
	{
		_settingsLock = new SettingsFileLock(Path.Combine(_directoryPath, $"settings_{revitVersion}_{selectedCompanyGuid.ToString()}.json"));
	}

	public void UnlockSettingFile()
	{
		_settingsLock?.Dispose();
		_settingsLock = null;
	}

	public bool IsSettingAvailable(int revitVersion, Guid selectedCompanyGuid)
	{
		string text = Path.Combine(_directoryPath, $"settings_{revitVersion}_{selectedCompanyGuid.ToString()}.json");
		try
		{
			if (!File.Exists(text))
			{
				return true;
			}
			using (new FileStream(text, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
			{
			}
			return true;
		}
		catch (IOException)
		{
			MessageBox.Show("Файл настроек " + text + " используется другим процессом. Требуется освободить его для выполнения экспорта по расписанию.");
			return false;
		}
	}

	public void WriteSettings(int revitVersion, Guid selectedCompanyGuid)
	{
		try
		{
			if (!Directory.Exists(_directoryPath))
			{
				Directory.CreateDirectory(_directoryPath);
			}
			string path = Path.Combine(_directoryPath, $"settings_{revitVersion}_{selectedCompanyGuid}.json");
			string value = JsonConvert.SerializeObject(Instance, new JsonSerializerSettings
			{
				Formatting = Formatting.Indented,
				TypeNameHandling = TypeNameHandling.All,
				ContractResolver = new IgnoreFieldsResolver()
			});
			using FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(value);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Ошибка при сохранении настроек:\n" + ex.Message, "Ошибка");
		}
	}
}
