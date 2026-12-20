using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Models.ExportPdf;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace BimContour.Export.Revit.ViewModels;

public class SheetFilterSettingsWindowViewModel : ObservableObject
{
	[ObservableProperty]
	[NotifyPropertyChangedFor("RulesOpacity")]
	private bool _exportSheets;

	public string ExportSheetsCheckboxLabel { get; }

	public double RulesOpacity
	{
		get
		{
			if (!ExportSheets)
			{
				return 0.6;
			}
			return 1.0;
		}
	}

	public SheetFilterRulesEditorViewModel RulesEditor { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ExportSheets
	{
		get
		{
			return _exportSheets;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_exportSheets, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExportSheets);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RulesOpacity);
				_exportSheets = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExportSheets);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RulesOpacity);
			}
		}
	}

	public SheetFilterSettingsWindowViewModel(IEnumerable<SheetFilterRule> rules, IEnumerable<string> parameterNames, bool exportSheets = false, SheetFilterSettingsContext context = SheetFilterSettingsContext.BatchExport)
	{
		ExportSheets = exportSheets;
		ExportSheetsCheckboxLabel = ResolveExportSheetsLabel(context);
		RulesEditor = new SheetFilterRulesEditorViewModel(rules, parameterNames, ResolveRulesTitle(context));
	}

	public void ApplyTo(ExportEntity entity)
	{
		if (entity != null)
		{
			entity.ExportSheets = ExportSheets;
			entity.SheetFilterRules = RulesEditor.GetRulesForPersist();
			if (entity is ExportFolder exportFolder)
			{
				exportFolder.ApplyExportSheetsToChildModels(entity.ExportSheets);
				exportFolder.ApplySheetFilterRulesToChildModels(entity.SheetFilterRules);
			}
		}
	}

	private static string ResolveRulesTitle(SheetFilterSettingsContext context)
	{
		if (context != SheetFilterSettingsContext.ScheduleExport)
		{
			return Localize("SettingsSheetFilterRulesTitle", "Sheet filtering during batch export");
		}
		return Localize("SettingsSheetFilterRulesTitleSchedule", "Sheet filtering during auto-export");
	}

	private static string ResolveExportSheetsLabel(SheetFilterSettingsContext context)
	{
		if (context != SheetFilterSettingsContext.ScheduleExport)
		{
			return Localize("SettingsExportAllSheetsOnBatchExport", "Export sheets during batch export");
		}
		return Localize("SettingsExportSheetsOnSchedule", "Export sheets during auto-export");
	}

	private static string Localize(string key, string fallback)
	{
		return (LocalizationManager.Instance.Localize(key) as string) ?? fallback;
	}
}
