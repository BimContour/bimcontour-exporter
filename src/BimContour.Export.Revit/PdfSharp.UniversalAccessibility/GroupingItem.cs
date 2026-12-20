using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class GroupingItem : StructureElementItem
{
	public GroupingItem(PdfStructureElement element)
		: base(element, StructureTypeCategory.GroupingElement)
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
	}
}
