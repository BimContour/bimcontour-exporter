namespace PdfSharp.UniversalAccessibility;

internal class StructureItem
{
	public bool EndMark;

	public StructureBuilder StructureBuilder { get; set; }

	public virtual void BeginItem()
	{
	}

	public virtual void EndItem()
	{
	}

	public virtual void OnDrawString()
	{
	}

	public virtual void OnDraw()
	{
	}
}
