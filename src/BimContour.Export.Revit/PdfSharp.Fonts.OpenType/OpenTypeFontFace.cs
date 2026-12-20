using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Logging;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf;

namespace PdfSharp.Fonts.OpenType;

[DebuggerDisplay("{DebuggerDisplay}")]
internal sealed class OpenTypeFontFace
{
	internal struct OffsetTable
	{
		public uint Version;

		public int TableCount;

		public ushort SearchRange;

		public ushort EntrySelector;

		public ushort RangeShift;

		public void Write(OpenTypeFontWriter writer)
		{
			writer.WriteUInt(Version);
			writer.WriteShort(TableCount);
			writer.WriteUShort(SearchRange);
			writer.WriteUShort(EntrySelector);
			writer.WriteUShort(RangeShift);
		}
	}

	private readonly string _fullFaceName;

	private ulong _checkSum;

	private PdfFontEmbedding _fontEmbedding = (PdfFontEmbedding)(-1);

	private XFontSource? _fontSource;

	private FontTechnology? _fontTechnology;

	private OffsetTable _offsetTable;

	internal Dictionary<string, TableDirectoryEntry> TableDictionary = new Dictionary<string, TableDirectoryEntry>();

	internal CMapTable cmap;

	internal ControlValueTable cvt;

	internal FontProgram fpgm;

	internal MaximumProfileTable maxp;

	internal NameTable name;

	internal ControlValueProgram? prep;

	internal FontHeaderTable? head;

	internal HorizontalHeaderTable hhea;

	internal HorizontalMetricsTable hmtx;

	internal OS2Table os2;

	internal PostScriptTable post;

	internal GlyphDataTable glyf;

	internal IndexToLocationTable loca;

	internal GlyphSubstitutionTable gsub;

	internal VerticalHeaderTable? vhea;

	internal VerticalMetricsTable? vmtx;

	private static readonly int[] _entrySelectors = new int[31]
	{
		0, 0, 1, 1, 2, 2, 2, 2, 3, 3,
		3, 3, 3, 3, 3, 3, 4, 4, 4, 4,
		4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
		4
	};

	private int _pos;

	public string FullFaceName => _fullFaceName;

	public ulong CheckSum
	{
		get
		{
			if (_checkSum == 0L)
			{
				_checkSum = FontHelper.CalcChecksum(FontSource.Bytes);
			}
			return _checkSum;
		}
	}

	public XFontSource FontSource
	{
		get
		{
			return _fontSource ?? NRT.ThrowOnNull<XFontSource>();
		}
		private set
		{
			_fontSource = value ?? throw new InvalidOperationException("Font cannot be resolved.");
		}
	}

	public bool CanRead => _fontSource != null;

	public bool CanWrite => _fontSource == null;

	public int Position
	{
		get
		{
			return _pos;
		}
		set
		{
			_pos = value;
		}
	}

	internal string DebuggerDisplay => string.Format(CultureInfo.InvariantCulture, "OpenType font faces: {0}", _fullFaceName);

	private OpenTypeFontFace(OpenTypeFontFace fontFace)
	{
		_offsetTable = fontFace._offsetTable;
		_fullFaceName = fontFace._fullFaceName;
	}

	public OpenTypeFontFace(byte[] data, string faceName)
	{
		_fullFaceName = faceName;
		int length = data.Length;
		Array.Copy(data, FontSource.Bytes, length);
		Read();
	}

	public OpenTypeFontFace(XFontSource fontSource)
	{
		FontSource = fontSource;
		Read();
		_fullFaceName = name.FullFontName;
	}

	public static OpenTypeFontFace CetOrCreateFrom(XFontSource fontSource)
	{
		if (OpenTypeFontFaceCache.TryGetFontFace(fontSource.Key, out OpenTypeFontFace fontFace))
		{
			return fontFace;
		}
		return OpenTypeFontFaceCache.AddFontFace(fontSource.FontFace);
	}

	public void SetFontEmbedding(PdfFontEmbedding fontEmbedding)
	{
		if (_fontEmbedding == (PdfFontEmbedding)(-1))
		{
			_fontEmbedding = fontEmbedding;
		}
		else if (fontEmbedding != _fontEmbedding)
		{
			if (fontEmbedding == PdfFontEmbedding.TryComputeSubset)
			{
				PdfSharpLogHost.Logger.LogError("Font embedding option was already set to EmbedCompleteFontFile. Setting to TryComputeSubset is ignored.");
				return;
			}
			PdfSharpLogHost.Logger.LogError("Font embedding option was already set to TryComputeSubset. Now it is reset to EmbedCompleteFontFile.");
			_fontEmbedding = fontEmbedding;
		}
	}

	public void AddTable(OpenTypeFontTable fontTable)
	{
		if (!CanWrite)
		{
			throw new InvalidOperationException("Font image cannot be modified.");
		}
		if (fontTable == null)
		{
			throw new ArgumentNullException("fontTable");
		}
		if (fontTable._fontData == null)
		{
			fontTable._fontData = this;
		}
		else
		{
			fontTable = new IRefFontTable(this, fontTable);
		}
		TableDictionary[fontTable.DirectoryEntry.Tag] = fontTable.DirectoryEntry;
		string tag = fontTable.DirectoryEntry.Tag;
		if (tag == null)
		{
			return;
		}
		int length = tag.Length;
		if (length != 4)
		{
			return;
		}
		switch (tag[3])
		{
		case 'p':
			switch (tag)
			{
			case "cmap":
				cmap = fontTable as CMapTable;
				break;
			case "maxp":
				maxp = fontTable as MaximumProfileTable;
				_ = maxp;
				break;
			case "prep":
				prep = fontTable as ControlValueProgram;
				break;
			}
			break;
		case ' ':
			if (tag == "cvt ")
			{
				cvt = fontTable as ControlValueTable;
			}
			break;
		case 'm':
			if (tag == "fpgm")
			{
				fpgm = fontTable as FontProgram;
			}
			break;
		case 'e':
			if (tag == "name")
			{
				name = (fontTable as NameTable) ?? NRT.ThrowOnNull<NameTable>();
			}
			break;
		case 'd':
			if (tag == "head")
			{
				head = fontTable as FontHeaderTable;
			}
			break;
		case 'a':
			if (!(tag == "hhea"))
			{
				if (tag == "loca")
				{
					loca = (fontTable as IndexToLocationTable) ?? NRT.ThrowOnNull<IndexToLocationTable>();
				}
			}
			else
			{
				hhea = fontTable as HorizontalHeaderTable;
			}
			break;
		case 'x':
			if (tag == "hmtx")
			{
				hmtx = fontTable as HorizontalMetricsTable;
			}
			break;
		case '2':
			if (tag == "OS/2")
			{
				os2 = (fontTable as OS2Table) ?? NRT.ThrowOnNull<OS2Table>();
			}
			break;
		case 't':
			if (tag == "post")
			{
				post = (fontTable as PostScriptTable) ?? NRT.ThrowOnNull<PostScriptTable>();
			}
			break;
		case 'f':
			if (tag == "glyf")
			{
				glyf = (fontTable as GlyphDataTable) ?? NRT.ThrowOnNull<GlyphDataTable>();
			}
			break;
		case 'B':
			if (tag == "GSUB")
			{
				gsub = (fontTable as GlyphSubstitutionTable) ?? NRT.ThrowOnNull<GlyphSubstitutionTable>();
			}
			break;
		}
	}

	internal void Read()
	{
		try
		{
			uint num = ReadULong();
			if (num == 1953784678)
			{
				_fontTechnology = FontTechnology.TrueTypeCollection;
				throw new InvalidOperationException("TrueType collection fonts are not yet supported by PDFsharp.");
			}
			_offsetTable.Version = num;
			_offsetTable.TableCount = ReadUShort();
			_offsetTable.SearchRange = ReadUShort();
			_offsetTable.EntrySelector = ReadUShort();
			_offsetTable.RangeShift = ReadUShort();
			if (_offsetTable.Version == 1330926671)
			{
				_fontTechnology = FontTechnology.PostscriptOutlines;
			}
			else
			{
				_fontTechnology = FontTechnology.TrueTypeOutlines;
			}
			for (int i = 0; i < _offsetTable.TableCount; i++)
			{
				TableDirectoryEntry tableDirectoryEntry = TableDirectoryEntry.ReadFrom(this);
				TableDictionary.Add(tableDirectoryEntry.Tag, tableDirectoryEntry);
			}
			if (Seek("cmap") != -1)
			{
				cmap = new CMapTable(this);
			}
			if (Seek("cvt ") != -1)
			{
				cvt = new ControlValueTable(this);
			}
			if (Seek("fpgm") != -1)
			{
				fpgm = new FontProgram(this);
			}
			if (Seek("maxp") != -1)
			{
				maxp = new MaximumProfileTable(this);
			}
			if (Seek("name") != -1)
			{
				name = new NameTable(this);
			}
			if (Seek("head") != -1)
			{
				head = new FontHeaderTable(this);
			}
			if (Seek("hhea") != -1)
			{
				hhea = new HorizontalHeaderTable(this);
			}
			if (Seek("hmtx") != -1)
			{
				hmtx = new HorizontalMetricsTable(this);
			}
			if (Seek("OS/2") != -1)
			{
				os2 = new OS2Table(this);
			}
			if (Seek("post") != -1)
			{
				post = new PostScriptTable(this);
			}
			if (Seek("glyf") != -1)
			{
				glyf = new GlyphDataTable(this);
			}
			if (Seek("loca") != -1)
			{
				loca = new IndexToLocationTable(this);
			}
			if (Seek("GSUB") != -1)
			{
				gsub = new GlyphSubstitutionTable(this);
			}
			if (Seek("prep") != -1)
			{
				prep = new ControlValueProgram(this);
			}
		}
		catch (Exception ex)
		{
			PdfSharpLogHost.FontManagementLogger.LogCritical("Error while reading OpenType font face: " + ex.Message);
			throw;
		}
	}

	public OpenTypeFontFace CreateFontSubset(Dictionary<ushort, object?> glyphs, bool cidFont)
	{
		if (_fontEmbedding == PdfFontEmbedding.EmbedCompleteFontFile || loca == null)
		{
			return this;
		}
		OpenTypeFontFace openTypeFontFace = new OpenTypeFontFace(this);
		IndexToLocationTable indexToLocationTable = new IndexToLocationTable();
		indexToLocationTable.ShortIndex = loca.ShortIndex;
		GlyphDataTable glyphDataTable = new GlyphDataTable();
		if (!cidFont)
		{
			openTypeFontFace.AddTable(cmap);
		}
		if (cvt != null)
		{
			openTypeFontFace.AddTable(cvt);
		}
		if (fpgm != null)
		{
			openTypeFontFace.AddTable(fpgm);
		}
		openTypeFontFace.AddTable(glyphDataTable);
		openTypeFontFace.AddTable(head);
		openTypeFontFace.AddTable(hhea);
		openTypeFontFace.AddTable(hmtx);
		openTypeFontFace.AddTable(indexToLocationTable);
		if (maxp != null)
		{
			openTypeFontFace.AddTable(maxp);
		}
		if (prep != null)
		{
			openTypeFontFace.AddTable(prep);
		}
		glyf.CompleteGlyphClosure(glyphs);
		int count = glyphs.Count;
		ushort[] array = new ushort[count];
		glyphs.Keys.CopyTo(array, 0);
		Array.Sort(array);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			num += glyf.GetGlyphSize(array[i]);
		}
		glyphDataTable.DirectoryEntry.Length = num;
		int numGlyphs = maxp.numGlyphs;
		indexToLocationTable.LocaTable = new int[numGlyphs + 1];
		glyphDataTable.GlyphTable = new byte[glyphDataTable.DirectoryEntry.PaddedLength];
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < numGlyphs; j++)
		{
			indexToLocationTable.LocaTable[j] = num2;
			if (num3 < count && array[num3] == j)
			{
				num3++;
				byte[] glyphData = glyf.GetGlyphData(j);
				int num4 = glyphData.Length;
				if (num4 > 0)
				{
					Buffer.BlockCopy(glyphData, 0, glyphDataTable.GlyphTable, num2, num4);
					num2 += num4;
				}
			}
		}
		indexToLocationTable.LocaTable[numGlyphs] = num2;
		openTypeFontFace.Compile();
		return openTypeFontFace;
	}

	private void Compile()
	{
		MemoryStream memoryStream = new MemoryStream();
		OpenTypeFontWriter openTypeFontWriter = new OpenTypeFontWriter(memoryStream);
		int count = TableDictionary.Count;
		int num = _entrySelectors[count];
		_offsetTable.Version = 65536u;
		_offsetTable.TableCount = count;
		_offsetTable.SearchRange = (ushort)((1 << num) * 16);
		_offsetTable.EntrySelector = (ushort)num;
		_offsetTable.RangeShift = (ushort)((count - (1 << num)) * 16);
		_offsetTable.Write(openTypeFontWriter);
		string[] array = new string[count];
		TableDictionary.Keys.CopyTo(array, 0);
		Array.Sort(array, StringComparer.Ordinal);
		int num2 = 12 + 16 * count;
		for (int i = 0; i < count; i++)
		{
			TableDirectoryEntry tableDirectoryEntry = TableDictionary[array[i]];
			tableDirectoryEntry.FontTable.PrepareForCompilation();
			tableDirectoryEntry.Offset = num2;
			openTypeFontWriter.Position = num2;
			tableDirectoryEntry.FontTable.Write(openTypeFontWriter);
			num2 = openTypeFontWriter.Position;
			openTypeFontWriter.Position = 12 + 16 * i;
			tableDirectoryEntry.Write(openTypeFontWriter);
		}
		openTypeFontWriter.Stream.Flush();
		_ = openTypeFontWriter.Stream.Length;
		FontSource = XFontSource.CreateCompiledFont(memoryStream.ToArray());
	}

	public int Seek(string tag)
	{
		if (TableDictionary.TryGetValue(tag, out TableDirectoryEntry value))
		{
			_pos = value.Offset;
			return _pos;
		}
		return -1;
	}

	public int SeekOffset(int offset)
	{
		return _pos += offset;
	}

	public byte ReadByte()
	{
		return FontSource.Bytes[_pos++];
	}

	public short ReadShort()
	{
		return (short)((FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++]);
	}

	public ushort ReadUShort()
	{
		return (ushort)((FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++]);
	}

	public int ReadLong()
	{
		return (FontSource.Bytes[_pos++] << 24) | (FontSource.Bytes[_pos++] << 16) | (FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++];
	}

	public uint ReadULong()
	{
		return (uint)((FontSource.Bytes[_pos++] << 24) | (FontSource.Bytes[_pos++] << 16) | (FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++]);
	}

	public int ReadFixed()
	{
		return (FontSource.Bytes[_pos++] << 24) | (FontSource.Bytes[_pos++] << 16) | (FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++];
	}

	public short ReadFWord()
	{
		return (short)((FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++]);
	}

	public ushort ReadUFWord()
	{
		return (ushort)((FontSource.Bytes[_pos++] << 8) | FontSource.Bytes[_pos++]);
	}

	public long ReadLongDate()
	{
		int pos = _pos;
		_pos += 8;
		byte[] bytes = FontSource.Bytes;
		return (long)(((ulong)bytes[pos] << 56) | ((ulong)bytes[pos + 1] << 48) | ((ulong)bytes[pos + 2] << 40) | ((ulong)bytes[pos + 3] << 32) | ((ulong)bytes[pos + 4] << 24) | ((ulong)bytes[pos + 5] << 16) | ((ulong)bytes[pos + 6] << 8) | bytes[pos + 7]);
	}

	public string ReadString(int size)
	{
		char[] array = new char[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = (char)FontSource.Bytes[_pos++];
		}
		return new string(array);
	}

	public byte[] ReadBytes(int size)
	{
		byte[] array = new byte[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = FontSource.Bytes[_pos++];
		}
		return array;
	}

	public void Read(byte[] buffer)
	{
		Read(buffer, 0, buffer.Length);
	}

	public void Read(byte[] buffer, int offset, int length)
	{
		Buffer.BlockCopy(FontSource.Bytes, _pos, buffer, offset, length);
		_pos += length;
	}

	public string ReadTag()
	{
		return ReadString(4);
	}
}
