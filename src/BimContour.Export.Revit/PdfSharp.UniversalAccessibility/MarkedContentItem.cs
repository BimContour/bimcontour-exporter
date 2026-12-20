namespace PdfSharp.UniversalAccessibility;

internal class MarkedContentItem : StructureItem
{
	public string Tag;

	public bool InTextMode;

	public MarkedContentItem(string tag)
	{
		Tag = tag;
	}

	public override void BeginItem()
	{
		InTextMode = StructureBuilder.UaManager.IsInTextMode();
	}

	public override void EndItem()
	{
		if (InTextMode != StructureBuilder.UaManager.IsInTextMode())
		{
			if (InTextMode)
			{
				StructureBuilder.UaManager.BeginTextMode();
			}
			else
			{
				StructureBuilder.UaManager.BeginGraphicMode();
			}
		}
	}
}
