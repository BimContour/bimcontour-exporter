using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace BimContour.Export.Revit.ViewModels.ExportBySchedule;

public class AutoExportHistoryViewModel : ObservableObject
{
	[ObservableProperty]
	private bool hasLoadedEntries;

	[ObservableProperty]
	private bool hasVisibleItems;

	[ObservableProperty]
	private bool showFilterMismatch;

	[ObservableProperty]
	private string emptyMessage = "";

	[ObservableProperty]
	private string pathFilterText = "";

	[ObservableProperty]
	private string openedAtUtcText = "";

	public ObservableCollection<AutoExportHistoryEntry> Items { get; }

	public ICollectionView ItemsView { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasLoadedEntries
	{
		get
		{
			return hasLoadedEntries;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(hasLoadedEntries, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasLoadedEntries);
				hasLoadedEntries = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasLoadedEntries);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasVisibleItems
	{
		get
		{
			return hasVisibleItems;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(hasVisibleItems, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasVisibleItems);
				hasVisibleItems = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasVisibleItems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowFilterMismatch
	{
		get
		{
			return showFilterMismatch;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(showFilterMismatch, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowFilterMismatch);
				showFilterMismatch = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowFilterMismatch);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EmptyMessage
	{
		get
		{
			return emptyMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(emptyMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EmptyMessage);
				emptyMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EmptyMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PathFilterText
	{
		get
		{
			return pathFilterText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(pathFilterText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PathFilterText);
				pathFilterText = value;
				OnPathFilterTextChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PathFilterText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OpenedAtUtcText
	{
		get
		{
			return openedAtUtcText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(openedAtUtcText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OpenedAtUtcText);
				openedAtUtcText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OpenedAtUtcText);
			}
		}
	}

	public AutoExportHistoryViewModel(int revitVersion, Guid companyGuid)
	{
		OpenedAtUtcText = string.Format(CultureInfo.InvariantCulture, "Время открытия окна (UTC): {0:dd.MM.yyyy HH:mm:ss}", DateTime.UtcNow);
		List<AutoExportHistoryEntry> list = (from e in AutoExportHistoryStore.Load(revitVersion, companyGuid)
			orderby e.ProcessedAtUtc descending
			select e).ToList();
		Items = new ObservableCollection<AutoExportHistoryEntry>(list);
		ItemsView = CollectionViewSource.GetDefaultView(Items);
		if (ItemsView != null)
		{
			ItemsView.SortDescriptions.Clear();
			ItemsView.SortDescriptions.Add(new SortDescription("ProcessedAtUtc", ListSortDirection.Descending));
		}
		HasLoadedEntries = Items.Count > 0;
		EmptyMessage = (HasLoadedEntries ? "" : "Нет записей журнала автоэкспорта для этой версии Revit и компании. Записи появятся после работы автоэкспорта.");
		ApplyPathFilter();
	}

	private void ApplyPathFilter()
	{
		if (ItemsView == null)
		{
			return;
		}
		string needle = PathFilterText?.Trim() ?? "";
		if (needle.Length == 0)
		{
			ItemsView.Filter = null;
		}
		else
		{
			ItemsView.Filter = (object o) =>
			{
				if (!(o is AutoExportHistoryEntry autoExportHistoryEntry))
				{
					return false;
				}
				return PathContains(autoExportHistoryEntry.ExportedEntityPath, needle) || PathContains(autoExportHistoryEntry.InitiatorSettingsPath, needle);
			};
		}
		ItemsView.Refresh();
		HasVisibleItems = ItemsView.Cast<object>().Any();
		ShowFilterMismatch = HasLoadedEntries && !HasVisibleItems && !string.IsNullOrWhiteSpace(PathFilterText);
	}

	private static bool PathContains(string path, string needle)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		return path.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnPathFilterTextChanged(string value)
	{
		ApplyPathFilter();
	}
}
