using Volo.Abp.Localization.Resources.AbpLocalization;
using Volo.Abp.Settings;

namespace Volo.Abp.Localization;

internal class LocalizationSettingProvider : SettingDefinitionProvider
{
	public override void Define(ISettingDefinitionContext context)
	{
		context.Add(new SettingDefinition("Abp.Localization.DefaultLanguage", "en", L("DisplayName:Abp.Localization.DefaultLanguage"), L("Description:Abp.Localization.DefaultLanguage"), isVisibleToClients: true));
	}

	private static LocalizableString L(string name)
	{
		return LocalizableString.Create<AbpLocalizationResource>(name);
	}
}
