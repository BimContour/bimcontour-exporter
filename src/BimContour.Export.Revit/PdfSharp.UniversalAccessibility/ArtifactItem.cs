namespace PdfSharp.UniversalAccessibility;

internal class ArtifactItem : MarkedContentItem
{
	public ArtifactItem()
		: base("/Artifact")
	{
	}

	public override void BeginItem()
	{
		base.BeginItem();
		StructureBuilder.Content.Write("/Artifact BMC\n");
	}

	public override void EndItem()
	{
		StructureBuilder.Content.Write("EMC\n");
		base.EndItem();
	}
}
