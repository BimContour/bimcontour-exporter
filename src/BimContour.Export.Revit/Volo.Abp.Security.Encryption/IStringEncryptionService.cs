namespace Volo.Abp.Security.Encryption;

internal interface IStringEncryptionService
{
	string? Encrypt(string? plainText, string? passPhrase = null, byte[]? salt = null);

	string? Decrypt(string? cipherText, string? passPhrase = null, byte[]? salt = null);
}
