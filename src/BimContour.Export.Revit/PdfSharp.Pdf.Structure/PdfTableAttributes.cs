namespace PdfSharp.Pdf.Structure;

internal class PdfTableAttributes : PdfAttributesBase
{
	public new class Keys : PdfAttributesBase.Keys
	{
		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string RowSpan = "/RowSpan";

		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string ColSpan = "/ColSpan";
	}

	internal PdfTableAttributes(PdfDocument document)
		: base(document)
	{
		SetOwner();
	}

	public PdfTableAttributes()
	{
		SetOwner();
	}

	private void SetOwner()
	{
		Elements.SetName("/O", "/Table");
	}
}
