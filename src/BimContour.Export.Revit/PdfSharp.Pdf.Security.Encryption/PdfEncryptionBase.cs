using Microsoft.Extensions.Logging;
using PdfSharp.Logging;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Security.Encryption;

internal abstract class PdfEncryptionBase
{
	protected PdfStandardSecurityHandler SecurityHandler;

	public int? VersionValue { get; protected set; }

	public int? RevisionValue { get; protected set; }

	public int? LengthValue { get; protected set; }

	public int? ActualLength { get; protected set; }

	public bool EncryptMetadata { get; protected set; }

	protected PdfEncryptionBase(PdfStandardSecurityHandler securityHandler)
	{
		SecurityHandler = securityHandler;
	}

	public abstract void InitializeFromLoadedSecurityHandler();

	public abstract void EnterObject(PdfObjectID id);

	public abstract void LeaveObject();

	public abstract void EncryptForEnteredObject(ref byte[] bytes);

	public abstract void DecryptForEnteredObject(ref byte[] bytes);

	protected bool HandleCryptographicExceptionOnDecryption()
	{
		if (Capabilities.Compatibility.IgnoreErrorsOnDecryption)
		{
			PdfSharpLogHost.Logger.LogWarning("A cryptographic exception occurred while decrypting an object. PDFsharp will handle the content as not encrypted.\nIf PDFsharp will not be able to load the file due to consequential errors, the encryption of the file does not meet the specifications for the supported encryption methods.\nIf PDFsharp will load the file and the contents seem to be correct, the file is at least partly not encrypted as expected.");
			return true;
		}
		return false;
	}

	public abstract void PrepareEncryptionForSaving(string userPassword, string ownerPassword);

	public abstract PasswordValidity ValidatePassword(string inputPassword);
}
