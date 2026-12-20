namespace PdfSharp.Pdf.Advanced;

internal class PdfSoftMask : PdfDictionary
{
	public class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "Mask")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string S = "/S";

		[KeyInfo(KeyType.Stream | KeyType.Required)]
		public const string G = "/G";

		[KeyInfo(KeyType.Array | KeyType.Optional)]
		public const string BC = "/BC";

		[KeyInfo(KeyType.FunctionOrName | KeyType.Optional)]
		public const string TR = "/TR";
	}

	public PdfSoftMask(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/Mask");
	}
}
