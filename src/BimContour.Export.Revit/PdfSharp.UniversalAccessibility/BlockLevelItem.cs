using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class BlockLevelItem : StructureElementItem
{
	public BlockLevelItem(PdfStructureElement element)
		: base(element, StructureTypeCategory.BlockLevelStructureElement)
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
