namespace Volo.Abp.Localization;

internal static class LocalizationSettingHelper
{
	public static (string cultureName, string uiCultureName) ParseLanguageSetting(string settingValue, string defaultCultureName = "en")
	{
		Check.NotNull<string>(settingValue, "settingValue");
		if (!settingValue.Contains(";"))
		{
			if (!CultureHelper.IsValidCultureCode(settingValue))
			{
				return (cultureName: defaultCultureName, uiCultureName: defaultCultureName);
			}
			return (cultureName: settingValue, uiCultureName: settingValue);
		}
		string[] array = settingValue.Split(';');
		if (array.Length == 2 && CultureHelper.IsValidCultureCode(array[0]) && CultureHelper.IsValidCultureCode(array[1]))
		{
			return (cultureName: array[0], uiCultureName: array[1]);
		}
		return (cultureName: defaultCultureName, uiCultureName: defaultCultureName);
	}
}
