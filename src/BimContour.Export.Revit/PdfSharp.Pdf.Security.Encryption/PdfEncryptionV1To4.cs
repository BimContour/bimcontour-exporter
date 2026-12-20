using System;
using System.Linq;
using System.Security.Cryptography;
using PdfSharp.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.Security.Encryption;

internal class PdfEncryptionV1To4(PdfStandardSecurityHandler securityHandler) : PdfEncryptionBase(securityHandler)
{
	private static readonly byte[] PasswordPadding = new byte[32]
	{
		40, 191, 78, 94, 78, 117, 138, 65, 100, 0,
		78, 86, 255, 250, 1, 8, 46, 46, 0, 182,
		208, 104, 62, 128, 47, 12, 169, 254, 100, 83,
		105, 122
	};

	private byte[] _globalEncryptionKey;

	private PdfObjectID? _objectId;

	private byte[]? _objectEncryptionKeyRC4;

	private byte[]? _objectEncryptionKeyAES;

	private int _objectEncryptionKeySize;

	private readonly MD5 _md5 = MD5.Create();

	private readonly RC4 _rc4 = new RC4();

	public void SetEncryptionToV1()
	{
		Initialize(1);
		SecurityHandler.RemoveCryptFilters();
		SecurityHandler._document.SetRequiredVersion(12);
	}

	public void SetEncryptionToV2(int length = 40)
	{
		Initialize(2, length);
		SecurityHandler.RemoveCryptFilters();
		SecurityHandler._document.SetRequiredVersion(14);
	}

	public void SetEncryptionToV4UsingRC4(bool encryptMetadata = true)
	{
		Initialize(4, null, encryptMetadata);
		SecurityHandler.GetOrAddStandardCryptFilter().SetEncryptionToRC4ForV4(ActualLength.Value);
		SecurityHandler._document.SetRequiredVersion(15);
	}

	public void SetEncryptionToV4UsingAES(bool encryptMetadata = true)
	{
		Initialize(4, null, encryptMetadata);
		SecurityHandler.GetOrAddStandardCryptFilter().SetEncryptionToAESForV4();
		SecurityHandler._document.SetRequiredVersion(16);
	}

	public override void InitializeFromLoadedSecurityHandler()
	{
		VersionValue = SecurityHandler.Elements.GetInteger("/V");
		RevisionValue = SecurityHandler.Elements.GetInteger("/R");
		LengthValue = (SecurityHandler.Elements.ContainsKey("/Length") ? new int?(SecurityHandler.Elements.GetInteger("/Length")) : ((int?)null));
		UpdateActualLength();
		EncryptMetadata = (SecurityHandler.Elements["/EncryptMetadata"] as PdfBoolean)?.Value ?? true;
		CheckVersionAndLength(VersionValue, LengthValue);
		_ = CalculateRevisionValue(VersionValue.Value, SecurityHandler.GetCorrectedPermissionsValue()) == RevisionValue;
	}

	private void Initialize(int versionValue, int? lengthValue = null, bool encryptMetadata = true)
	{
		CheckVersionAndLength(versionValue, lengthValue);
		VersionValue = versionValue;
		RevisionValue = null;
		LengthValue = lengthValue;
		UpdateActualLength();
		EncryptMetadata = encryptMetadata;
	}

	private void UpdateActualLength()
	{
		ActualLength = VersionValue switch
		{
			1 => 40, 
			2 => LengthValue ?? 40, 
			4 => 128, 
			_ => throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidVersionValueForEncryptionVersion1To4(), 
		};
	}

	private static void CheckVersionAndLength(int? versionValue, int? lengthValue)
	{
		if (!IsVersionSupported(versionValue))
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidVersionValueForEncryptionVersion1To4();
		}
		if (versionValue == 2)
		{
			bool flag;
			switch (lengthValue)
			{
			default:
				flag = true;
				break;
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 96:
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
			case 103:
			case 104:
			case 105:
			case 106:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 125:
			case 126:
			case 127:
			case 128:
				flag = false;
				break;
			}
			if (flag || lengthValue % 8 > 0)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidKeyLengthForEncryptionVersion2();
			}
		}
	}

	public static bool IsVersionSupported(int? versionValue)
	{
		switch (versionValue)
		{
		case 1:
		case 2:
		case 4:
			return true;
		default:
			return false;
		}
	}

	private void EnsureIsAESSupported()
	{
		int? versionValue = VersionValue;
		if (!versionValue.HasValue || versionValue != 4)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_AESNotSupportedForChosenEncryptionVersion();
		}
	}

	public override void PrepareEncryptionForSaving(string userPassword, string ownerPassword)
	{
		CheckVersionAndLength(VersionValue, LengthValue);
		SecurityHandler.Elements.SetInteger("/V", VersionValue.Value);
		if (LengthValue.HasValue)
		{
			SecurityHandler.Elements.SetInteger("/Length", LengthValue.Value);
		}
		else
		{
			SecurityHandler.Elements.Remove("/Length");
		}
		uint correctedPermissionsValue = SecurityHandler.GetCorrectedPermissionsValue();
		SecurityHandler.Elements.SetInteger("/P", (int)correctedPermissionsValue);
		RevisionValue = CalculateRevisionValue(VersionValue.Value, correctedPermissionsValue);
		SecurityHandler.Elements.SetInteger("/R", RevisionValue.Value);
		if (VersionValue == 4 && !EncryptMetadata)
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
		byte[] bytes = PdfEncoders.RawEncoding.GetBytes(SecurityHandler._document.Internals.FirstDocumentID);
		(byte[] userValue, byte[] ownerValue) tuple = ComputeOwnerAndUserValues(userPassword, ownerPassword, bytes, correctedPermissionsValue);
		byte[] item = tuple.userValue;
		byte[] item2 = tuple.ownerValue;
		string value = PdfEncoders.RawEncoding.GetString(item, 0, item.Length);
		SecurityHandler.Elements.SetString("/U", value);
		string value2 = PdfEncoders.RawEncoding.GetString(item2, 0, item2.Length);
		SecurityHandler.Elements.SetString("/O", value2);
	}

	private int CalculateRevisionValue(int versionValue, uint permissionsValue)
	{
		return versionValue switch
		{
			1 => PdfSecuritySettings.HasPermissionsOfRevision3OrHigherSetTo0(permissionsValue) ? 3 : 2, 
			2 => 3, 
			4 => 4, 
			_ => throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidVersionValueForEncryptionVersion1To4(), 
		};
	}

	private static byte[] PadPassword(string password)
	{
		byte[] array = new byte[32];
		int length = password.Length;
		Array.Copy(PdfEncoders.RawEncoding.GetBytes(password), 0, array, 0, Math.Min(length, 32));
		if (length < 32)
		{
			Array.Copy(PasswordPadding, 0, array, length, 32 - length);
		}
		return array;
	}

	private (byte[] userValue, byte[] ownerValue) ComputeOwnerAndUserValues(string userPassword, string ownerPassword, byte[] documentId, uint permissionsValue)
	{
		byte[] userPad = PadPassword(userPassword);
		byte[] ownerPad = PadPassword(ownerPassword);
		_md5.Initialize();
		byte[] array = ComputeOwnerValue(userPad, ownerPad);
		return (userValue: ComputeUserValue(documentId, userPassword, array, permissionsValue), ownerValue: array);
	}

	private byte[] ComputeOwnerValue(byte[] userPad, byte[] ownerPad)
	{
		byte[] array = new byte[32];
		Array.Copy(userPad, 0, array, 0, 32);
		byte[] array2 = _md5.ComputeHash(ownerPad);
		if (RevisionValue >= 3)
		{
			int num = ActualLength.Value / 8;
			for (int i = 0; i < 50; i++)
			{
				array2 = _md5.ComputeHash(array2, 0, num);
			}
			byte[] array3 = new byte[num];
			for (int j = 0; j < 20; j++)
			{
				for (int k = 0; k < array3.Length; k++)
				{
					array3[k] = (byte)(array2[k] ^ j);
				}
				_rc4.SetKey(array3);
				_rc4.Encrypt(array);
			}
		}
		else
		{
			_rc4.SetKey(array2, 5);
			_rc4.Encrypt(array);
		}
		return array;
	}

	private byte[] ComputeUserValue(byte[] documentId, string userPassword, byte[] ownerValue, uint permissions)
	{
		ComputeAndStoreEncryptionKey(documentId, PadPassword(userPassword), ownerValue, permissions);
		return ComputeUserValueByEncryptionKey(documentId);
	}

	private byte[] ComputeUserValueByEncryptionKey(byte[] documentId)
	{
		byte[] array = new byte[32];
		if (RevisionValue >= 3)
		{
			_md5.Initialize();
			_md5.TransformBlock(PasswordPadding, 0, PasswordPadding.Length, PasswordPadding, 0);
			_md5.TransformFinalBlock(documentId, 0, documentId.Length);
			Array.Copy(_md5.Hash, 0, array, 0, 16);
			for (int i = 16; i < array.Length; i++)
			{
				array[i] = 0;
			}
			int num = ActualLength.Value / 8;
			byte[] array2 = new byte[num];
			for (int j = 0; j < 20; j++)
			{
				for (int k = 0; k < num; k++)
				{
					array2[k] = (byte)(_globalEncryptionKey[k] ^ j);
				}
				_rc4.SetKey(array2);
				_rc4.Encrypt(array, 16);
			}
		}
		else
		{
			_rc4.SetKey(_globalEncryptionKey);
			_rc4.Encrypt(PasswordPadding, array);
		}
		return array;
	}

	private void ComputeAndStoreEncryptionKey(byte[] documentId, byte[] paddedPassword, byte[] ownerValue, uint permissions)
	{
		_md5.Initialize();
		_md5.TransformBlock(paddedPassword, 0, paddedPassword.Length, paddedPassword, 0);
		_md5.TransformBlock(ownerValue, 0, ownerValue.Length, ownerValue, 0);
		byte[] array = new byte[4]
		{
			(byte)permissions,
			(byte)(permissions >> 8),
			(byte)(permissions >> 16),
			(byte)(permissions >> 24)
		};
		_md5.TransformBlock(array, 0, 4, array, 0);
		_md5.TransformBlock(documentId, 0, documentId.Length, documentId, 0);
		if (RevisionValue >= 4 && !EncryptMetadata)
		{
			byte[] array2 = new byte[4] { 255, 255, 255, 255 };
			_md5.TransformBlock(array2, 0, array2.Length, array2, 0);
		}
		_md5.TransformFinalBlock(array, 0, 0);
		byte[] array3 = _md5.Hash;
		int num;
		if (RevisionValue >= 3)
		{
			num = ActualLength.Value / 8;
			for (int i = 0; i < 50; i++)
			{
				using MD5 mD = MD5.Create();
				mD.Initialize();
				array3 = mD.ComputeHash(array3, 0, num);
			}
		}
		else
		{
			num = 5;
		}
		_globalEncryptionKey = new byte[num];
		Array.Copy(array3, 0, _globalEncryptionKey, 0, num);
		_objectEncryptionKeySize = _globalEncryptionKey.Length + 5;
		if (_objectEncryptionKeySize > 16)
		{
			_objectEncryptionKeySize = 16;
		}
	}

	public override PasswordValidity ValidatePassword(string inputPassword)
	{
		VersionValue = SecurityHandler.Elements.GetInteger("/V");
		LengthValue = (SecurityHandler.Elements.ContainsKey("/Length") ? new int?(SecurityHandler.Elements.GetInteger("/Length")) : ((int?)null));
		UpdateActualLength();
		CheckVersionAndLength(VersionValue, LengthValue);
		RevisionValue = SecurityHandler.Elements.GetInteger("/R");
		byte[] bytes = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/U"));
		byte[] bytes2 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Elements.GetString("/O"));
		uint unsignedInteger = SecurityHandler.Elements.GetUnsignedInteger("/P");
		EncryptMetadata = (SecurityHandler.Elements["/EncryptMetadata"] as PdfBoolean)?.Value ?? true;
		byte[] bytes3 = PdfEncoders.RawEncoding.GetBytes(SecurityHandler.Owner.Internals.FirstDocumentID);
		if (ValidateOwnerPassword(bytes3, inputPassword, bytes, bytes2, unsignedInteger))
		{
			return PasswordValidity.OwnerPassword;
		}
		if (ValidateUserPassword(bytes3, inputPassword, bytes, bytes2, unsignedInteger))
		{
			return PasswordValidity.UserPassword;
		}
		return PasswordValidity.Invalid;
	}

	private bool ValidateUserPassword(byte[] documentId, string inputPassword, byte[] userValue, byte[] ownerValue, uint permissionsValue)
	{
		byte[] value = ComputeUserValue(documentId, inputPassword, ownerValue, permissionsValue);
		return EqualsPasswordValue(userValue, value);
	}

	private bool ValidateOwnerPassword(byte[] documentId, string inputPassword, byte[] userValue, byte[] ownerValue, uint permissionsValue)
	{
		byte[] buffer = PadPassword(inputPassword);
		byte[] array = new byte[32];
		Array.Copy(ownerValue, 0, array, 0, 32);
		byte[] array2 = _md5.ComputeHash(buffer);
		if (RevisionValue >= 3)
		{
			int num = ActualLength.Value / 8;
			for (int i = 0; i < 50; i++)
			{
				array2 = _md5.ComputeHash(array2, 0, num);
			}
			byte[] array3 = new byte[num];
			for (int num2 = 19; num2 >= 0; num2--)
			{
				for (int j = 0; j < array3.Length; j++)
				{
					array3[j] = (byte)(array2[j] ^ num2);
				}
				_rc4.SetKey(array3);
				_rc4.Encrypt(array);
			}
		}
		else
		{
			_rc4.SetKey(array2, 5);
			_rc4.Encrypt(array);
		}
		string inputPassword2 = PdfEncoders.RawEncoding.GetString(array, 0, array.Length);
		return ValidateUserPassword(documentId, inputPassword2, userValue, ownerValue, permissionsValue);
	}

	private bool EqualsPasswordValue(byte[] value1, byte[] value2)
	{
		int num = ((RevisionValue >= 3) ? 16 : 32);
		if (value1.Length != 32)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidPasswordKeyLengthForEncryptionVersion1To4(value1.Length);
		}
		if (value2.Length != 32)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidPasswordKeyLengthForEncryptionVersion1To4(value2.Length);
		}
		for (int i = 0; i < num; i++)
		{
			if (value1[i] != value2[i])
			{
				return false;
			}
		}
		return true;
	}

	public override void EnterObject(PdfObjectID id)
	{
		_objectId = id;
		_objectEncryptionKeyRC4 = null;
		_objectEncryptionKeyAES = null;
	}

	public override void LeaveObject()
	{
		_objectId = null;
		_objectEncryptionKeyRC4 = null;
		_objectEncryptionKeyAES = null;
	}

	public override void EncryptForEnteredObject(ref byte[] bytes)
	{
		EncryptForEnteredObjectUsingRC4(ref bytes);
	}

	public override void DecryptForEnteredObject(ref byte[] bytes)
	{
		DecryptForEnteredObjectUsingRC4(ref bytes);
	}

	public void EncryptForEnteredObjectUsingRC4(ref byte[] bytes)
	{
		byte[] objectEncryptionKeyRC = GetObjectEncryptionKeyRC4();
		if (objectEncryptionKeyRC == null || _objectEncryptionKeySize == 0)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_EncryptionKeyNotSetForEncryptionVersion1To4();
		}
		_rc4.SetKey(objectEncryptionKeyRC, _objectEncryptionKeySize);
		_rc4.Encrypt(bytes);
	}

	public void DecryptForEnteredObjectUsingRC4(ref byte[] bytes)
	{
		try
		{
			EncryptForEnteredObjectUsingRC4(ref bytes);
		}
		catch (CryptographicException)
		{
			if (!HandleCryptographicExceptionOnDecryption())
			{
				throw;
			}
		}
	}

	public void EncryptForEnteredObjectUsingAES(ref byte[] bytes)
	{
		EnsureIsAESSupported();
		byte[] objectEncryptionKeyAES = GetObjectEncryptionKeyAES();
		if (objectEncryptionKeyAES == null || _objectEncryptionKeySize == 0)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_EncryptionKeyNotSetForEncryptionVersion1To4();
		}
		using Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		aes.BlockSize = 128;
		aes.KeySize = _objectEncryptionKeySize * 8;
		byte[] iV = aes.IV;
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor(objectEncryptionKeyAES, iV);
		byte[] second = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		bytes = iV.Concat(second).ToArray();
	}

	public void DecryptForEnteredObjectUsingAES(ref byte[] bytes)
	{
		try
		{
			EnsureIsAESSupported();
			byte[] objectEncryptionKeyAES = GetObjectEncryptionKeyAES();
			if (objectEncryptionKeyAES == null || _objectEncryptionKeySize == 0)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_EncryptionKeyNotSetForEncryptionVersion1To4();
			}
			using Aes aes = Aes.Create();
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			aes.BlockSize = 128;
			aes.KeySize = _objectEncryptionKeySize * 8;
			if (bytes.Length < 16)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.CryptographicException_InputDataTooShort();
			}
			byte[] array = new byte[16];
			Array.Copy(bytes, 0, array, 0, 16);
			using ICryptoTransform cryptoTransform = aes.CreateDecryptor(objectEncryptionKeyAES, array);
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

	private byte[]? ComputeObjectEncryptionKey(bool useAES)
	{
		byte[] array = new byte[5];
		_md5.Initialize();
		_md5.TransformBlock(_globalEncryptionKey, 0, _globalEncryptionKey.Length, _globalEncryptionKey, 0);
		array[0] = (byte)_objectId.Value.ObjectNumber;
		array[1] = (byte)(_objectId.Value.ObjectNumber >> 8);
		array[2] = (byte)(_objectId.Value.ObjectNumber >> 16);
		array[3] = (byte)_objectId.Value.GenerationNumber;
		array[4] = (byte)(_objectId.Value.GenerationNumber >> 8);
		_md5.TransformBlock(array, 0, array.Length, array, 0);
		if (useAES)
		{
			byte[] array2 = new byte[4] { 115, 65, 108, 84 };
			"sAlT"u8.ToArray();
			_md5.TransformBlock(array2, 0, array2.Length, array2, 0);
		}
		_md5.TransformFinalBlock(array, 0, 0);
		return _md5.Hash;
	}

	private byte[]? GetObjectEncryptionKeyRC4()
	{
		return _objectEncryptionKeyRC4 ?? (_objectEncryptionKeyRC4 = ComputeObjectEncryptionKey(useAES: false));
	}

	private byte[]? GetObjectEncryptionKeyAES()
	{
		return _objectEncryptionKeyAES ?? (_objectEncryptionKeyAES = ComputeObjectEncryptionKey(useAES: true));
	}
}
