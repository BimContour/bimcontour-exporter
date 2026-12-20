namespace Volo.Abp.Localization;

internal interface ILocalizableStringSerializer
{
	string? Serialize(ILocalizableString localizableString);

	ILocalizableString Deserialize(string value);
}
