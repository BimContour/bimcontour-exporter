using System;
using System.Collections.Generic;
using PdfSharp.Internal;

namespace PdfSharp.Fonts.OpenType;

internal class GlyphDataTable : OpenTypeFontTable
{
	public const string Tag = "glyf";

	internal byte[] GlyphTable;

	private const int ARG_1_AND_2_ARE_WORDS = 1;

	private const int WE_HAVE_A_SCALE = 8;

	private const int MORE_COMPONENTS = 32;

	private const int WE_HAVE_AN_X_AND_Y_SCALE = 64;

	private const int WE_HAVE_A_TWO_BY_TWO = 128;

	public GlyphDataTable()
		: base(null, "glyf")
	{
		DirectoryEntry.Tag = "glyf";
	}

	public GlyphDataTable(OpenTypeFontFace fontData)
		: base(fontData, "glyf")
	{
		DirectoryEntry.Tag = "glyf";
		Read();
	}

	public void Read()
	{
	}

	public byte[] GetGlyphData(int glyph)
	{
		int offset = GetOffset(glyph);
		int num = GetOffset(glyph + 1) - offset;
		byte[] array = new byte[num];
		Buffer.BlockCopy(_fontData.FontSource.Bytes, offset, array, 0, num);
		return array;
	}

	public int GetGlyphSize(int glyph)
	{
		return GetOffset(glyph + 1) - GetOffset(glyph);
	}

	public int GetOffset(int glyph)
	{
		return DirectoryEntry.Offset + _fontData.loca.LocaTable[glyph];
	}

	public void CompleteGlyphClosure(Dictionary<ushort, object?> glyphs)
	{
		int count = glyphs.Count;
		ushort[] array = new ushort[glyphs.Count];
		glyphs.Keys.CopyTo(array, 0);
		if (!glyphs.ContainsKey(0))
		{
			glyphs.Add(0, null);
		}
		try
		{
			Lock.EnterFontFactory();
			for (int i = 0; i < count; i++)
			{
				AddCompositeGlyphs(glyphs, array[i]);
			}
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	private void AddCompositeGlyphs(Dictionary<ushort, object?> glyphs, int glyph)
	{
		int offset = GetOffset(glyph);
		if (offset == GetOffset(glyph + 1))
		{
			return;
		}
		_fontData.Position = offset;
		if (_fontData.ReadShort() >= 0)
		{
			return;
		}
		_fontData.SeekOffset(8);
		while (true)
		{
			int num = _fontData.ReadUFWord();
			ushort key = _fontData.ReadUFWord();
			if (!glyphs.ContainsKey(key))
			{
				glyphs.Add(key, null);
			}
			if ((num & 0x20) == 0)
			{
				break;
			}
			int num2 = (((num & 1) == 0) ? 2 : 4);
			if ((num & 8) != 0)
			{
				num2 += 2;
			}
			else if ((num & 0x40) != 0)
			{
				num2 += 4;
			}
			if ((num & 0x80) != 0)
			{
				num2 += 8;
			}
			_fontData.SeekOffset(num2);
		}
	}

	public override void PrepareForCompilation()
	{
		base.PrepareForCompilation();
		if (DirectoryEntry.Length == 0)
		{
			DirectoryEntry.Length = GlyphTable.Length;
		}
		DirectoryEntry.CheckSum = OpenTypeFontTable.CalcChecksum(GlyphTable);
	}

	public override void Write(OpenTypeFontWriter writer)
	{
		writer.Write(GlyphTable, 0, DirectoryEntry.PaddedLength);
	}
}
