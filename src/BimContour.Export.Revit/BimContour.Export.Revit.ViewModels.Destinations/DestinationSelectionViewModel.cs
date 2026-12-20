using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Services.Destinations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace BimContour.Export.Revit.ViewModels.Destinations;

public class DestinationSelectionViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _isVisible;

	public Guid CompanyId { get; }

	public string ModelName { get; }

	public AvailableExportServices Available { get; }

	public ObservableCollection<DestinationPickerViewModel> Pickers { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsVisible);
				_isVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsVisible);
			}
		}
	}

	public DestinationSelectionViewModel(string modelName = null, bool showUseDefaultCheckbox = true, bool loadDefaultsForSettings = false)
	{
		CompanyId = (AuthManager.Instance?.SelectedCompany)?.Id ?? Guid.Empty;
		Available = ExportDestinationLicenseService.Resolve();
		ModelName = modelName;
		Pickers = new ObservableCollection<DestinationPickerViewModel>();
		if (Available.Control)
		{
			Pickers.Add(new DestinationPickerViewModel(BimContourCoreServiceKind.Control, CompanyId, modelName, showUseDefaultCheckbox, loadDefaultsForSettings));
		}
		if (Available.Value)
		{
			Pickers.Add(new DestinationPickerViewModel(BimContourCoreServiceKind.Value, CompanyId, modelName, showUseDefaultCheckbox, loadDefaultsForSettings));
		}
		IsVisible = Pickers.Count > 0;
	}

	public void ApplyPaths(ExportDestinationPath control, ExportDestinationPath value)
	{
		foreach (DestinationPickerViewModel picker in Pickers)
		{
			picker.ApplyPath(picker.Service switch
			{
				BimContourCoreServiceKind.Control => control, 
				BimContourCoreServiceKind.Value => value, 
				_ => ExportDestinationPath.Empty, 
			});
		}
	}

	public ExportDestinationsSelection BuildSelection()
	{
		ExportDestinationsSelection exportDestinationsSelection = new ExportDestinationsSelection();
		foreach (DestinationPickerViewModel picker in Pickers)
		{
			picker.RememberSelection();
			switch (picker.Service)
			{
			case BimContourCoreServiceKind.Value:
				exportDestinationsSelection.Value = picker.SelectedPath?.Clone() ?? ExportDestinationPath.Empty;
				break;
			case BimContourCoreServiceKind.Control:
				exportDestinationsSelection.Control = picker.SelectedPath?.Clone() ?? ExportDestinationPath.Empty;
				break;
			}
		}
		return exportDestinationsSelection;
	}

	public void SaveDefaultsFromPickers()
	{
		foreach (DestinationPickerViewModel picker in Pickers)
		{
			picker.ApplyAsDefaultToStore();
		}
	}

	public static string ResolveModelName(Document doc)
	{
		if (doc == null)
		{
			return null;
		}
		try
		{
			return Path.GetFileNameWithoutExtension(doc.Title);
		}
		catch
		{
			return doc.Title;
		}
	}
}
