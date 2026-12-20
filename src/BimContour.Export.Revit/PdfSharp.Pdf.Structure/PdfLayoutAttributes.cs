namespace PdfSharp.Pdf.Structure;

internal class PdfLayoutAttributes : PdfAttributesBase
{
	public new class Keys : PdfAttributesBase.Keys
	{
		[KeyInfo(KeyType.Rectangle | KeyType.Optional)]
		public const string BBox = "/BBox";
	}

	internal PdfLayoutAttributes(PdfDocument document)
		: base(document)
	{
		SetOwner();
	}

	public PdfLayoutAttributes()
	{
		SetOwner();
	}

	private void SetOwner()
	{
		Elements.SetName("/O", "/Layout");
	}
}
