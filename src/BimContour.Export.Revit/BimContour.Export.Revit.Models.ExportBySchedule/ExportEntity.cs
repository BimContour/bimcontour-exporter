using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using BimContour.Export.Revit.Enums.Autoexport;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Models.ExportPdf;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using NLog;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public abstract class ExportEntity : ObservableValidator
{
	private static readonly ILogger _logger = LogManager.LogFactory.GetCurrentClassLogger();

	private readonly int _maxInterval = 999;

	private readonly int _minInterval = 1;

	[ObservableProperty]
	public int exportDayForMonthFrequency = 1;

	[ObservableProperty]
	public ExportFrequency frequency;

	[ObservableProperty]
	public int interval = 1;

	[ObservableProperty]
	private ObservableCollection<DayOfWeek> _selectedDaysOfWeek = new ObservableCollection<DayOfWeek>();

	[ObservableProperty]
	public TimeSpan timeOfSent = new TimeSpan(0, 0, 0);

	[ObservableProperty]
	public List<DateTime> exportDateTimes = new List<DateTime>();

	[ObservableProperty]
	public DateTime lastTimeSettingChangedTime;

	[ObservableProperty]
	private string path;

	[ObservableProperty]
	private bool isExportActive = true;

	[ObservableProperty]
	private ExportDestinationPath valueDestination = ExportDestinationPath.Empty;

	[ObservableProperty]
	private ExportDestinationPath controlDestination = ExportDestinationPath.Empty;

	[ObservableProperty]
	private bool exportSheets;

	[ObservableProperty]
	private List<SheetFilterRule> sheetFilterRules = new List<SheetFilterRule>();

	[ObservableProperty]
	private bool exportTimeSettingsChangedByUser;

	[JsonIgnore]
	[ObservableProperty]
	public DateTime nextExportDateTime;

	[JsonIgnore]
	private bool _isDaysPopupOpen;

	[JsonIgnore]
	private bool _isDeserializing;

	[JsonIgnore]
	private List<DayOfWeek> _lastSelectedDays = new List<DayOfWeek>();

	[JsonIgnore]
	public string ValueDestinationDisplay
	{
		get
		{
			if (ValueDestination != null && !ValueDestination.IsEmpty)
			{
				return ValueDestination.DisplayPath;
			}
			return (LocalizationManager.Instance.Localize("DestSelectFolder") as string) ?? "Выберите папку";
		}
	}

	[JsonIgnore]
	public string ControlDestinationDisplay
	{
		get
		{
			if (ControlDestination != null && !ControlDestination.IsEmpty)
			{
				return ControlDestination.DisplayPath;
			}
			return (LocalizationManager.Instance.Localize("DestSelectFolder") as string) ?? "Выберите папку";
		}
	}

	[JsonIgnore]
	public bool HasSheetFilterRules
	{
		get
		{
			if (SheetFilterRules != null)
			{
				return SheetFilterRules.Any((SheetFilterRule r) => r?.IsComplete ?? false);
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsPathExist
	{
		get
		{
			if (string.IsNullOrEmpty(Path))
			{
				return false;
			}
			if (!(this is ExportFolder))
			{
				return File.Exists(Path);
			}
			return Directory.Exists(Path);
		}
	}

	[JsonIgnore]
	public bool IsDaysPopupOpen
	{
		get
		{
			return _isDaysPopupOpen;
		}
		set
		{
			SetProperty(ref _isDaysPopupOpen, value, "IsDaysPopupOpen");
		}
	}

	[JsonIgnore]
	public ObservableCollection<DayOfWeekItem> DaysOfWeekItems
	{
		get
		{
			ObservableCollection<DayOfWeekItem> observableCollection = new ObservableCollection<DayOfWeekItem>();
			foreach (DayOfWeek item in Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>().Skip(1)
				.Concat(new DayOfWeek[1]))
			{
				observableCollection.Add(new DayOfWeekItem(item, GetLongName(item), GetShortName(item), SelectedDaysOfWeek.Contains(item), UpdateSelectedDays));
			}
			return observableCollection;
		}
	}

	[JsonIgnore]
	public string SelectedDaysShortDescription
	{
		get
		{
			if (Frequency != ExportFrequency.Weekly || !SelectedDaysOfWeek.Any())
			{
				return "Не выбрано";
			}
			IEnumerable<string> values = SelectedDaysOfWeek.OrderBy((DayOfWeek day) => (int)((day != DayOfWeek.Sunday) ? day : ((DayOfWeek)7))).Select(GetShortName);
			return string.Join(", ", values);
		}
	}

	[JsonIgnore]
	public string SelectedDaysDescription
	{
		get
		{
			if (Frequency != ExportFrequency.Weekly || !SelectedDaysOfWeek.Any())
			{
				return "Дни недели не выбраны";
			}
			IEnumerable<string> values = SelectedDaysOfWeek.OrderBy((DayOfWeek day) => (int)((day != DayOfWeek.Sunday) ? day : ((DayOfWeek)7))).Select(GetLongName);
			return string.Join(", ", values);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int ExportDayForMonthFrequency
	{
		get
		{
			return exportDayForMonthFrequency;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(exportDayForMonthFrequency, value))
			{
				int oldValue = exportDayForMonthFrequency;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportDayForMonthFrequency);
				exportDayForMonthFrequency = value;
				OnExportDayForMonthFrequencyChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportDayForMonthFrequency);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ExportFrequency Frequency
	{
		get
		{
			return frequency;
		}
		set
		{
			if (!EqualityComparer<ExportFrequency>.Default.Equals(frequency, value))
			{
				ExportFrequency oldValue = frequency;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Frequency);
				frequency = value;
				OnFrequencyChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Frequency);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int Interval
	{
		get
		{
			return interval;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(interval, value))
			{
				int oldValue = interval;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Interval);
				interval = value;
				OnIntervalChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Interval);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<DayOfWeek> SelectedDaysOfWeek
	{
		get
		{
			return _selectedDaysOfWeek;
		}
		set
		{
			if (!EqualityComparer<ObservableCollection<DayOfWeek>>.Default.Equals(_selectedDaysOfWeek, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedDaysOfWeek);
				_selectedDaysOfWeek = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedDaysOfWeek);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public TimeSpan TimeOfSent
	{
		get
		{
			return timeOfSent;
		}
		set
		{
			if (!EqualityComparer<TimeSpan>.Default.Equals(timeOfSent, value))
			{
				TimeSpan oldValue = timeOfSent;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TimeOfSent);
				timeOfSent = value;
				OnTimeOfSentChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TimeOfSent);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public List<DateTime> ExportDateTimes
	{
		get
		{
			return exportDateTimes;
		}
		set
		{
			if (!EqualityComparer<List<DateTime>>.Default.Equals(exportDateTimes, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportDateTimes);
				exportDateTimes = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportDateTimes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime LastTimeSettingChangedTime
	{
		get
		{
			return lastTimeSettingChangedTime;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(lastTimeSettingChangedTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LastTimeSettingChangedTime);
				lastTimeSettingChangedTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LastTimeSettingChangedTime);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(path, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Path);
				path = value;
				OnPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Path);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsExportActive
	{
		get
		{
			return isExportActive;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isExportActive, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsExportActive);
				isExportActive = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsExportActive);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ExportDestinationPath ValueDestination
	{
		get
		{
			return valueDestination;
		}
		set
		{
			if (!EqualityComparer<ExportDestinationPath>.Default.Equals(valueDestination, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ValueDestination);
				valueDestination = value;
				OnValueDestinationChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ValueDestination);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ExportDestinationPath ControlDestination
	{
		get
		{
			return controlDestination;
		}
		set
		{
			if (!EqualityComparer<ExportDestinationPath>.Default.Equals(controlDestination, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ControlDestination);
				controlDestination = value;
				OnControlDestinationChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ControlDestination);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ExportSheets
	{
		get
		{
			return exportSheets;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(exportSheets, value))
			{
				bool oldValue = exportSheets;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportSheets);
				exportSheets = value;
				OnExportSheetsChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportSheets);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public List<SheetFilterRule> SheetFilterRules
	{
		get
		{
			return sheetFilterRules;
		}
		set
		{
			if (!EqualityComparer<List<SheetFilterRule>>.Default.Equals(sheetFilterRules, value))
			{
				List<SheetFilterRule> oldValue = sheetFilterRules;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SheetFilterRules);
				sheetFilterRules = value;
				OnSheetFilterRulesChanged(oldValue, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SheetFilterRules);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ExportTimeSettingsChangedByUser
	{
		get
		{
			return exportTimeSettingsChangedByUser;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(exportTimeSettingsChangedByUser, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportTimeSettingsChangedByUser);
				exportTimeSettingsChangedByUser = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportTimeSettingsChangedByUser);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime NextExportDateTime
	{
		get
		{
			return nextExportDateTime;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(nextExportDateTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NextExportDateTime);
				nextExportDateTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NextExportDateTime);
			}
		}
	}

	[JsonConstructor]
	protected ExportEntity()
	{
		_isDeserializing = true;
	}

	protected ExportEntity(bool constructorForCreatedByUser)
	{
		_isDeserializing = false;
		if (SelectedDaysOfWeek.Count == 0)
		{
			SelectedDaysOfWeek.Add(DayOfWeek.Monday);
		}
		NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		Initialize();
	}

	public void Initialize()
	{
		ExportTimeSettingsChangedByUser = false;
		_isDeserializing = false;
		CreateHandlersForPropertyChanged();
		SelectedDaysOfWeek.CollectionChanged += (object s, NotifyCollectionChangedEventArgs e) =>
		{
			OnPropertyChanged("SelectedDaysShortDescription");
			OnPropertyChanged("SelectedDaysDescription");
			OnPropertyChanged("DaysOfWeekItems");
		};
	}

	private void UpdateSelectedDays(DayOfWeek day, bool isSelected)
	{
		if (SelectedDaysOfWeek.Any())
		{
			_lastSelectedDays = SelectedDaysOfWeek.ToList();
		}
		if (isSelected && !SelectedDaysOfWeek.Contains(day))
		{
			SelectedDaysOfWeek.Add(day);
		}
		else if (!isSelected && SelectedDaysOfWeek.Contains(day))
		{
			SelectedDaysOfWeek.Remove(day);
		}
		OnPropertyChanged("SelectedDaysShortDescription");
		OnPropertyChanged("SelectedDaysDescription");
		OnPropertyChanged("DaysOfWeekItems");
		MarkSettingsAsChanged();
		NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
	}

	public void ValidateAndRestoreSelectedDays()
	{
		if (SelectedDaysOfWeek.Any() || !_lastSelectedDays.Any())
		{
			return;
		}
		foreach (DayOfWeek lastSelectedDay in _lastSelectedDays)
		{
			if (!SelectedDaysOfWeek.Contains(lastSelectedDay))
			{
				SelectedDaysOfWeek.Add(lastSelectedDay);
			}
		}
		OnPropertyChanged("SelectedDaysShortDescription");
		OnPropertyChanged("SelectedDaysDescription");
		OnPropertyChanged("DaysOfWeekItems");
		MarkSettingsAsChanged();
		NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
	}

	private void CreateHandlersForPropertyChanged()
	{
		DaysOfWeekItems.CollectionChanged += (object s, NotifyCollectionChangedEventArgs e) =>
		{
			MarkSettingsAsChanged();
			NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		};
		foreach (DayOfWeekItem daysOfWeekItem in DaysOfWeekItems)
		{
			daysOfWeekItem.PropertyChanged += (object s, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsSelected")
				{
					MarkSettingsAsChanged();
					NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
				}
			};
		}
	}

	private DateTime СalculateNextExportDateTimeAfterModelExport()
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan exportTime = TimeOfSent;
		return Frequency switch
		{
			ExportFrequency.Daily => CalculateNextDailyExportAfterModelExport(exportTime, utcNow), 
			ExportFrequency.Weekly => CalculateNextWeeklyExportAfterExportModel(exportTime, utcNow), 
			ExportFrequency.Monthly => CalculateNextMonthlyExportAfterModelExport(exportTime, utcNow), 
			_ => throw new Exception("Неизвестная частота экспорта"), 
		};
	}

	private DateTime СalculateNextExportDateTimeAfterTimeSettingsChangedByUser()
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime date = utcNow.Date;
		TimeSpan exportTime = TimeOfSent;
		return Frequency switch
		{
			ExportFrequency.Daily => CalculateNextDailyExportAfterUserChangeSettings(date, exportTime, utcNow), 
			ExportFrequency.Weekly => CalculateNextWeeklyExportAfterUserChangeSettings(date, exportTime, utcNow), 
			ExportFrequency.Monthly => CalculateNextMonthlyExportAfterUserChangeSettings(date, exportTime, utcNow), 
			_ => throw new Exception("Неизвестная частота экспорта"), 
		};
	}

	private DateTime CalculateNextMonthlyExportAfterModelExport(TimeSpan exportTime, DateTime now)
	{
		DateTime referenceDate = ExportDateTimes.Last().Date.AddMonths(Interval);
		referenceDate = GetExportDateInMonth(referenceDate, exportTime);
		while (referenceDate <= now)
		{
			referenceDate = referenceDate.AddMonths(Interval);
			referenceDate = GetExportDateInMonth(referenceDate, exportTime);
		}
		return referenceDate;
	}

	private DateTime CalculateNextMonthlyExportAfterUserChangeSettings(DateTime today, TimeSpan exportTime, DateTime now)
	{
		DateTime referenceDate = today;
		for (int i = 0; i < _maxInterval; i++)
		{
			DateTime exportDateInMonth = GetExportDateInMonth(referenceDate, exportTime);
			if (exportDateInMonth > now)
			{
				return exportDateInMonth;
			}
			referenceDate = referenceDate.AddMonths(1);
		}
		return DateTime.MinValue;
	}

	private DateTime GetExportDateInMonth(DateTime referenceDate, TimeSpan exportTime)
	{
		int year = referenceDate.Year;
		int month = referenceDate.Month;
		int day = Math.Min(val2: DateTime.DaysInMonth(year, month), val1: ExportDayForMonthFrequency);
		return new DateTime(year, month, day).Add(exportTime);
	}

	private DateTime CalculateNextWeeklyExportAfterUserChangeSettings(DateTime today, TimeSpan exportTime, DateTime now)
	{
		List<DayOfWeek> source = (from d in DaysOfWeekItems
			where d.IsSelected
			select d.DayOfWeek).ToList();
		if (!source.Any())
		{
			return DateTime.MinValue;
		}
		List<DayOfWeek> list = source.OrderBy((DayOfWeek d) =>
		{
			int num3 = d - today.DayOfWeek;
			return (num3 >= 0) ? num3 : (num3 + 7);
		}).ToList();
		foreach (DayOfWeek item in list)
		{
			int num = (item - today.DayOfWeek + 7) % 7;
			DateTime dateTime = today.AddDays(num).Add(exportTime);
			if (dateTime > now)
			{
				return dateTime;
			}
		}
		int num2 = (list.First() - today.DayOfWeek + 7) % 7 + 7;
		return today.AddDays(num2).Add(exportTime);
	}

	private DateTime CalculateNextWeeklyExportAfterExportModel(TimeSpan exportTime, DateTime now)
	{
		List<DayOfWeek> source = (from d in DaysOfWeekItems
			where d.IsSelected
			select d.DayOfWeek).ToList();
		if (!source.Any())
		{
			return DateTime.MinValue;
		}
		DateTime lastExportDate = ExportDateTimes.Last().Date;
		List<DayOfWeek> source2 = (from day in source.Where((DayOfWeek day) =>
			{
				int num5 = (int)((lastExportDate.DayOfWeek == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (lastExportDate.DayOfWeek - 1));
				return (int)((day == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (day - 1)) > num5;
			})
			orderby (int)((day != DayOfWeek.Sunday) ? day : ((DayOfWeek)7))
			select day).ToList();
		if (source2.Any())
		{
			DayOfWeek dayOfWeek = source2.First();
			int num = ((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek) - ((lastExportDate.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : lastExportDate.DayOfWeek);
			return lastExportDate.AddDays(num).Add(exportTime);
		}
		DateTime dateTime = lastExportDate.AddDays((0 - (lastExportDate.DayOfWeek - 1 + 7)) % 7).AddDays(7 * Interval);
		List<DayOfWeek> source3 = source.OrderBy((DayOfWeek day) => (int)((day != DayOfWeek.Sunday) ? day : ((DayOfWeek)7))).ToList();
		int startDayNum = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (dateTime.DayOfWeek - 1));
		DayOfWeek dayOfWeek2 = source3.FirstOrDefault((DayOfWeek day) => (int)((day == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (day - 1)) >= startDayNum);
		if (dayOfWeek2 != DayOfWeek.Sunday)
		{
			int num2 = (int)(((dayOfWeek2 == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (dayOfWeek2 - 1)) - startDayNum);
			return dateTime.AddDays(num2).Add(exportTime);
		}
		DayOfWeek dayOfWeek3 = source3.First();
		int num3 = (int)((dayOfWeek3 == DayOfWeek.Sunday) ? DayOfWeek.Saturday : (dayOfWeek3 - 1));
		int num4 = 7 - startDayNum + num3;
		return dateTime.AddDays(num4).Add(exportTime);
	}

	private DateTime CalculateNextDailyExportAfterUserChangeSettings(DateTime today, TimeSpan exportTime, DateTime now)
	{
		DateTime dateTime = today.Add(exportTime);
		if (now > dateTime)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		return dateTime;
	}

	private DateTime CalculateNextDailyExportAfterModelExport(TimeSpan exportTime, DateTime now)
	{
		DateTime dateTime = ExportDateTimes.Last().Date.AddDays(Interval).Add(exportTime);
		while (dateTime <= now)
		{
			dateTime = dateTime.AddDays(Interval);
		}
		return dateTime;
	}

	public void MarkModelAsExported()
	{
		_logger.Info("[AUTOEXPORT][SCHEDULE][RECALC][BEFORE] " + $"now_utc={DateTime.UtcNow:O}; " + $"next_export_utc={NextExportDateTime:O}; " + $"frequency={Frequency}; " + $"interval={Interval}; " + $"time_of_sent={TimeOfSent}");
		ExportDateTimes.Add(DateTime.UtcNow);
		NextExportDateTime = СalculateNextExportDateTimeAfterModelExport();
		_logger.Info("[AUTOEXPORT][SCHEDULE][RECALC][AFTER] " + $"next_export_utc={NextExportDateTime:O}; " + $"exports_count={ExportDateTimes.Count}");
	}

	private void MarkSettingsAsChanged()
	{
		LastTimeSettingChangedTime = DateTime.UtcNow;
		ExportTimeSettingsChangedByUser = true;
	}

	private string GetLongName(DayOfWeek day)
	{
		return day switch
		{
			DayOfWeek.Monday => "Понедельник", 
			DayOfWeek.Tuesday => "Вторник", 
			DayOfWeek.Wednesday => "Среда", 
			DayOfWeek.Thursday => "Четверг", 
			DayOfWeek.Friday => "Пятница", 
			DayOfWeek.Saturday => "Суббота", 
			DayOfWeek.Sunday => "Воскресенье", 
			_ => day.ToString(), 
		};
	}

	private string GetShortName(DayOfWeek day)
	{
		return day switch
		{
			DayOfWeek.Monday => "Пн", 
			DayOfWeek.Tuesday => "Вт", 
			DayOfWeek.Wednesday => "Ср", 
			DayOfWeek.Thursday => "Чт", 
			DayOfWeek.Friday => "Пт", 
			DayOfWeek.Saturday => "Сб", 
			DayOfWeek.Sunday => "Вс", 
			_ => day.ToString(), 
		};
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnExportDayForMonthFrequencyChanged(int oldValue, int newValue)
	{
		if (!_isDeserializing)
		{
			MarkSettingsAsChanged();
			NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnFrequencyChanged(ExportFrequency oldValue, ExportFrequency newValue)
	{
		OnPropertyChanged("SelectedDaysShortDescription");
		OnPropertyChanged("SelectedDaysDescription");
		if (!_isDeserializing)
		{
			MarkSettingsAsChanged();
			NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIntervalChanged(int oldValue, int newValue)
	{
		if (!_isDeserializing)
		{
			MarkSettingsAsChanged();
			NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnTimeOfSentChanged(TimeSpan oldValue, TimeSpan newValue)
	{
		if (!_isDeserializing)
		{
			MarkSettingsAsChanged();
			NextExportDateTime = СalculateNextExportDateTimeAfterTimeSettingsChangedByUser();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnPathChanged(string value)
	{
		OnPropertyChanged("IsPathExist");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnValueDestinationChanged(ExportDestinationPath value)
	{
		OnPropertyChanged("ValueDestinationDisplay");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnControlDestinationChanged(ExportDestinationPath value)
	{
		OnPropertyChanged("ControlDestinationDisplay");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnExportSheetsChanged(bool oldValue, bool newValue)
	{
		if (!_isDeserializing && this is ExportFolder exportFolder)
		{
			exportFolder.ApplyExportSheetsToChildModels(newValue);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSheetFilterRulesChanged(List<SheetFilterRule>? oldValue, List<SheetFilterRule> newValue)
	{
		OnPropertyChanged("HasSheetFilterRules");
	}
}
