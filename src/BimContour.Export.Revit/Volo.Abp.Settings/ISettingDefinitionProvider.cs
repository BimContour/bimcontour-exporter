namespace Volo.Abp.Settings;

internal interface ISettingDefinitionProvider
{
	void Define(ISettingDefinitionContext context);
}
