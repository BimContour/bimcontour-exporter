namespace PdfSharp.UniversalAccessibility;

internal class MarkedContentItemWithId : MarkedContentItem
{
	public StructureElementItem StructureElementItem;

	public int Mcid;

	public MarkedContentItemWithId(StructureElementItem item, string tag, int mcid)
		: base(tag)
	{
		StructureElementItem = item;
		Mcid = mcid;
	}

	public override void BeginItem()
	{
		base.BeginItem();
		StructureBuilder.Content.Write($"{Tag}<</MCID {Mcid}>>BDC\n");
	}

	public override void EndItem()
	{
		StructureBuilder.Content.Write("EMC\n");
		base.EndItem();
	}
}
