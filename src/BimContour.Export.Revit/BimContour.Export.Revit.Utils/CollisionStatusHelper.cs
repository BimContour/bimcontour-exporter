using BimContour.Export.Revit.Localization;

namespace BimContour.Export.Revit.Utils;

public static class CollisionStatusHelper
{
	public static string Localize(string status)
	{
		if (string.IsNullOrWhiteSpace(status))
		{
			return (LocalizationManager.Instance.Localize("NoStatus") as string) ?? "Без статуса";
		}
		switch (status.Trim().ToLowerInvariant())
		{
		case "new":
			return (LocalizationManager.Instance.Localize("New") as string) ?? "Новый";
		case "active":
			return (LocalizationManager.Instance.Localize("Active") as string) ?? "Активный";
		case "critical":
			return (LocalizationManager.Instance.Localize("Critical") as string) ?? "Критичный";
		case "medium":
		case "intermediate":
			return (LocalizationManager.Instance.Localize("Medium") as string) ?? "Средний";
		case "low":
			return (LocalizationManager.Instance.Localize("Low") as string) ?? "Низкий";
		case "fictitious":
		case "fictive":
			return (LocalizationManager.Instance.Localize("Fictitious") as string) ?? "Фиктивный";
		case "nostatus":
			return (LocalizationManager.Instance.Localize("NoStatus") as string) ?? "Без статуса";
		default:
			return status;
		}
	}
}
