namespace Volo.Abp.Settings;

internal interface ISettingEncryptionService
{
	string? Encrypt(SettingDefinition settingDefinition, string? plainValue);

	string? Decrypt(SettingDefinition settingDefinition, string? encryptedValue);
}
