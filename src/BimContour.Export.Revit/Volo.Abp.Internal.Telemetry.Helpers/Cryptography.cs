using System;
using System.Security.Cryptography;
using System.Text;

namespace Volo.Abp.Internal.Telemetry.Helpers;

internal static class Cryptography
{
	private const string EncryptionKey = "AbpTelemetryStorageKey";

	public static string Encrypt(string plainText)
	{
		Check.NotNullOrEmpty(plainText, "plainText");
		using Aes aes = Aes.Create();
		using SHA256 sHA = SHA256.Create();
		aes.Key = sHA.ComputeHash(Encoding.UTF8.GetBytes("AbpTelemetryStorageKey"));
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.PKCS7;
		ICryptoTransform cryptoTransform = aes.CreateEncryptor();
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		return Convert.ToBase64String(cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length));
	}

	public static string Decrypt(string cipherText)
	{
		Check.NotNullOrEmpty(cipherText, "cipherText");
		using Aes aes = Aes.Create();
		using SHA256 sHA = SHA256.Create();
		aes.Key = sHA.ComputeHash(Encoding.UTF8.GetBytes("AbpTelemetryStorageKey"));
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.PKCS7;
		ICryptoTransform cryptoTransform = aes.CreateDecryptor();
		byte[] array = Convert.FromBase64String(cipherText);
		byte[] bytes = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		return Encoding.UTF8.GetString(bytes);
	}
}
