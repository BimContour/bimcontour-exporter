namespace PdfSharp.Pdf.Structure;

internal sealed class PdfMarkedContentReference : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "MCR")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Pg = "/Pg";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string Stm = "/Stm";

		[KeyInfo(KeyType.Optional)]
		public const string StmOwn = "/StmOwn";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string MCID = "/MCID";
	}

	public PdfMarkedContentReference()
	{
		Elements.SetName("/Type", "/MCR");
	}

	public PdfMarkedContentReference(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/MCR");
	}
}
