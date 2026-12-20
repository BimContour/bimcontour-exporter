namespace PdfSharp.Pdf.Structure;

internal sealed class PdfStructureTreeRoot : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "StructTreeRoot")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.ArrayOrDictionary | KeyType.Optional)]
		public const string K = "/K";

		[KeyInfo(KeyType.Optional)]
		public const string IDTree = "/IDTree";

		[KeyInfo(KeyType.NumberTree | KeyType.Optional)]
		public const string ParentTree = "/ParentTree";

		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string ParentTreeNextKey = "/ParentTreeNextKey";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string RoleMap = "/RoleMap";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string ClassMap = "/ClassMap";
	}

	public PdfStructureTreeRoot()
	{
		Elements.SetName("/Type", "/StructTreeRoot");
	}

	public PdfStructureTreeRoot(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/StructTreeRoot");
	}

	internal override void PrepareForSave()
	{
		foreach (PdfDictionary kid in PdfStructureElement.GetKids(Elements))
		{
			kid.PrepareForSave();
		}
	}
}
