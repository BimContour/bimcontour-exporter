using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class IllustrationItem : StructureElementItem
{
	public string? AltText { get; set; }

	public XRect BoundingRect { get; set; }

	public IllustrationItem(PdfStructureElement element)
		: base(element, StructureTypeCategory.IllustrationElement)
	{
	}

	public override void BeginItem()
	{
		StructureBuilder.UaManager.BeginGraphicMode();
	}

	public override void EndItem()
	{
		Element.Elements.SetString("/Alt", AltText ?? "");
		Element.LayoutAttributes.Elements.SetRectangle("/BBox", new PdfRectangle(BoundingRect));
	}

	public override void OnDrawString()
	{
		StructureBuilder.BeginMarkedContentInternal(this);
	}

	public override void OnDraw()
	{
		StructureBuilder.BeginMarkedContentInternal(this);
	}
}
