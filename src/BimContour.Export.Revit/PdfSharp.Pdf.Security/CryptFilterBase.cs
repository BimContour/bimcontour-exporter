namespace PdfSharp.Pdf.Security;

internal abstract class CryptFilterBase : PdfDictionary
{
	protected CryptFilterBase()
	{
	}

	protected CryptFilterBase(PdfDictionary dict)
		: base(dict)
	{
	}

	internal abstract bool EncryptForEnteredObject(ref byte[] bytes);

	internal abstract bool DecryptForEnteredObject(ref byte[] bytes);
}
