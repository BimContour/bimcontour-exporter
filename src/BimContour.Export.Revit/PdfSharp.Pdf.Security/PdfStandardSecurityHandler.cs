using System;
using System.Collections.Generic;
using System.Linq;
using PdfSharp.Internal;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security.Encryption;

namespace PdfSharp.Pdf.Security;

internal sealed class PdfStandardSecurityHandler : PdfSecurityHandler
{
	[Obsolete("Use PdfDefaultEncryption instead.")]
	public enum DefaultEncryption
	{
		None,
		Default,
		V1,
		V2With40Bits,
		V2With128Bits,
		V4UsingRC4,
		V4UsingAES,
		V5
	}

	private static class CryptFilterConstants
	{
		public const string FilterValue = "/Crypt";

		public const string DecodeParmsTypeKey = "/Type";

		public const string DecodeParmsTypeValue = "/CryptFilterDecodeParms";

		public const string DecodeParmsNameKey = "/Name";

		public static readonly Func<PdfDictionary, bool> DecodeParmsPredicate = (PdfDictionary x) => x.Elements.GetName("/Type") == "/CryptFilterDecodeParms";

		public const string IdentityFilterValue = "/Identity";

		public const string StandardFilterName = "StdCF";
	}

	internal new sealed class Keys : PdfSecurityHandler.Keys
	{
		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string R = "/R";

		[KeyInfo(KeyType.ByteString | KeyType.Required)]
		public const string O = "/O";

		[KeyInfo(KeyType.ByteString | KeyType.Required)]
		public const string U = "/U";

		[KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
		public const string OE = "/OE";

		[KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
		public const string UE = "/UE";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string P = "/P";

		[KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
		public const string Perms = "/Perms";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string EncryptMetadata = "/EncryptMetadata";

		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	private string _userPassword = "";

	private string _ownerPassword = "";

	private PdfEncryptionBase? _encryption;

	private Dictionary<string, PdfCryptFilter>? _loadedCryptFilters;

	private CryptFilterBase? _defaultCryptFilterStreams;

	private CryptFilterBase? _defaultCryptFilterStrings;

	private CryptFilterBase? _defaultCryptFilterEmbeddedFileStreams;

	private bool IsEncrypted => _encryption != null;

	public string UserPassword
	{
		internal get
		{
			return _userPassword;
		}
		set
		{
			EnsureEncryptionIsSet();
			_userPassword = value;
		}
	}

	public string OwnerPassword
	{
		internal get
		{
			return _ownerPassword;
		}
		set
		{
			EnsureEncryptionIsSet();
			_ownerPassword = value;
		}
	}

	internal PdfUserAccessPermission Permissions
	{
		get
		{
			PdfUserAccessPermission pdfUserAccessPermission = (PdfUserAccessPermission)Elements.GetUnsignedInteger("/P");
			if (pdfUserAccessPermission == 0)
			{
				pdfUserAccessPermission = PdfUserAccessPermission.PermitAll;
			}
			return pdfUserAccessPermission;
		}
		set
		{
			Elements.SetInteger("/P", (int)value);
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfStandardSecurityHandler(PdfDocument document)
		: base(document)
	{
	}

	internal PdfStandardSecurityHandler(PdfDictionary dict)
		: base(dict)
	{
	}

	private void EnsureEncryptionIsSet()
	{
		if (_encryption == null)
		{
			SetDefaultEncryption();
		}
	}

	private void SetDefaultEncryption()
	{
		SetEncryptionToV4UsingAES();
	}

	public void SetEncryptionToNoneAndResetPasswords()
	{
		_userPassword = "";
		_ownerPassword = "";
		_encryption = null;
	}

	[Obsolete("Use SetEncryption(PdfDefaultEncryption encryption) instead.")]
	public void SetEncryption(DefaultEncryption encryption)
	{
		SetEncryption((PdfDefaultEncryption)encryption);
	}

	public void SetEncryption(PdfDefaultEncryption encryption)
	{
		switch (encryption)
		{
		case PdfDefaultEncryption.None:
			SetEncryptionToNoneAndResetPasswords();
			break;
		case PdfDefaultEncryption.Default:
			SetDefaultEncryption();
			break;
		case PdfDefaultEncryption.V1:
			SetEncryptionToV1();
			break;
		case PdfDefaultEncryption.V2With40Bits:
			SetEncryptionToV2();
			break;
		case PdfDefaultEncryption.V2With128Bits:
			SetEncryptionToV2With128Bits();
			break;
		case PdfDefaultEncryption.V4UsingRC4:
			SetEncryptionToV4UsingRC4();
			break;
		case PdfDefaultEncryption.V4UsingAES:
			SetEncryptionToV4UsingAES();
			break;
		case PdfDefaultEncryption.V5:
			SetEncryptionToV5();
			break;
		}
	}

	public void SetEncryptionToV1()
	{
		SetEncryptionFieldToV1To4().SetEncryptionToV1();
	}

	public void SetEncryptionToV2(int length = 40)
	{
		SetEncryptionFieldToV1To4().SetEncryptionToV2(length);
	}

	public void SetEncryptionToV2With128Bits()
	{
		SetEncryptionFieldToV1To4().SetEncryptionToV2(128);
	}

	public void SetEncryptionToV4UsingRC4(bool encryptMetadata = true)
	{
		SetEncryptionFieldToV1To4().SetEncryptionToV4UsingRC4(encryptMetadata);
	}

	public void SetEncryptionToV4UsingAES(bool encryptMetadata = true)
	{
		SetEncryptionFieldToV1To4().SetEncryptionToV4UsingAES(encryptMetadata);
	}

	public void SetEncryptionToV5(bool encryptMetadata = true)
	{
		SetEncryptionFieldToV5().Initialize(encryptMetadata);
	}

	private PdfEncryptionV1To4 SetEncryptionFieldToV1To4()
	{
		PdfEncryptionV1To4 pdfEncryptionV1To = _encryption as PdfEncryptionV1To4;
		if (pdfEncryptionV1To == null)
		{
			pdfEncryptionV1To = (PdfEncryptionV1To4)(_encryption = new PdfEncryptionV1To4(this));
		}
		return pdfEncryptionV1To;
	}

	private PdfEncryptionV5 SetEncryptionFieldToV5()
	{
		PdfEncryptionV5 pdfEncryptionV = _encryption as PdfEncryptionV5;
		if (pdfEncryptionV == null)
		{
			pdfEncryptionV = (PdfEncryptionV5)(_encryption = new PdfEncryptionV5(this));
		}
		return pdfEncryptionV;
	}

	internal PdfStandardSecurityHandler? GetIfEncryptionIsActive()
	{
		if (!IsEncrypted)
		{
			return null;
		}
		return this;
	}

	internal uint GetCorrectedPermissionsValue()
	{
		return (uint)((Permissions & (PdfUserAccessPermission)(-4)) | (PdfUserAccessPermission)0x2C0);
	}

	internal void EnterObject(PdfObjectID id)
	{
		GetEncryption().EnterObject(id);
	}

	internal void LeaveObject()
	{
		GetEncryption().LeaveObject();
	}

	private bool IsSecurityHandler(PdfObject pdfObject)
	{
		if (!(pdfObject is PdfDictionary pdfDictionary))
		{
			return false;
		}
		for (PdfTrailer pdfTrailer = _document.Trailer; pdfTrailer != null; pdfTrailer = pdfTrailer.PreviousTrailer)
		{
			if (pdfDictionary.Reference == pdfTrailer.SecurityHandler.Reference)
			{
				return true;
			}
		}
		return false;
	}

	public void DecryptObject(PdfObject value)
	{
		if (IsSecurityHandler(value) || value is PdfCrossReferenceStream)
		{
			return;
		}
		EnterObject(value.ObjectID);
		if (!(value is PdfDictionary dict))
		{
			if (!(value is PdfArray array))
			{
				if (value is PdfStringObject value2)
				{
					DecryptString(value2);
				}
			}
			else
			{
				DecryptArray(array);
			}
		}
		else
		{
			DecryptDictionary(dict);
		}
		LeaveObject();
	}

	private void DecryptDictionary(PdfDictionary dict)
	{
		foreach (KeyValuePair<string, PdfItem> element in dict.Elements)
		{
			PdfItem value = element.Value;
			if (!(value is PdfString value2))
			{
				if (!(value is PdfDictionary dict2))
				{
					if (value is PdfArray array)
					{
						DecryptArray(array);
					}
				}
				else
				{
					DecryptDictionary(dict2);
				}
			}
			else
			{
				DecryptString(value2);
			}
		}
		if (dict.Stream != null)
		{
			byte[] bytes = dict.Stream.Value;
			if (bytes.Length != 0)
			{
				DecryptStream(ref bytes, dict);
				dict.Stream.Value = bytes;
			}
		}
	}

	private void DecryptArray(PdfArray array)
	{
		int count = array.Elements.Count;
		for (int i = 0; i < count; i++)
		{
			PdfItem pdfItem = array.Elements[i];
			if (!(pdfItem is PdfString value))
			{
				if (!(pdfItem is PdfDictionary dict))
				{
					if (pdfItem is PdfArray array2)
					{
						DecryptArray(array2);
					}
				}
				else
				{
					DecryptDictionary(dict);
				}
			}
			else
			{
				DecryptString(value);
			}
		}
	}

	private void DecryptString(PdfStringObject value)
	{
		if (value.Length != 0)
		{
			byte[] bytes = value.GetRawBytes();
			DecryptString(ref bytes);
			value.SetRawBytes(bytes);
		}
	}

	private void DecryptString(PdfString value)
	{
		if (value.Length != 0)
		{
			byte[] bytes = value.GetRawBytes();
			DecryptString(ref bytes);
			value.SetRawBytes(bytes);
		}
	}

	internal void EncryptString(ref byte[] bytes)
	{
		if (bytes.Length == 0)
		{
			return;
		}
		if (VersionSupportsCryptFilter())
		{
			CryptFilterBase defaultCryptFilterStrings = _defaultCryptFilterStrings;
			if (defaultCryptFilterStrings != null && defaultCryptFilterStrings.EncryptForEnteredObject(ref bytes))
			{
				return;
			}
		}
		GetEncryption().EncryptForEnteredObject(ref bytes);
	}

	internal void DecryptString(ref byte[] bytes)
	{
		if (bytes.Length == 0)
		{
			return;
		}
		if (VersionSupportsCryptFilter())
		{
			CryptFilterBase defaultCryptFilterStrings = _defaultCryptFilterStrings;
			if (defaultCryptFilterStrings != null && defaultCryptFilterStrings.DecryptForEnteredObject(ref bytes))
			{
				return;
			}
		}
		GetEncryption().DecryptForEnteredObject(ref bytes);
	}

	internal void EncryptStream(ref byte[] bytes, PdfDictionary dictionary)
	{
		if (bytes.Length == 0)
		{
			return;
		}
		if (VersionSupportsCryptFilter())
		{
			CryptFilterBase cryptFilter = GetCryptFilter(dictionary);
			if (cryptFilter != null && cryptFilter.EncryptForEnteredObject(ref bytes))
			{
				return;
			}
		}
		GetEncryption().EncryptForEnteredObject(ref bytes);
	}

	internal void DecryptStream(ref byte[] bytes, PdfDictionary dictionary)
	{
		if (bytes.Length == 0)
		{
			return;
		}
		if (VersionSupportsCryptFilter())
		{
			CryptFilterBase cryptFilter = GetCryptFilter(dictionary);
			if (cryptFilter != null && cryptFilter.DecryptForEnteredObject(ref bytes))
			{
				return;
			}
		}
		GetEncryption().DecryptForEnteredObject(ref bytes);
	}

	internal void PrepareForReading()
	{
		if (Elements.GetName("/Filter") != "/Standard")
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.PdfReaderException_UnknownEncryption();
		}
		int integer = Elements.GetInteger("/V");
		if (PdfEncryptionV1To4.IsVersionSupported(integer))
		{
			SetEncryptionFieldToV1To4();
		}
		else if (PdfEncryptionV5.IsVersionSupported(integer))
		{
			SetEncryptionFieldToV5();
		}
		GetEncryption().InitializeFromLoadedSecurityHandler();
		LoadCryptFilters(initializeCryptFilters: true);
		if (_loadedCryptFilters == null)
		{
			return;
		}
		foreach (PdfCryptFilter value in _loadedCryptFilters.Values)
		{
			value.PrepareForProcessing();
		}
	}

	internal void PrepareForWriting()
	{
		Elements["/Filter"] = new PdfName("/Standard");
		GetEncryption().PrepareEncryptionForSaving(UserPassword, OwnerPassword);
		LoadCryptFilters(initializeCryptFilters: false);
		if (_loadedCryptFilters == null)
		{
			return;
		}
		foreach (PdfCryptFilter value in _loadedCryptFilters.Values)
		{
			value.PrepareForProcessing();
		}
	}

	internal PasswordValidity ValidatePassword(string? inputPassword)
	{
		if (inputPassword == null)
		{
			inputPassword = "";
		}
		PasswordValidity passwordValidity = GetEncryption().ValidatePassword(inputPassword);
		_document.SecuritySettings.HasOwnerPermissions = passwordValidity == PasswordValidity.OwnerPassword;
		return passwordValidity;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		PdfStandardSecurityHandler effectiveSecurityHandler = writer.EffectiveSecurityHandler;
		writer.EffectiveSecurityHandler = null;
		base.WriteObject(writer);
		writer.EffectiveSecurityHandler = effectiveSecurityHandler;
	}

	internal PdfEncryptionBase GetEncryption()
	{
		if (_encryption == null)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_NoEncryptionSet();
		}
		return _encryption;
	}

	private bool VersionSupportsCryptFilter()
	{
		int? versionValue = GetEncryption().VersionValue;
		if (versionValue.HasValue)
		{
			int valueOrDefault = versionValue.GetValueOrDefault();
			if ((uint)(valueOrDefault - 4) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureCryptFiltersAreSupported()
	{
		if (!VersionSupportsCryptFilter())
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_CryptFiltersNotSupportedForChosenEncryptionVersion();
		}
	}

	private bool VersionNeedsCryptFilter()
	{
		return VersionSupportsCryptFilter();
	}

	private void EnsureCryptFiltersAreNotNeeded()
	{
		if (VersionNeedsCryptFilter())
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_CryptFiltersNeededForChosenEncryptionVersion();
		}
	}

	public void RemoveCryptFilters()
	{
		RemoveCryptFilters(force: false);
	}

	private void RemoveCryptFilters(bool force)
	{
		if (!force)
		{
			EnsureCryptFiltersAreNotNeeded();
		}
		Elements.Remove("/CF");
		Elements.Remove("/StmF");
		Elements.Remove("/StrF");
		Elements.Remove("/EFF");
		ResetCryptFilterEntriesInAllElements();
	}

	public PdfCryptFilter CreateCryptFilter()
	{
		return new PdfCryptFilter(this);
	}

	public PdfCryptFilter GetOrAddStandardCryptFilter(bool asDefaultIfNew = true)
	{
		EnsureCryptFiltersAreSupported();
		PdfCryptFilter pdfCryptFilter = ((PdfCryptFilters)Elements.GetValue("/CF"))?.GetCryptFilter("StdCF");
		if (pdfCryptFilter == null)
		{
			pdfCryptFilter = CreateCryptFilter();
			AddCryptFilter("StdCF", pdfCryptFilter, asDefaultIfNew);
		}
		return pdfCryptFilter;
	}

	public void AddCryptFilter(string name, PdfCryptFilter cryptFilter, bool asDefault = false)
	{
		EnsureCryptFiltersAreSupported();
		PdfCryptFilters pdfCryptFilters = (PdfCryptFilters)Elements.GetValue("/CF");
		if (pdfCryptFilters == null)
		{
			pdfCryptFilters = new PdfCryptFilters();
			Elements.SetObject("/CF", pdfCryptFilters);
		}
		pdfCryptFilters.AddCryptFilter(name, cryptFilter);
		if (asDefault)
		{
			SetCryptFilterAsDefault(name);
		}
	}

	public void EncryptEmbeddedFileStreamsOnly()
	{
		throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.NotImplementedException_EncryptEmbeddedFileStreamsOnlyCurrentlyShutOff();
	}

	public void SetCryptFilterAsDefault(string? name)
	{
		SetCryptFilterAsDefaultForStreams(name);
		SetCryptFilterAsDefaultForStrings(name);
		SetCryptFilterAsDefaultForEmbeddedFileStreams(null);
	}

	public void SetCryptFilterAsDefaultForStreams(string? name)
	{
		SetCryptFilterAsDefaultInternal("/StmF", name);
	}

	public void SetCryptFilterAsDefaultForStrings(string? name)
	{
		SetCryptFilterAsDefaultInternal("/StrF", name);
	}

	public void SetCryptFilterAsDefaultForEmbeddedFileStreams(string? name)
	{
		SetCryptFilterAsDefaultInternal("/EFF", name);
	}

	private void SetCryptFilterAsDefaultInternal(string key, string? name)
	{
		EnsureCryptFiltersAreSupported();
		if (name == null)
		{
			Elements.Remove(key);
			return;
		}
		if (name != PdfName.RemoveSlash("/Identity") && ((PdfCryptFilters)Elements.GetValue("/CF"))?.GetCryptFilter(name) == null)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_UnknownCryptFilterSetToDefault();
		}
		Elements.SetName(key, name);
	}

	private void LoadCryptFilters(bool initializeCryptFilters)
	{
		PdfCryptFilters pdfCryptFilters = (PdfCryptFilters)Elements.GetValue("/CF");
		if (!VersionSupportsCryptFilter() || pdfCryptFilters == null || pdfCryptFilters.IsEmpty())
		{
			_loadedCryptFilters = null;
			_defaultCryptFilterStreams = null;
			_defaultCryptFilterStrings = null;
			_defaultCryptFilterEmbeddedFileStreams = null;
			return;
		}
		_loadedCryptFilters = pdfCryptFilters.GetCryptFiltersAsDictionary();
		if (initializeCryptFilters)
		{
			foreach (KeyValuePair<string, PdfCryptFilter> loadedCryptFilter in _loadedCryptFilters)
			{
				loadedCryptFilter.Value.Initialize(this);
			}
		}
		_defaultCryptFilterStreams = GetDefaultCryptFilter(PdfName.RemoveSlash(Elements.GetName("/StmF")));
		_defaultCryptFilterStrings = GetDefaultCryptFilter(PdfName.RemoveSlash(Elements.GetName("/StrF")));
		_defaultCryptFilterEmbeddedFileStreams = GetDefaultCryptFilter(PdfName.RemoveSlash(Elements.GetName("/EFF")), _defaultCryptFilterStreams);
	}

	private CryptFilterBase GetDefaultCryptFilter(string cryptFilterName)
	{
		return GetDefaultCryptFilter(cryptFilterName, IdentityCryptFilter.Instance);
	}

	private CryptFilterBase GetDefaultCryptFilter(string cryptFilterName, CryptFilterBase @default)
	{
		if (cryptFilterName == PdfName.RemoveSlash("/Identity"))
		{
			return IdentityCryptFilter.Instance;
		}
		if (string.IsNullOrEmpty(cryptFilterName))
		{
			return @default;
		}
		return _loadedCryptFilters?[cryptFilterName] ?? throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_UnknownCryptFilter();
	}

	public void ResetCryptFilter(PdfDictionary dictionary)
	{
		dictionary.Elements.ArrayOrSingleItem.Remove<PdfName>("/Filter", "/Crypt");
		dictionary.Elements.ArrayOrSingleItem.Remove("/DecodeParms", CryptFilterConstants.DecodeParmsPredicate);
	}

	private void ResetCryptFilterEntriesInAllElements()
	{
		PdfReference[] allReferences = _document.IrefTable.AllReferences;
		for (int i = 0; i < allReferences.Length; i++)
		{
			if (allReferences[i].Value is PdfDictionary dictionary)
			{
				ResetCryptFilter(dictionary);
			}
		}
	}

	public void SetIdentityCryptFilter(PdfDictionary dictionary)
	{
		SetCryptFilter(dictionary, "/Identity");
	}

	public void SetCryptFilter(PdfDictionary dictionary, string cryptFilterName)
	{
		ResetCryptFilter(dictionary);
		EnsureCryptFiltersAreSupported();
		if (PdfName.AddSlash(cryptFilterName) != "/Identity" && ((PdfCryptFilters)Elements.GetValue("/CF"))?.GetCryptFilter(cryptFilterName) == null)
		{
			throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ArgumentException_UnknownCryptFilter();
		}
		dictionary.Elements.ArrayOrSingleItem.Add("/Filter", new PdfName("/Crypt"), prepend: true);
		PdfDictionary pdfDictionary = new PdfDictionary(dictionary._document);
		pdfDictionary.Elements.SetName("/Type", "/CryptFilterDecodeParms");
		pdfDictionary.Elements.SetName("/Name", cryptFilterName);
		dictionary.Elements.ArrayOrSingleItem.Add("/DecodeParms", pdfDictionary);
	}

	public CryptFilterBase? GetCryptFilter(PdfDictionary dictionary)
	{
		if (dictionary.Elements.GetName("/Type") == "/XRef")
		{
			return IdentityCryptFilter.Instance;
		}
		List<PdfItem> list = dictionary.Elements.ArrayOrSingleItem.GetAll("/Filter").ToList();
		PdfName pdfName = list.OfType<PdfName>().FirstOrDefault((PdfName x) => x.Equals("/Crypt"));
		if ((object)pdfName != null)
		{
			int num = list.IndexOf(pdfName);
			List<PdfItem> list2 = dictionary.Elements.ArrayOrSingleItem.GetAll("/DecodeParms").ToList();
			if (((num < list2.Count) ? list2[num] : null) is PdfDictionary pdfDictionary)
			{
				if (pdfDictionary.Elements.GetName("/Type") == "/CryptFilterDecodeParms")
				{
					string name = pdfDictionary.Elements.GetName("/Name");
					if (name == "/Identity")
					{
						return IdentityCryptFilter.Instance;
					}
					string text = PdfName.RemoveSlash(name);
					if (!string.IsNullOrEmpty(text))
					{
						return _loadedCryptFilters[text];
					}
				}
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_CryptFilterDecodeParmsNotInitializedCorrectly();
			}
			return IdentityCryptFilter.Instance;
		}
		if (PdfEmbeddedFileStream.IsEmbeddedFile(dictionary))
		{
			return _defaultCryptFilterEmbeddedFileStreams;
		}
		return _defaultCryptFilterStreams;
	}
}
