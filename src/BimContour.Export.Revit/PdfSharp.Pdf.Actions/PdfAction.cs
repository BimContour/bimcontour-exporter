namespace PdfSharp.Pdf.Actions;

internal abstract class PdfAction : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "Action")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string S = "/S";

		[KeyInfo(KeyType.ArrayOrDictionary | KeyType.Optional)]
		public const string Next = "/Next";
	}

	protected PdfAction()
	{
		Elements.SetName("/Type", "/Action");
	}

	protected PdfAction(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/Action");
	}
}
