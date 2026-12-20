using System;
using System.Text;

namespace PdfSharp.Fonts.OpenType;

internal class NameTable : OpenTypeFontTable
{
	private class NameRecord
	{
		public ushort platformID;

		public ushort encodingID;

		public ushort languageID;

		public ushort nameID;

		public ushort length;

		public ushort offset;
	}

	public const string Tag = "name";

	public string Name = "";

	public string Style = "";

	public string FullFontName = "";

	public ushort format;

	public ushort count;

	public ushort stringOffset;

	private byte[] bytes;

	public NameTable(OpenTypeFontFace fontData)
		: base(fontData, "name")
	{
		Read();
	}

	public void Read()
	{
		try
		{
			if (_fontData.Position != DirectoryEntry.Offset)
			{
				throw new InvalidOperationException("_fontData!.Position != DirectoryEntry.Offset");
			}
			_fontData.Position = DirectoryEntry.Offset;
			bytes = new byte[DirectoryEntry.PaddedLength];
			Buffer.BlockCopy(_fontData.FontSource.Bytes, DirectoryEntry.Offset, bytes, 0, DirectoryEntry.Length);
			format = _fontData.ReadUShort();
			count = _fontData.ReadUShort();
			stringOffset = _fontData.ReadUShort();
			for (int i = 0; i < count; i++)
			{
				NameRecord nameRecord = ReadNameRecord();
				byte[] array = new byte[nameRecord.length];
				Buffer.BlockCopy(_fontData.FontSource.Bytes, DirectoryEntry.Offset + stringOffset + nameRecord.offset, array, 0, nameRecord.length);
				ushort platformID = nameRecord.platformID;
				if ((platformID == 0 || platformID == 3) ? true : false)
				{
					if (nameRecord.nameID == 1 && nameRecord.languageID == 1033 && string.IsNullOrEmpty(Name))
					{
						Name = Encoding.BigEndianUnicode.GetString(array, 0, array.Length);
					}
					if (nameRecord.nameID == 2 && nameRecord.languageID == 1033 && string.IsNullOrEmpty(Style))
					{
						Style = Encoding.BigEndianUnicode.GetString(array, 0, array.Length);
					}
					if (nameRecord.nameID == 4 && nameRecord.languageID == 1033 && string.IsNullOrEmpty(FullFontName))
					{
						FullFontName = Encoding.BigEndianUnicode.GetString(array, 0, array.Length);
					}
				}
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException(PSSR.ErrorReadingFontData, innerException);
		}
	}

	private NameRecord ReadNameRecord()
	{
		return new NameRecord
		{
			platformID = _fontData.ReadUShort(),
			encodingID = _fontData.ReadUShort(),
			languageID = _fontData.ReadUShort(),
			nameID = _fontData.ReadUShort(),
			length = _fontData.ReadUShort(),
			offset = _fontData.ReadUShort()
		};
	}
}
