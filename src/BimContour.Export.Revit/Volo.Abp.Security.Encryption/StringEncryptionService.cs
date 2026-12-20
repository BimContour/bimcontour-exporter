using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Security.Encryption;

internal class StringEncryptionService : IStringEncryptionService, ITransientDependency
{
	protected AbpStringEncryptionOptions Options { get; }

	public StringEncryptionService(IOptions<AbpStringEncryptionOptions> options)
	{
		Options = options.Value;
	}

	public virtual string? Encrypt(string? plainText, string? passPhrase = null, byte[]? salt = null)
	{
		if (plainText == null)
		{
			return null;
		}
		if (passPhrase == null)
		{
			passPhrase = Options.DefaultPassPhrase;
		}
		if (salt == null)
		{
			salt = Options.DefaultSalt;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		using Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, salt);
		byte[] bytes2 = rfc2898DeriveBytes.GetBytes(Options.Keysize / 8);
		using Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		using ICryptoTransform transform = aes.CreateEncryptor(bytes2, Options.InitVectorBytes);
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public virtual string? Decrypt(string? cipherText, string? passPhrase = null, byte[]? salt = null)
	{
		if (string.IsNullOrEmpty(cipherText))
		{
			return null;
		}
		if (passPhrase == null)
		{
			passPhrase = Options.DefaultPassPhrase;
		}
		if (salt == null)
		{
			salt = Options.DefaultSalt;
		}
		byte[] array = Convert.FromBase64String(cipherText);
		using Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, salt);
		byte[] bytes = rfc2898DeriveBytes.GetBytes(Options.Keysize / 8);
		using Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		using ICryptoTransform transform = aes.CreateDecryptor(bytes, Options.InitVectorBytes);
		using MemoryStream stream = new MemoryStream(array);
		using CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
		byte[] array2 = new byte[array.Length];
		int i;
		int num;
		for (i = 0; i < array.Length; i += num)
		{
			byte[] array3 = new byte[array.Length];
			num = cryptoStream.Read(array3, 0, array3.Length);
			if (num == 0)
			{
				break;
			}
			for (int j = 0; j < num; j++)
			{
				array2[j + i] = array3[j];
			}
		}
		return Encoding.UTF8.GetString(array2, 0, i);
	}
}
