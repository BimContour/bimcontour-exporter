namespace PdfSharp.Pdf.Structure;

internal sealed class PdfObjectReference : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "OBJR")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Pg = "/Pg";

		[KeyInfo(KeyType.Required)]
		public const string Obj = "/Obj";
	}

	public PdfObjectReference()
	{
		Elements.SetName("/Type", "/OBJR");
	}

	public PdfObjectReference(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/OBJR");
	}
}
