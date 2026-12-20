namespace Volo.Abp.Localization;

internal class NonTypedLocalizationResource : LocalizationResourceBase
{
	public NonTypedLocalizationResource(string resourceName, string? defaultCultureName = null, ILocalizationResourceContributor? initialContributor = null)
		: base(resourceName, defaultCultureName, initialContributor)
	{
	}
}
