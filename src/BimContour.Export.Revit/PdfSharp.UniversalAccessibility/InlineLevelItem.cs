using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class InlineLevelItem : StructureElementItem
{
	public InlineLevelItem(PdfStructureElement element)
		: base(element, StructureTypeCategory.InlineLevelStructureElement)
	{
	}

	public override void BeginItem()
	{
	}

	public override void EndItem()
	{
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
