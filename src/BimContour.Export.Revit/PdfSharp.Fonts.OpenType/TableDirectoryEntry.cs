namespace PdfSharp.Fonts.OpenType;

internal class TableDirectoryEntry
{
	public string Tag;

	public uint CheckSum;

	public int Offset;

	public int Length;

	public OpenTypeFontTable FontTable;

	public int PaddedLength => (Length + 3) & -4;

	public TableDirectoryEntry()
	{
	}

	public TableDirectoryEntry(string tag)
	{
		Tag = tag;
	}

	public static TableDirectoryEntry ReadFrom(OpenTypeFontFace fontData)
	{
		return new TableDirectoryEntry
		{
			Tag = fontData.ReadTag(),
			CheckSum = fontData.ReadULong(),
			Offset = fontData.ReadLong(),
			Length = (int)fontData.ReadULong()
		};
	}

	public void Read(OpenTypeFontFace fontData)
	{
		Tag = fontData.ReadTag();
		CheckSum = fontData.ReadULong();
		Offset = fontData.ReadLong();
		Length = (int)fontData.ReadULong();
	}

	public void Write(OpenTypeFontWriter writer)
	{
		writer.WriteTag(Tag);
		writer.WriteUInt(CheckSum);
		writer.WriteInt(Offset);
		writer.WriteUInt((uint)Length);
	}
}
