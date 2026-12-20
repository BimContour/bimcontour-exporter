using System;
using PdfSharp.Internal;
using PdfSharp.Pdf.Security.Encryption;

namespace PdfSharp.Pdf.Security;

internal class PdfCryptFilter : CryptFilterBase
{
	public enum CryptFilterMethod
	{
		None,
		V2,
		AESV2,
		AESV3
	}

	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string CFM = "/CFM";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string AuthEvent = "/AuthEvent";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string Length = "/Length";
	}

	private CryptFilterMethod? _cryptFilterMethod;

	private PdfEncryptionBase? _encryption;

	private PdfEncryptionV1To4? _encryptionV1To4;

	private PdfEncryptionV5? _encryptionV5;

	private PdfStandardSecurityHandler? _parentStandardSecurityHandler;

	public PdfCryptFilter(PdfStandardSecurityHandler? parentStandardSecurityHandler)
	{
		Initialize(parentStandardSecurityHandler);
		_parentStandardSecurityHandler?._document.SetRequiredVersion(15);
	}

	internal PdfCryptFilter(PdfDictionary dict)
		: base(dict)
	{
	}

	public void Initialize(PdfStandardSecurityHandler? parentStandardSecurityHandler)
	{
		_parentStandardSecurityHandler = parentStandardSecurityHandler;
	}

	public void SetEncryptionToNone()
	{
		Initialize(CryptFilterMethod.None);
	}

	public void SetEncryptionToRC4ForV4(int length = 128)
	{
		Initialize(CryptFilterMethod.V2, length);
	}

	public void SetEncryptionToAESForV4()
	{
		Initialize(CryptFilterMethod.AESV2, 128);
		_parentStandardSecurityHandler?._document.SetRequiredVersion(16);
	}

	public void SetEncryptionToAESForV5()
	{
		Initialize(CryptFilterMethod.AESV3, 256);
		_parentStandardSecurityHandler?._document.SetRequiredVersion(20);
	}

	private void Initialize(CryptFilterMethod method, int lengthValue = 40)
	{
		CheckLength(method, lengthValue);
		Elements.SetName("/Type", "/CryptFilter");
		Elements.SetName("/AuthEvent", "/DocOpen");
		SetCryptFilterMethod(method);
		if (_parentStandardSecurityHandler != null)
		{
			lengthValue /= 8;
		}
		Elements.SetInteger("/Length", lengthValue);
	}

	private static void CheckLength(CryptFilterMethod method, int lengthValue)
	{
		switch (method)
		{
		case CryptFilterMethod.V2:
		{
			bool flag = ((lengthValue < 40 || lengthValue > 256) ? true : false);
			if (flag || lengthValue % 8 > 0)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidLengthValueForCryptFilterMethodV2();
			}
			break;
		}
		case CryptFilterMethod.AESV2:
			if (lengthValue != 128)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidLengthValueForCryptFilterMethodAESV2();
			}
			break;
		case CryptFilterMethod.AESV3:
			if (lengthValue != 256)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidLengthValueForCryptFilterMethodAESV3();
			}
			break;
		default:
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethod();
		case CryptFilterMethod.None:
			break;
		}
	}

	public void SetAuthEventForEmbeddedFiles()
	{
		Elements.SetName("/AuthEvent", "/EFOpen");
	}

	internal void PrepareForProcessing()
	{
		GetCryptFilterMethod();
		_encryption = _parentStandardSecurityHandler.GetEncryption();
		_encryptionV1To4 = _encryption as PdfEncryptionV1To4;
		_encryptionV5 = _encryption as PdfEncryptionV5;
		if (!_encryption.RevisionValue.HasValue)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_EncryptionRevisionValueNotYetCalculated();
		}
		bool flag;
		switch (_encryption.RevisionValue)
		{
		case 4:
		case 6:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_CryptFiltersNotSupportedForChosenEncryptionRevision();
		}
		flag = _encryption.RevisionValue == 4;
		bool flag2;
		if (flag)
		{
			CryptFilterMethod? cryptFilterMethod = _cryptFilterMethod;
			if (cryptFilterMethod.HasValue)
			{
				CryptFilterMethod valueOrDefault = cryptFilterMethod.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) <= 1u)
				{
					flag2 = true;
					goto IL_00cb;
				}
			}
			flag2 = false;
			goto IL_00cb;
		}
		goto IL_00d1;
		IL_00cb:
		flag = !flag2;
		goto IL_00d1;
		IL_00d1:
		if (flag)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethodForEncryptionRevision4();
		}
		if (_encryption.RevisionValue == 6)
		{
			CryptFilterMethod? cryptFilterMethod = _cryptFilterMethod;
			if (!cryptFilterMethod.HasValue || cryptFilterMethod != CryptFilterMethod.AESV3)
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethodForEncryptionRevision6();
			}
		}
	}

	internal override bool EncryptForEnteredObject(ref byte[] bytes)
	{
		switch (_cryptFilterMethod)
		{
		case CryptFilterMethod.None:
			return false;
		case CryptFilterMethod.V2:
			_encryptionV1To4.EncryptForEnteredObjectUsingRC4(ref bytes);
			return true;
		case CryptFilterMethod.AESV2:
			_encryptionV1To4.EncryptForEnteredObjectUsingAES(ref bytes);
			return true;
		case CryptFilterMethod.AESV3:
			_encryptionV5.EncryptForEnteredObject(ref bytes);
			return true;
		default:
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethod();
		}
	}

	internal override bool DecryptForEnteredObject(ref byte[] bytes)
	{
		switch (_cryptFilterMethod)
		{
		case CryptFilterMethod.None:
			return false;
		case CryptFilterMethod.V2:
			_encryptionV1To4.DecryptForEnteredObjectUsingRC4(ref bytes);
			return true;
		case CryptFilterMethod.AESV2:
			_encryptionV1To4.DecryptForEnteredObjectUsingAES(ref bytes);
			return true;
		case CryptFilterMethod.AESV3:
			_encryptionV5.DecryptForEnteredObject(ref bytes);
			return true;
		default:
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethod();
		}
	}

	private void SetCryptFilterMethod(CryptFilterMethod cryptFilterMethod)
	{
		_cryptFilterMethod = cryptFilterMethod;
		Elements.SetName("/CFM", Enum.GetName(typeof(CryptFilterMethod), cryptFilterMethod) ?? throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_InvalidCryptFilterMethod());
	}

	private CryptFilterMethod GetCryptFilterMethod()
	{
		CryptFilterMethod? cryptFilterMethod = _cryptFilterMethod;
		if (!cryptFilterMethod.HasValue)
		{
			_cryptFilterMethod = (CryptFilterMethod?)Enum.Parse(typeof(CryptFilterMethod), PdfName.RemoveSlash(Elements.GetName("/CFM")));
		}
		return _cryptFilterMethod.GetValueOrDefault();
	}
}
