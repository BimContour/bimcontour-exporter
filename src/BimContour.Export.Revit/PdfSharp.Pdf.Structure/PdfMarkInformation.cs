namespace PdfSharp.Pdf.Structure;

internal sealed class PdfMarkInformation : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string Marked = "/Marked";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string UserProperties = "/UserProperties";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string Suspects = "/Suspects";
	}

	public PdfMarkInformation()
	{
	}

	public PdfMarkInformation(PdfDocument document)
		: base(document)
	{
	}
}
