using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Utils;
using BimContour.Export.Revit.Models.ExportPdf;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class SheetFilterMatcher
{
	public static IEnumerable<ViewSheet> Filter(IEnumerable<ViewSheet> sheets, IReadOnlyList<SheetFilterRule> rules)
	{
		List<SheetFilterRule> activeRules = GetActiveRules(rules);
		if (activeRules.Count == 0)
		{
			return sheets;
		}
		return sheets.Where((ViewSheet sheet) => MatchesAll(sheet, activeRules));
	}

	private static bool MatchesAll(ViewSheet sheet, IReadOnlyList<SheetFilterRule> rules)
	{
		List<SheetFilterRule> activeRules = GetActiveRules(rules);
		if (activeRules.Count == 0)
		{
			return true;
		}
		return activeRules.All((SheetFilterRule rule) => MatchesRule(sheet, rule));
	}

	private static List<SheetFilterRule> GetActiveRules(IEnumerable<SheetFilterRule> rules)
	{
		return rules?.Where((SheetFilterRule r) => r?.IsComplete ?? false).ToList() ?? new List<SheetFilterRule>();
	}

	private static bool MatchesRule(ViewSheet sheet, SheetFilterRule rule)
	{
		string parameterValue = GetParameterValue(sheet, rule.Parameter);
		return SplitOrVariants(rule.Value).Any((string expected) => SheetFilterConditionEvaluator.Matches(parameterValue, rule.Condition.Value, expected));
	}

	private static string GetParameterValue(ViewSheet sheet, string parameterName)
	{
		if (sheet == null || string.IsNullOrEmpty(parameterName))
		{
			return string.Empty;
		}
		Parameter parameter = sheet.LookupParameter(parameterName);
		if (parameter == null || !parameter.HasValue)
		{
			return string.Empty;
		}
		switch (parameter.StorageType)
		{
		case StorageType.String:
			return parameter.AsString() ?? string.Empty;
		case StorageType.Integer:
			return parameter.AsInteger().ToString(CultureInfo.InvariantCulture);
		case StorageType.Double:
			return SheetFilterConditionEvaluator.StripUnits(parameter.AsValueString());
		case StorageType.ElementId:
		{
			string text = parameter.AsValueString();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return GetElementName(sheet.Document, parameter.AsElementId());
		}
		default:
			return string.Empty;
		}
	}

	private static string GetElementName(Document document, ElementId elementId)
	{
		if (document == null || elementId == null || elementId == ElementId.InvalidElementId)
		{
			return string.Empty;
		}
		return document.GetElement(elementId)?.Name ?? string.Empty;
	}

	private static IEnumerable<string> SplitOrVariants(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new string[1] { string.Empty };
		}
		return value.Split(new char[1] { '|' }, StringSplitOptions.None);
	}
}
