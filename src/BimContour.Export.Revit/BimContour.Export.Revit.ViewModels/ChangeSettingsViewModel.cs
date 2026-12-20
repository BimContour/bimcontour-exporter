using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using BimContour.Export.Domain.Companies;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Utils.Mvvm;
using BimContour.Export.Revit.ViewModels.Destinations;

namespace BimContour.Export.Revit.ViewModels;

public class ChangeSettingsViewModel : ViewModelBase
{
	public SettingsStorage SettingsStorage { get; set; }

	public bool IsAdmin { get; set; }

	public CompanyDto Company { get; set; }

	public ICommand ResetMinSolidVolumeCommand { get; }

	public string PluginVersionText { get; }

	public IReadOnlyList<string> SheetParameterNames { get; }

	public List<SheetFilterRule> SheetFilterRules { get; set; }

	public bool ExportAllSheetsOnBatchExport { get; set; }

	public DestinationSelectionViewModel DestinationDefaults { get; }

	public ProxyAuthProvider[] AuthProviders => Enum.GetValues(typeof(ProxyAuthProvider)).Cast<ProxyAuthProvider>().ToArray();

	public ChangeSettingsViewModel(SettingsStorage settingsStorage, CompanyDto companyDto, bool isAdmin, IEnumerable<string> sheetParameterNames = null)
	{
		IsAdmin = isAdmin;
		SettingsStorage = settingsStorage;
		Company = companyDto;
		ResetMinSolidVolumeCommand = new RelayCommand((object _) =>
		{
			SettingsStorage.Export.MinSolidVolumeToExport = 2.83168466E-06;
		});
		SheetParameterNames = (sheetParameterNames ?? Enumerable.Empty<string>()).Where((string n) => !string.IsNullOrWhiteSpace(n)).ToList();
		IEnumerable<SheetFilterRule> sheetFilterRules = settingsStorage.Export.SheetFilterRules;
		SheetFilterRules = (from r in sheetFilterRules ?? Enumerable.Empty<SheetFilterRule>()
			where r?.IsComplete ?? false
			select r.Clone()).ToList();
		ExportAllSheetsOnBatchExport = settingsStorage.Export.ExportAllSheetsOnBatchExport;
		DestinationDefaults = new DestinationSelectionViewModel(null, showUseDefaultCheckbox: false, loadDefaultsForSettings: true);
		string arg = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "?";
		string format = (LocalizationManager.Instance.Localize("PluginVersionFormat") as string) ?? "Версия плагина {0}";
		PluginVersionText = string.Format(format, arg);
	}

	public void ApplySheetFilterRulesToStorage()
	{
		SettingsStorage.Export.SheetFilterRules = (from r in SheetFilterRules ?? new List<SheetFilterRule>()
			where r?.IsComplete ?? false
			select r.Clone()).ToList();
		SettingsStorage.Export.ExportAllSheetsOnBatchExport = ExportAllSheetsOnBatchExport;
	}

	public void PersistDestinationDefaults()
	{
		DestinationDefaults?.SaveDefaultsFromPickers();
	}
}
