using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.ExportPdf;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BimContour.Export.Revit.ViewModels;

public class SheetFilterRulesEditorViewModel : ObservableObject
{
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? addRuleCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<SheetFilterRule>? removeRuleCommand;

	public ObservableCollection<SheetFilterRule> Rules { get; } = new ObservableCollection<SheetFilterRule>();

	public ObservableCollection<string> ParameterNames { get; } = new ObservableCollection<string>();

	public string RulesTitle { get; }

	public IReadOnlyList<SheetFilterConditionOption> ConditionOptions { get; } = SheetFilterConditionOption.CreateLocalized();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AddRuleCommand => addRuleCommand ?? (addRuleCommand = new RelayCommand(AddRule));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<SheetFilterRule> RemoveRuleCommand => removeRuleCommand ?? (removeRuleCommand = new RelayCommand<SheetFilterRule>(RemoveRule));

	public SheetFilterRulesEditorViewModel(IEnumerable<SheetFilterRule> existingRules = null, IEnumerable<string> parameterNames = null, string rulesTitle = null)
	{
		RulesTitle = (string.IsNullOrWhiteSpace(rulesTitle) ? ((LocalizationManager.Instance.Localize("SettingsSheetFilterRulesTitle") as string) ?? "Sheet filtering during batch export") : rulesTitle);
		Load(existingRules, parameterNames);
	}

	public void Load(IEnumerable<SheetFilterRule> existingRules, IEnumerable<string> parameterNames = null)
	{
		Rules.Clear();
		ParameterNames.Clear();
		if (parameterNames != null)
		{
			foreach (string item in parameterNames.Where((string n) => !string.IsNullOrWhiteSpace(n)))
			{
				ParameterNames.Add(item);
			}
		}
		List<SheetFilterRule> list = existingRules?.Where((SheetFilterRule r) => r != null).Select((SheetFilterRule r) => r.Clone()).ToList() ?? new List<SheetFilterRule>();
		if (list.Count == 0)
		{
			list.Add(SheetFilterRule.CreateEmpty());
		}
		foreach (SheetFilterRule item2 in list)
		{
			Rules.Add(item2);
		}
	}

	public List<SheetFilterRule> GetRulesForPersist()
	{
		return (from r in Rules
			where r?.IsComplete ?? false
			select r.Clone()).ToList();
	}

	[RelayCommand]
	private void AddRule()
	{
		Rules.Add(SheetFilterRule.CreateEmpty());
	}

	[RelayCommand]
	private void RemoveRule(SheetFilterRule rule)
	{
		if (rule != null)
		{
			Rules.Remove(rule);
			if (Rules.Count == 0)
			{
				Rules.Add(SheetFilterRule.CreateEmpty());
			}
		}
	}
}
