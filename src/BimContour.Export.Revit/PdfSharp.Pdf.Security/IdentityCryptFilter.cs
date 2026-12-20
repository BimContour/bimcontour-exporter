namespace PdfSharp.Pdf.Security;

internal class IdentityCryptFilter : CryptFilterBase
{
	internal static IdentityCryptFilter Instance { get; } = new IdentityCryptFilter();

	internal override bool EncryptForEnteredObject(ref byte[] bytes)
	{
		return true;
	}

	internal override bool DecryptForEnteredObject(ref byte[] bytes)
	{
		return true;
	}
}
