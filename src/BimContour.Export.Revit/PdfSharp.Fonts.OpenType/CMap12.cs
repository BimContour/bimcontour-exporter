using System;

namespace PdfSharp.Fonts.OpenType;

internal class CMap12 : OpenTypeFontTable
{
	internal struct SequentialMapGroup
	{
		public uint startCharCode;

		public uint endCharCode;

		public uint startGlyphIndex;
	}

	public WinEncodingId encodingId;

	public ushort format;

	public uint length;

	public uint language;

	public uint numGroups;

	public SequentialMapGroup[] groups;

	public CMap12(OpenTypeFontFace fontData, WinEncodingId encodingId)
		: base(fontData, "----")
	{
		this.encodingId = encodingId;
		Read();
	}

	internal void Read()
	{
		try
		{
			format = _fontData.ReadUShort();
			_fontData.ReadUShort();
			length = _fontData.ReadULong();
			language = _fontData.ReadULong();
			numGroups = _fontData.ReadULong();
			groups = new SequentialMapGroup[numGroups];
			for (int i = 0; i < groups.Length; i++)
			{
				ref SequentialMapGroup reference = ref groups[i];
				reference.startCharCode = _fontData.ReadULong();
				reference.endCharCode = _fontData.ReadULong();
				reference.startGlyphIndex = _fontData.ReadULong();
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException(PSSR.ErrorReadingFontData, innerException);
		}
	}
}
