namespace Volo.Abp.Localization;

internal interface IHasNameWithLocalizableDisplayName
{
	string Name { get; }

	ILocalizableString? DisplayName { get; }
}
