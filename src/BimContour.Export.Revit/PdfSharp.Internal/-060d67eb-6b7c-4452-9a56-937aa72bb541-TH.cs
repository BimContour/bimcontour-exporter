using System;
using System.Security.Cryptography;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Internal;

internal static class _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH
{
	private const string SendUsTheFile = "\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.";

	public static InvalidOperationException InvalidOperationException_CouldNotFindMetadataDictionary()
	{
		return new InvalidOperationException("Could not find document’s metadata dictionary.\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.");
	}

	public static ObjectNotAvailableException ObjectNotAvailableException_CannotRetrieveStreamLength(Exception? innerException = null)
	{
		if (innerException == null)
		{
			return new ObjectNotAvailableException("Cannot retrieve stream length.\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.");
		}
		return new ObjectNotAvailableException("Cannot retrieve stream length.\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.", innerException);
	}

	public static InvalidOperationException InvalidOperationException_ReferencesOfObjectStreamNotYetRead()
	{
		return new InvalidOperationException("References of object stream are not yet read.\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.");
	}

	public static PdfReaderException PdfReaderException_ObjectCouldNotBeFoundInObjectStreams()
	{
		return new PdfReaderException("Object could not be found in object streams.\nPDFsharp cannot read this PDF file. If you think your file is a valid PDF file please send it to us so that we can fix this bug in the PDF parser.");
	}

	public static PdfReaderException PdfReaderException_UnknownEncryption()
	{
		return new PdfReaderException("The PDF document is protected with an encryption not supported by PDFsharp.");
	}

	public static InvalidOperationException InvalidOperationException_NoEncryptionSet()
	{
		return new InvalidOperationException("Encryption has to be set to use encryption methods.");
	}

	public static InvalidOperationException InvalidOperationException_EncryptionRevisionValueNotYetCalculated()
	{
		return new InvalidOperationException("The encryption revision value has not been calculated.");
	}

	public static CryptographicException CryptographicException_InputDataTooShort()
	{
		return new CryptographicException("The input data is too short to hold encrypted content.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidVersionValueForEncryptionVersion1To4()
	{
		return new InvalidOperationException("The encryption version value must be 1, 2, or 4 for encryptions lower than version 5.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidPasswordKeyLengthForEncryptionVersion1To4(int len)
	{
		return new InvalidOperationException($"Password keys must have a length of 32 bytes. Found {len} bytes.");
	}

	public static InvalidOperationException InvalidOperationException_EncryptionKeyNotSetForEncryptionVersion1To4()
	{
		return new InvalidOperationException("Encryption key for the entered indirect PdfObject has to be set.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidKeyLengthForEncryptionVersion2()
	{
		return new InvalidOperationException("For V2 encryption the key length must be a multiple of 8 in the range 40 to 128.");
	}

	public static InvalidOperationException InvalidOperationException_AESNotSupportedForChosenEncryptionVersion()
	{
		return new InvalidOperationException("AES is not supported in encryption versions lower than 4.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidVersionValueForEncryptionVersion5()
	{
		return new InvalidOperationException("The encryption version value must be 5 for encryption version 5.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidRevisionValueForEncryptionVersion5()
	{
		return new InvalidOperationException("The encryption revision value must be 6 for encryption version 5.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidLengthValueForEncryptionVersion5()
	{
		return new InvalidOperationException("The Length value must be omitted or 256 for encryption version 5.");
	}

	public static PdfReaderException PdfReaderException_CouldNotVerifyPWithPermsKey()
	{
		return new PdfReaderException("The document seems to be not correctly encrypted. Could not verify P with Perms key.");
	}

	public static NotImplementedException NotImplementedException_EncryptEmbeddedFileStreamsOnlyCurrentlyShutOff()
	{
		return new NotImplementedException("The current implementation is shut off, as it does not work correctly and produces PDF files common PDF readers cannot access the embedded file stream correctly.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidVersionForEncryptEmbeddedFilesOnly()
	{
		return new InvalidOperationException("To encrypt embedded files only, version 4 or 5 has to be used in order to use crypt filters.");
	}

	public static InvalidOperationException InvalidOperationException_MissingDefaultCryptFilter(string filterName)
	{
		return new InvalidOperationException("The default crypt filter " + filterName + " has not been created.");
	}

	public static InvalidOperationException InvalidOperationException_CryptFiltersNotSupportedForChosenEncryptionVersion()
	{
		return new InvalidOperationException("Crypt filters are not supported for the chosen encryption version. Use version 4 or 5 to use crypt filters.");
	}

	public static InvalidOperationException InvalidOperationException_CryptFiltersNotSupportedForChosenEncryptionRevision()
	{
		return new InvalidOperationException("Crypt filters are not supported for the chosen encryption revision. Only revisions 4 and 6 support crypt filters.");
	}

	public static InvalidOperationException InvalidOperationException_CryptFiltersNeededForChosenEncryptionVersion()
	{
		return new InvalidOperationException("Crypt filters are needed for the chosen encryption version. Use version 1 or 2 to encrypt without crypt filters.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidCryptFilterMethod()
	{
		return new InvalidOperationException("Invalid crypt filter method.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidCryptFilterMethodForEncryptionRevision4()
	{
		return new InvalidOperationException("For encryption revision 4 the crypt filter method must be V2 (RC4) or AESV2 (AES-128).");
	}

	public static InvalidOperationException InvalidOperationException_InvalidCryptFilterMethodForEncryptionRevision6()
	{
		return new InvalidOperationException("For encryption revision 6 the crypt filter method must be AESV3 (AES-256).");
	}

	public static InvalidOperationException InvalidOperationException_InvalidLengthValueForCryptFilterMethodV2()
	{
		return new InvalidOperationException("For crypt filter method V2 the default range of the key length is valid. According to this, key length must be a multiple of 8 in the range 40 to 256.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidLengthValueForCryptFilterMethodAESV2()
	{
		return new InvalidOperationException("For crypt filter method AESV2 the key length must be 128.");
	}

	public static InvalidOperationException InvalidOperationException_InvalidLengthValueForCryptFilterMethodAESV3()
	{
		return new InvalidOperationException("For crypt filter method AESV3 the key length must be 256.");
	}

	public static InvalidOperationException InvalidOperationException_CryptFilterDecodeParmsNotInitializedCorrectly()
	{
		return new InvalidOperationException("Crypt filter value for PdfDictionary is set but CryptFilterDecodeParms are not initialized correctly.");
	}

	public static ArgumentException ArgumentException_UnknownCryptFilter()
	{
		return new ArgumentException("The given crypt filter name is unknown.");
	}

	public static ArgumentException ArgumentException_UnknownCryptFilterSetToDefault()
	{
		return new ArgumentException("Only known crypt filters or Identity filter can be defined as default.");
	}

	public static ArgumentException ArgumentException_WrappingSASLprepException(Exception innerException)
	{
		return new ArgumentException("An error occurred while processing the password.", innerException);
	}

	public static ArgumentException ArgumentException_SASLprepProhibitedCharacter(int codePoint, int position)
	{
		return new ArgumentException($"Prohibited character '0x{codePoint:X}' at position {position}.");
	}

	public static ArgumentException ArgumentException_SASLprepProhibitedUnassignedCodepoint(int codePoint, int position)
	{
		return new ArgumentException($"Prohibited unassigned code point '0x{codePoint:X}' at position {position}.");
	}

	public static ArgumentException ArgumentException_SASLprepRandALCatAndLCatCharacters()
	{
		return new ArgumentException("Violation of bidirectional character requirements. String contains RandALCat characters, but also LCat characters.");
	}

	public static ArgumentException ArgumentException_SASLprepRandALCatButFirstOrLastDivergent()
	{
		return new ArgumentException("Violation of bidirectional character requirements. String contains RandALCat characters, but the first or last character is not RandALCat.");
	}
}
