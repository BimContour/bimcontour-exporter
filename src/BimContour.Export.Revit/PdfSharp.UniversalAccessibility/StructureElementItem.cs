using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class StructureElementItem : StructureItem
{
	public PdfStructureElement Element;

	public StructureTypeCategory Category;

	protected StructureElementItem(PdfStructureElement element, StructureTypeCategory category)
	{
		Element = element;
		Category = category;
	}
}
