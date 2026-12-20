namespace Volo.Abp.Localization;

internal interface ILanguageInfo
{
	string CultureName { get; }

	string UiCultureName { get; }

	string DisplayName { get; }
}
