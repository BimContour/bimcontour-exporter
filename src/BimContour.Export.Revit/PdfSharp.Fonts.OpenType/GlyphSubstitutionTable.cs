namespace PdfSharp.Fonts.OpenType;

internal class GlyphSubstitutionTable : OpenTypeFontTable
{
	public const string Tag = "GSUB";

	public GlyphSubstitutionTable(OpenTypeFontFace fontData)
		: base(fontData, "GSUB")
	{
		DirectoryEntry.Tag = "GSUB";
		DirectoryEntry = fontData.TableDictionary["GSUB"];
		Read();
	}

	public void Read()
	{
	}
}
