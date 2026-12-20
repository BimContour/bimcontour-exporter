using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Services.Destinations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace BimContour.Export.Revit.ViewModels.Destinations;

public class DestinationPickerViewModel : ObservableObject
{
	private readonly Guid _companyId;

	private readonly string _modelName;

	private bool _suppressDefaultHandler;

	[ObservableProperty]
	private bool _isPopupOpen;

	[ObservableProperty]
	private bool _useDefaultPath;

	[ObservableProperty]
	private ExportDestinationPath _selectedPath = ExportDestinationPath.Empty;

	public BimContourCoreServiceKind Service { get; }

	public string ServiceTitle { get; }

	public string SettingsLabel { get; }

	public string HeaderText
	{
		get
		{
			if (!UseSettingsLabel)
			{
				return ServiceTitle;
			}
			return SettingsLabel;
		}
	}

	public bool UseSettingsLabel { get; }

	public bool ShowHeader { get; }

	public bool ShowUseDefaultCheckbox { get; }

	public ObservableCollection<DestinationTreeNode> TreeRoots { get; }

	public string DisplayText
	{
		get
		{
			if (SelectedPath != null && !SelectedPath.IsEmpty)
			{
				if (!string.IsNullOrWhiteSpace(SelectedPath.DisplayPath))
				{
					return SelectedPath.DisplayPath;
				}
				return $"{SelectedPath.ProjectId}";
			}
			return (LocalizationManager.Instance.Localize("DestSelectFolder") as string) ?? "Выберите папку";
		}
	}

	public bool IsNoPathSelected
	{
		get
		{
			if (SelectedPath != null)
			{
				return SelectedPath.IsEmpty;
			}
			return true;
		}
		set
		{
			if (value)
			{
				ClearSelection();
			}
			else if (SelectedPath == null || SelectedPath.IsEmpty)
			{
				OnPropertyChanged("IsNoPathSelected");
			}
		}
	}

	public ICommand ClearCommand { get; }

	public ICommand SelectNodeCommand { get; }

	public ICommand TogglePopupCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPopupOpen
	{
		get
		{
			return _isPopupOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPopupOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPopupOpen);
				_isPopupOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPopupOpen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool UseDefaultPath
	{
		get
		{
			return _useDefaultPath;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_useDefaultPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UseDefaultPath);
				_useDefaultPath = value;
				OnUseDefaultPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UseDefaultPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ExportDestinationPath SelectedPath
	{
		get
		{
			return _selectedPath;
		}
		set
		{
			if (!EqualityComparer<ExportDestinationPath>.Default.Equals(_selectedPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPath);
				_selectedPath = value;
				OnSelectedPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPath);
			}
		}
	}

	public DestinationPickerViewModel(BimContourCoreServiceKind service, Guid companyId, string modelName = null, bool showUseDefaultCheckbox = true, bool loadDefaultsForSettings = false, bool showHeader = true, ExportDestinationPath initialPath = null)
	{
		Service = service;
		_companyId = companyId;
		_modelName = modelName;
		ShowUseDefaultCheckbox = showUseDefaultCheckbox;
		UseSettingsLabel = loadDefaultsForSettings;
		ShowHeader = showHeader;
		ServiceTitle = service switch
		{
			BimContourCoreServiceKind.Value => (LocalizationManager.Instance.Localize("DestSendToValue") as string) ?? "Отправить в Value", 
			BimContourCoreServiceKind.Control => (LocalizationManager.Instance.Localize("DestSendToControl") as string) ?? "Отправить в Control", 
			_ => (LocalizationManager.Instance.Localize("DestSendToControl") as string) ?? "Отправить", 
		};
		SettingsLabel = service switch
		{
			BimContourCoreServiceKind.Value => (LocalizationManager.Instance.Localize("DestDefaultPathValue") as string) ?? "Путь по умолчанию для импорта в Value", 
			BimContourCoreServiceKind.Control => (LocalizationManager.Instance.Localize("DestDefaultPathControl") as string) ?? "Путь по умолчанию для импорта в Control", 
			_ => (LocalizationManager.Instance.Localize("DestDefaultPath") as string) ?? "Путь по умолчанию", 
		};
		TreeRoots = ExportDestinationProjectService.LoadTree(service);
		if (loadDefaultsForSettings)
		{
			LoadDefaultOnly();
		}
		else if (initialPath != null)
		{
			SelectedPath = (initialPath.IsEmpty ? ExportDestinationPath.Empty : initialPath.Clone());
			EnrichDisplayNames(SelectedPath);
		}
		else
		{
			ResolveInitialSelection();
		}
		ClearCommand = new RelayCommand(ClearSelection);
		SelectNodeCommand = new RelayCommand<DestinationTreeNode>(SelectNode);
		TogglePopupCommand = new RelayCommand(() =>
		{
			IsPopupOpen = !IsPopupOpen;
		});
	}

	public void ApplyPath(ExportDestinationPath path)
	{
		_suppressDefaultHandler = true;
		UseDefaultPath = false;
		_suppressDefaultHandler = false;
		SelectedPath = ((path == null || path.IsEmpty) ? ExportDestinationPath.Empty : path.Clone());
		EnrichDisplayNames(SelectedPath);
	}

	public void ApplyAsDefaultToStore()
	{
		ExportDestinationPreferencesStore.SetDefault(_companyId, Service, SelectedPath);
	}

	public void RememberSelection()
	{
		ExportDestinationPreferencesStore.RememberLast(_companyId, Service, SelectedPath);
	}

	private void LoadDefaultOnly()
	{
		ExportDestinationPath exportDestinationPath = ExportDestinationPreferencesStore.GetDefault(_companyId, Service);
		if (exportDestinationPath != null && !exportDestinationPath.IsEmpty)
		{
			SelectedPath = exportDestinationPath.Clone();
			EnrichDisplayNames(SelectedPath);
		}
	}

	private void ResolveInitialSelection()
	{
		ExportDestinationPath exportDestinationPath = ExportDestinationProjectService.FindExistingPathByModelName(Service, _modelName);
		if (exportDestinationPath != null && !exportDestinationPath.IsEmpty)
		{
			SelectedPath = exportDestinationPath;
			EnrichDisplayNames(SelectedPath);
			return;
		}
		ExportDestinationPath last = ExportDestinationPreferencesStore.GetLast(_companyId, Service);
		if (last != null && !last.IsEmpty)
		{
			SelectedPath = last.Clone();
			EnrichDisplayNames(SelectedPath);
			return;
		}
		ExportDestinationPath exportDestinationPath2 = ExportDestinationPreferencesStore.GetDefault(_companyId, Service);
		if (exportDestinationPath2 != null && !exportDestinationPath2.IsEmpty)
		{
			_suppressDefaultHandler = true;
			UseDefaultPath = true;
			_suppressDefaultHandler = false;
			SelectedPath = exportDestinationPath2.Clone();
			EnrichDisplayNames(SelectedPath);
		}
	}

	private void EnrichDisplayNames(ExportDestinationPath path)
	{
		if (path == null || path.IsEmpty || (!string.IsNullOrWhiteSpace(path.ProjectName) && (path.FolderId == Guid.Empty || !string.IsNullOrWhiteSpace(path.FolderName))))
		{
			return;
		}
		DestinationTreeNode destinationTreeNode = TreeRoots.FirstOrDefault((DestinationTreeNode x) => x.ProjectId == path.ProjectId);
		if (destinationTreeNode == null)
		{
			return;
		}
		path.ProjectName = destinationTreeNode.Name;
		if (!(path.FolderId == Guid.Empty))
		{
			DestinationTreeNode destinationTreeNode2 = FindFolder(destinationTreeNode, path.FolderId);
			if (destinationTreeNode2 != null)
			{
				path.FolderName = destinationTreeNode2.Name;
			}
		}
	}

	private static DestinationTreeNode FindFolder(DestinationTreeNode node, Guid folderId)
	{
		if (node.FolderId == folderId && node.IsFolder)
		{
			return node;
		}
		foreach (DestinationTreeNode child in node.Children)
		{
			DestinationTreeNode destinationTreeNode = FindFolder(child, folderId);
			if (destinationTreeNode != null)
			{
				return destinationTreeNode;
			}
		}
		return null;
	}

	private void ClearSelection()
	{
		SelectedPath = ExportDestinationPath.Empty;
		_suppressDefaultHandler = true;
		UseDefaultPath = false;
		_suppressDefaultHandler = false;
		ClosePopupAfterInput();
		OnPropertyChanged("DisplayText");
	}

	private void SelectNode(DestinationTreeNode node)
	{
		if (node != null && !node.IsProject && node.CanSelect)
		{
			DestinationTreeNode destinationTreeNode = TreeRoots.FirstOrDefault((DestinationTreeNode x) => x.ProjectId == node.ProjectId);
			SelectedPath = new ExportDestinationPath
			{
				ProjectId = node.ProjectId,
				FolderId = node.FolderId,
				ProjectName = (destinationTreeNode?.Name ?? string.Empty),
				FolderName = (node.IsProject ? string.Empty : node.Name)
			};
			_suppressDefaultHandler = true;
			UseDefaultPath = false;
			_suppressDefaultHandler = false;
			ClosePopupAfterInput();
			OnPropertyChanged("DisplayText");
		}
	}

	private void ClosePopupAfterInput()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			IsPopupOpen = false;
			return;
		}
		dispatcher.BeginInvoke((Action)(() =>
		{
			IsPopupOpen = false;
		}), DispatcherPriority.Input);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUseDefaultPathChanged(bool value)
	{
		if (!_suppressDefaultHandler && value)
		{
			ExportDestinationPath exportDestinationPath = ExportDestinationPreferencesStore.GetDefault(_companyId, Service);
			if (exportDestinationPath != null && !exportDestinationPath.IsEmpty)
			{
				SelectedPath = exportDestinationPath.Clone();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedPathChanged(ExportDestinationPath value)
	{
		OnPropertyChanged("DisplayText");
		OnPropertyChanged("IsNoPathSelected");
	}
}
