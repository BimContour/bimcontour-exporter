using System;

namespace PdfSharp.Fonts.OpenType;

internal class CMapTable : OpenTypeFontTable
{
	public const string Tag = "cmap";

	public ushort version;

	public ushort numTables;

	public bool symbol;

	public CMap4 cmap4;

	public CMap12 cmap12;

	public CMapTable(OpenTypeFontFace fontData)
		: base(fontData, "cmap")
	{
		Read();
	}

	internal void Read()
	{
		try
		{
			int position = _fontData.Position;
			version = _fontData.ReadUShort();
			numTables = _fontData.ReadUShort();
			bool flag = false;
			for (int i = 0; i < numTables; i++)
			{
				ushort num = _fontData.ReadUShort();
				WinEncodingId winEncodingId = (WinEncodingId)_fontData.ReadUShort();
				int num2 = _fontData.ReadLong();
				int position2 = _fontData.Position;
				bool flag2 = num == 3;
				if (flag2)
				{
					bool flag3 = (((uint)winEncodingId <= 1u || winEncodingId == WinEncodingId.UnicodeUSC_4) ? true : false);
					flag2 = flag3;
				}
				if (flag2)
				{
					symbol = winEncodingId == WinEncodingId.Symbol;
					_fontData.Position = position + num2;
					ushort num3 = _fontData.ReadUShort();
					_fontData.Position = position + num2;
					switch (num3)
					{
					case 4:
						cmap4 = new CMap4(_fontData, winEncodingId);
						break;
					case 12:
						cmap12 = new CMap12(_fontData, winEncodingId);
						break;
					}
					_fontData.Position = position2;
					flag = true;
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException("Font has no usable platform or encoding ID. It cannot be used with PDFsharp.");
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException(PSSR.ErrorReadingFontData, innerException);
		}
	}
}
