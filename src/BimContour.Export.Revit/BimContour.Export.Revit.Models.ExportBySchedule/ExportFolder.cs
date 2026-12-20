using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using BimContour.Export.Revit.Models.ExportPdf;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class ExportFolder : ExportEntity
{
	[ObservableProperty]
	private bool includeSubfolders = true;

	[ObservableProperty]
	private ObservableCollection<ExportModel> models = new ObservableCollection<ExportModel>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IncludeSubfolders
	{
		get
		{
			return includeSubfolders;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(includeSubfolders, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IncludeSubfolders);
				includeSubfolders = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IncludeSubfolders);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<ExportModel> Models
	{
		get
		{
			return models;
		}
		set
		{
			if (!EqualityComparer<ObservableCollection<ExportModel>>.Default.Equals(models, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Models);
				models = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Models);
			}
		}
	}

	[JsonConstructor]
	public ExportFolder()
	{
	}

	public ExportFolder(string path)
		: base(constructorForCreatedByUser: false)
	{
		Path = path;
	}

	internal void ApplyExportSheetsToChildModels(bool exportSheets)
	{
		foreach (ExportModel model in Models)
		{
			model.ExportSheets = exportSheets;
		}
	}

	internal void ApplySheetFilterRulesToChildModels(List<SheetFilterRule> rules)
	{
		List<SheetFilterRule> source = rules?.Where((SheetFilterRule r) => r != null).Select((SheetFilterRule r) => r.Clone()).ToList() ?? new List<SheetFilterRule>();
		foreach (ExportModel model in Models)
		{
			model.SheetFilterRules = source.Select((SheetFilterRule r) => r.Clone()).ToList();
		}
	}
}
