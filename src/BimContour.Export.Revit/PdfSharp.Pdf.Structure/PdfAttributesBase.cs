namespace PdfSharp.Pdf.Structure;

internal abstract class PdfAttributesBase : PdfDictionary
{
	public class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string O = "/O";
	}

	internal PdfAttributesBase(PdfDocument document)
		: base(document)
	{
	}

	protected PdfAttributesBase()
	{
	}
}
