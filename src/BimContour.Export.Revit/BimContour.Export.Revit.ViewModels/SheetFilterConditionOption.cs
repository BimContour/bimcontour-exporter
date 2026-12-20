using System.Collections.Generic;
using BimContour.Export.Domain.Enums;
using BimContour.Export.Revit.Localization;

namespace BimContour.Export.Revit.ViewModels;

public sealed class SheetFilterConditionOption
{
	public SheetFilterCondition Value { get; }

	public string DisplayName { get; }

	public SheetFilterConditionOption(SheetFilterCondition value, string displayName)
	{
		Value = value;
		DisplayName = displayName;
	}

	public static IReadOnlyList<SheetFilterConditionOption> CreateLocalized()
	{
		return new SheetFilterConditionOption[12]
		{
			new SheetFilterConditionOption(SheetFilterCondition.Equals, L("SheetFilterConditionEquals", "Equals")),
			new SheetFilterConditionOption(SheetFilterCondition.NotEquals, L("SheetFilterConditionNotEquals", "Not equals")),
			new SheetFilterConditionOption(SheetFilterCondition.Contains, L("SheetFilterConditionContains", "Contains")),
			new SheetFilterConditionOption(SheetFilterCondition.NotContains, L("SheetFilterConditionNotContains", "Does not contain")),
			new SheetFilterConditionOption(SheetFilterCondition.Greater, L("SheetFilterConditionGreater", "Greater than")),
			new SheetFilterConditionOption(SheetFilterCondition.NotGreater, L("SheetFilterConditionNotGreater", "Not greater than")),
			new SheetFilterConditionOption(SheetFilterCondition.Less, L("SheetFilterConditionLess", "Less than")),
			new SheetFilterConditionOption(SheetFilterCondition.NotLess, L("SheetFilterConditionNotLess", "Not less than")),
			new SheetFilterConditionOption(SheetFilterCondition.StartsWith, L("SheetFilterConditionStartsWith", "Starts with")),
			new SheetFilterConditionOption(SheetFilterCondition.NotStartsWith, L("SheetFilterConditionNotStartsWith", "Does not start with")),
			new SheetFilterConditionOption(SheetFilterCondition.EndsWith, L("SheetFilterConditionEndsWith", "Ends with")),
			new SheetFilterConditionOption(SheetFilterCondition.NotEndsWith, L("SheetFilterConditionNotEndsWith", "Does not end with"))
		};
		static string L(string key, string fallback)
		{
			return (LocalizationManager.Instance.Localize(key) as string) ?? fallback;
		}
	}
}
