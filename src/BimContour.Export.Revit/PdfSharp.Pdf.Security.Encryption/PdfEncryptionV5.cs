using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PdfSharp.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.Security.Encryption;

internal class PdfEncryptionV5 : PdfEncryptionBase
{
	private byte[] _encryptionKey;

	public PdfEncryptionV5(PdfStandardSecurityHandler securityHandler)
		: base(securityHandler)
	{
		SecurityHandler._document.SetRequiredVersion(20);
	}

	public void Initialize(bool encryptMetadata = true)
	{
		VersionValue = 5;
		RevisionValue = 6;
		LengthValue = null;
		ActualLength = 256;
		EncryptMetadata = encryptMetadata;
		SecurityHandler.GetOrAddStandardCryptFilter().SetEncryptionToAESForV5();
	}

	public override void InitializeFromLoadedSecurityHandler()
	{
		bool encryptMetadata = (SecurityHandler.Elements["/EncryptMetadata"] as PdfBoolean)?.Value ?? true;
		Initialize(encryptMetadata);
	}

	private static void CheckValues(int? versionValue, int? revisionValue, int? lengthValue)
	{
		if (!versionValue.HasValue || versionValue != 5)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidVersionValueForEncryptionVersion5();
		}
		if (!revisionValue.HasValue || revisionValue != 6)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidRevisionValueForEncryptionVersion5();
		}
		if ((lengthValue.HasValue && lengthValue != 256) || 1 == 0)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidLengthValueForEncryptionVersion5();
		}
	}

	public static bool IsVersionSupported(int? versionValue)
	{
		if (versionValue.HasValue)
		{
			return versionValue == 5;
		}
		return false;
	}

	public override void EnterObject(PdfObjectID id)
	{
	}

	public override void LeaveObject()
	{
	}

	public override void EncryptForEnteredObject(ref byte[] bytes)
	{
		using Aes aes = CreateAesForObjectsCryptography();
		byte[] iV = aes.IV;
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor(_encryptionKey, iV);
		byte[] second = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		bytes = aes.IV.Concat(second).ToArray();
	}

	public override void DecryptForEnteredObject(ref byte[] bytes)
	{
		try
		{
			using Aes aes = CreateAesForObjectsCryptography();
			if (bytes.Length < 16)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.CryptographicException_InputDataTooShort();
			}
			byte[] array = new byte[16];
			Array.Copy(bytes, 0, array, 0, 16);
			using ICryptoTransform cryptoTransform = aes.CreateDecryptor(_encryptionKey, array);
			byte[] array2 = cryptoTransform.TransformFinalBlock(bytes, 16, bytes.Length - 16);
			bytes = array2;
		}
		catch (CryptographicException)
		{
			if (!HandleCryptographicExceptionOnDecryption())
			{
				throw;
			}
		}
	}

	private static Aes CreateAesForObjectsCryptography()
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		aes.BlockSize = 128;
		aes.KeySize = 256;
		return aes;
	}

	private static Aes CreateAesForHashCryptography()
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.None;
		aes.BlockSize = 128;
		aes.KeySize = 128;
		return aes;
	}

	private static Aes CreateAesForKeyCryptography()
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.None;
		aes.BlockSize = 128;
		aes.KeySize = 256;
		return aes;
	}

	private static Aes CreateAesForPermissionsCryptography()
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.None;
		aes.BlockSize = 128;
		aes.KeySize = 256;
		return aes;
	}

	public override void PrepareEncryptionForSaving(string userPassword, string ownerPassword)
	{
		CheckValues(VersionValue, RevisionValue, LengthValue);
		CreateAndStoreEncryptionKey();
		SecurityHandler.Elements.SetInteger("/V", VersionValue.Value);
		SecurityHandler.Elements.SetInteger("/Length", ActualLength.Value);
		uint correctedPermissionsValue = SecurityHandler.GetCorrectedPermissionsValue();
		SecurityHandler.Elements.SetInteger("/P", (int)correctedPermissionsValue);
		byte[] array = ComputePermsValue(correctedPermissionsValue);
		string value = PdfEncoders.RawEncoding.GetString(array, 0, array.Length);
		SecurityHandler.Elements.SetString("/Perms", value);
		SecurityHandler.Elements.SetInteger("/R", RevisionValue.Value);
		if (!EncryptMetadata)
		{
			SecurityHandler.Elements.SetBoolean("/EncryptMetadata", EncryptMetadata);
			PdfDictionary dictionary = SecurityHandler._document.Catalog.Elements.GetDictionary("/Metadata");
			if (dictionary == null)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_CouldNotFindMetadataDictionary();
			}
			SecurityHandler.SetIdentityCryptFilter(dictionary);
		}
		if (string.IsNullOrEmpty(ownerPassword))
		{
			ownerPassword = userPassword;
		}
		byte[] utf8InputPassword = CreateUtf8Password(userPassword);
		byte[] utf8InputPassword2 = CreateUtf8Password(ownerPassword);
		(byte[] UserValue, byte[] UserEValue) tuple = ComputeUserValues(utf8InputPassword);
		byte[] item = tuple.UserValue;
		byte[] item2 = tuple.UserEValue;
		(byte[] OwnerValue, byte[] OwnerEValue) tuple2 = ComputeOwnerValues(utf8InputPassword2, item);
		byte[] item3 = tuple2.OwnerValue;
		byte[] item4 = tuple2.OwnerEValue;
		string value2 = PdfEncoders.RawEncoding.GetString(item, 0, item.Length);
		SecurityHandler.Elements.SetString("/U", value2);
		string value3 = PdfEncoders.RawEncoding.GetString(item2, 0, item2.Length);
		SecurityHandler.Elements.SetString("/UE", value3);
		string value4 = PdfEncoders.RawEncoding.GetString(item3, 0, item3.Length);
		SecurityHandler.Elements.SetString("/O", value4);
		string value5 = PdfEncoders.RawEncoding.GetString(item4, 0, item4.Length);
		SecurityHandler.Elements.SetString("/OE", value5);
	}

	private void CreateAndStoreEncryptionKey()
	{
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(_encryptionKey = new byte[32]);
	}

	private static byte[] CreateUtf8Password(string password)
	{
		string s;
		try
		{
			s = SASLprep.PrepareQuery(password);
		}
		catch (Exception innerException)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_WrappingSASLprepException(innerException);
		}
		byte[] array = Encoding.UTF8.GetBytes(s);
		if (array.Length > 127)
		{
			array = array.Take(127).ToArray();
		}
		return array;
	}

	private (byte[] UserValue, byte[] UserEValue) ComputeUserValues(byte[] utf8InputPassword)
	{
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		byte[] array;
		rNGCryptoServiceProvider.GetBytes(array = new byte[8]);
		byte[] array2;
		rNGCryptoServiceProvider.GetBytes(array2 = new byte[8]);
		byte[] item = ComputeUserHash(utf8InputPassword, array).Concat(array).Concat(array2).ToArray();
		byte[] rgbKey = ComputeUserHash(utf8InputPassword, array2);
		using Aes aes = CreateAesForKeyCryptography();
		byte[] rgbIV = new byte[16];
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor(rgbKey, rgbIV);
		byte[] item2 = cryptoTransform.TransformFinalBlock(_encryptionKey, 0, _encryptionKey.Length);
		return (UserValue: item, UserEValue: item2);
	}

	private (byte[] OwnerValue, byte[] OwnerEValue) ComputeOwnerValues(byte[] utf8InputPassword, byte[] userValue)
	{
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		byte[] array;
		rNGCryptoServiceProvider.GetBytes(array = new byte[8]);
		byte[] array2;
		rNGCryptoServiceProvider.GetBytes(array2 = new byte[8]);
		byte[] item = ComputeOwnerHash(utf8InputPassword, array, userValue).Concat(array).Concat(array2).ToArray();
		byte[] rgbKey = ComputeOwnerHash(utf8InputPassword, array2, userValue);
		using Aes aes = CreateAesForKeyCryptography();
		byte[] rgbIV = new byte[16];
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor(rgbKey, rgbIV);
		byte[] item2 = cryptoTransform.TransformFinalBlock(_encryptionKey, 0, _encryptionKey.Length);
		return (OwnerValue: item, OwnerEValue: item2);
	}

	private static byte[] ComputeUserHash(byte[] password, byte[] salt)
	{
		return ComputeHashInternal(password, salt, computeOwnerHash: false, null);
	}

	private static byte[] ComputeOwnerHash(byte[] password, byte[] salt, byte[]? userValue)
	{
		return ComputeHashInternal(password, salt, computeOwnerHash: true, userValue);
	}

	private static byte[] ComputeHashInternal(byte[] password, byte[] salt, bool computeOwnerHash, byte[]? userValue)
	{
		IEnumerable<byte> enumerable = password.Concat(salt);
		if (computeOwnerHash)
		{
			enumerable = enumerable.Concat(userValue);
		}
		SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(enumerable.ToArray());
		byte b = 0;
		using Aes aes = CreateAesForHashCryptography();
		for (int i = 0; i < 64 || b > i - 32; i++)
		{
			IEnumerable<byte> enumerable2 = password.Concat(array);
			if (computeOwnerHash)
			{
				enumerable2 = enumerable2.Concat(userValue);
			}
			byte[] second = enumerable2.ToArray();
			IEnumerable<byte> enumerable3 = Array.Empty<byte>();
			for (int j = 0; j < 64; j++)
			{
				enumerable3 = enumerable3.Concat(second);
			}
			byte[] array2 = enumerable3.ToArray();
			byte[] subArray = _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(array, _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange.EndAt(16));
			byte[] subArray2 = _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(array, new _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange(16, 32));
			using ICryptoTransform cryptoTransform = aes.CreateEncryptor(subArray, subArray2);
			byte[] array3 = cryptoTransform.TransformFinalBlock(array2, 0, array2.Length);
			BigInteger.DivRem(DotNetHelper.CreateBigInteger(_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(array3, _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange.EndAt(16)), isUnsigned: true, isBigEndian: true), 3, out var remainder);
			if (remainder == 0L)
			{
				array = sHA.ComputeHash(array3);
			}
			else if (remainder == 1L)
			{
				array = SHA384.Create().ComputeHash(array3);
			}
			else if (remainder == 2L)
			{
				array = SHA512.Create().ComputeHash(array3);
			}
			b = array3.Last();
		}
		return _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(array, _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange.EndAt(32));
	}

	private byte[] ComputePermsValue(uint pValue)
	{
		byte[] array = new byte[16]
		{
			(byte)pValue,
			(byte)(pValue >> 8),
			(byte)(pValue >> 16),
			(byte)(pValue >> 24),
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
		for (int i = 4; i < 8; i++)
		{
			array[i] = byte.MaxValue;
		}
		array[8] = (byte)(EncryptMetadata ? 84u : 70u);
		array[9] = 97;
		array[10] = 100;
		array[11] = 98;
		byte[] array2 = new byte[4];
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array2);
		Array.Copy(array2, 0, array, 12, array2.Length);
		using Aes aes = CreateAesForPermissionsCryptography();
		byte[] rgbIV = new byte[16];
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor(_encryptionKey, rgbIV);
		return cryptoTransform.TransformFinalBlock(array, 0, array.Length);
	}

	public override PasswordValidity ValidatePassword(string inputPassword)
	{
		VersionValue = SecurityHandler.Elements.GetInteger("/V");
		RevisionValue = SecurityHandler.Elements.GetInteger("/R");
		LengthValue = (SecurityHandler.Elements.ContainsKey("/Length") ? new int?(SecurityHandler.Elements.GetInteger("/Length")) : ((int?)null));
		CheckValues(VersionValue, RevisionValue, LengthValue);
		byte[] bytes = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/U"));
		byte[] bytes2 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/UE"));
		byte[] bytes3 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/O"));
		byte[] bytes4 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/OE"));
		uint unsignedInteger = SecurityHandler.Elements.GetUnsignedInteger("/P");
		byte[] bytes5 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/Perms"));
		EncryptMetadata = (SecurityHandler.Elements["/EncryptMetadata"] as PdfBoolean)?.Value ?? true;
		byte[] utf8InputPassword = CreateUtf8Password(inputPassword);
		RetrieveAndStoreEncryptionKey(utf8InputPassword, bytes, bytes2, bytes3, bytes4);
		PasswordValidity passwordValidity = PasswordValidity.Invalid;
		if (ValidateOwnerPassword(utf8InputPassword, bytes, bytes3))
		{
			passwordValidity = PasswordValidity.OwnerPassword;
		}
		else if (ValidateUserPassword(utf8InputPassword, bytes))
		{
			passwordValidity = PasswordValidity.UserPassword;
		}
		if (passwordValidity != PasswordValidity.Invalid && !ValidatePermissions(bytes5, unsignedInteger))
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.PdfReaderException_CouldNotVerifyPWithPermsKey();
		}
		return passwordValidity;
	}

	private void RetrieveAndStoreEncryptionKey(byte[] utf8InputPassword, byte[] userValue, byte[] userEValue, byte[] ownerValue, byte[] ownerEValue)
	{
		byte[] rgbIV = new byte[16];
		byte[] userOwnerHashValue = GetUserOwnerHashValue(ownerValue);
		byte[] userOwnerValidationSalt = GetUserOwnerValidationSalt(ownerValue);
		byte[] first = ComputeOwnerHash(utf8InputPassword, userOwnerValidationSalt, userValue);
		Aes aes = CreateAesForKeyCryptography();
		if (Enumerable.SequenceEqual(first, userOwnerHashValue))
		{
			byte[] userOwnerKeySalt = GetUserOwnerKeySalt(ownerValue);
			byte[] rgbKey = ComputeOwnerHash(utf8InputPassword, userOwnerKeySalt, userValue);
			using ICryptoTransform cryptoTransform = aes.CreateDecryptor(rgbKey, rgbIV);
			_encryptionKey = cryptoTransform.TransformFinalBlock(ownerEValue, 0, ownerEValue.Length);
			return;
		}
		byte[] userOwnerKeySalt2 = GetUserOwnerKeySalt(userValue);
		byte[] rgbKey2 = ComputeUserHash(utf8InputPassword, userOwnerKeySalt2);
		using ICryptoTransform cryptoTransform2 = aes.CreateDecryptor(rgbKey2, rgbIV);
		_encryptionKey = cryptoTransform2.TransformFinalBlock(userEValue, 0, userEValue.Length);
	}

	private static byte[] GetUserOwnerHashValue(byte[] userOwnerValue)
	{
		return _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(userOwnerValue, _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange.EndAt(32));
	}

	private static byte[] GetUserOwnerValidationSalt(byte[] userOwnerValue)
	{
		return _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(userOwnerValue, new _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange(32, 40));
	}

	private static byte[] GetUserOwnerKeySalt(byte[] userOwnerValue)
	{
		return _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers.GetSubArray(userOwnerValue, new _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange(40, 48));
	}

	private static bool ValidateUserPassword(byte[] utf8InputPassword, byte[] userValue)
	{
		byte[] userOwnerValidationSalt = GetUserOwnerValidationSalt(userValue);
		byte[] first = ComputeUserHash(utf8InputPassword, userOwnerValidationSalt);
		byte[] userOwnerHashValue = GetUserOwnerHashValue(userValue);
		return Enumerable.SequenceEqual(first, userOwnerHashValue);
	}

	private static bool ValidateOwnerPassword(byte[] utf8InputPassword, byte[] userValue, byte[] ownerValue)
	{
		byte[] userOwnerValidationSalt = GetUserOwnerValidationSalt(ownerValue);
		byte[] first = ComputeOwnerHash(utf8InputPassword, userOwnerValidationSalt, userValue);
		byte[] userOwnerHashValue = GetUserOwnerHashValue(ownerValue);
		return Enumerable.SequenceEqual(first, userOwnerHashValue);
	}

	private bool ValidatePermissions(byte[] permsValue, uint pValue)
	{
		using Aes aes = CreateAesForPermissionsCryptography();
		byte[] rgbIV = new byte[16];
		using ICryptoTransform cryptoTransform = aes.CreateDecryptor(_encryptionKey, rgbIV);
		byte[] array = cryptoTransform.TransformFinalBlock(permsValue, 0, permsValue.Length);
		if (array[9] != 97)
		{
			return false;
		}
		if (array[10] != 100)
		{
			return false;
		}
		if (array[11] != 98)
		{
			return false;
		}
		if (BitConverter.ToUInt32(array.Take(4).ToArray(), 0) != pValue)
		{
			return false;
		}
		char c = (EncryptMetadata ? 'T' : 'F');
		if (array[8] != c)
		{
			return false;
		}
		return true;
	}
}
