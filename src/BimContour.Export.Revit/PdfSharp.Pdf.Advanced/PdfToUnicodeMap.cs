using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PdfSharp.Fonts;
using PdfSharp.Pdf.Filters;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfToUnicodeMap : PdfDictionary
{
	public sealed class Keys : PdfStream.Keys
	{
	}

	public CMapInfo CMapInfo { get; set; }

	public PdfToUnicodeMap(PdfDocument document)
		: base(document)
	{
	}

	public PdfToUnicodeMap(PdfDocument document, CMapInfo cmapInfo)
		: base(document)
	{
		CMapInfo = cmapInfo;
	}

	internal override void PrepareForSave()
	{
		base.PrepareForSave();
		string value = "/CIDInit /ProcSet findresource begin\n12 dict begin\nbegincmap\n/CIDSystemInfo << /Registry (Adobe)/Ordering (UCS)/Supplement 0>> def\n/CMapName /Adobe-Identity-UCS def /CMapType 2 def\n";
		string value2 = "endcmap CMapName currentdict /CMap defineresource pop end end";
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 65536;
		int num2 = -1;
		foreach (KeyValuePair<int, ushort> codePointsToGlyphIndex in CMapInfo.CodePointsToGlyphIndices)
		{
			int value3 = codePointsToGlyphIndex.Value;
			num = Math.Min(num, value3);
			num2 = Math.Max(num2, value3);
			dictionary[value3] = codePointsToGlyphIndex.Key;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.ASCII);
		streamWriter.Write(value);
		streamWriter.WriteLine("1 begincodespacerange");
		streamWriter.WriteLine(FormattableString.Invariant($"<{num:X4}><{num2:X4}>"));
		streamWriter.WriteLine("endcodespacerange");
		streamWriter.WriteLine(FormattableString.Invariant($"{dictionary.Count} beginbfrange"));
		int[] array = dictionary.Keys.ToArray();
		Array.Sort(array);
		foreach (int num3 in array)
		{
			int num4 = dictionary[num3];
			_ = num4 & 0xFFFF0000u;
			streamWriter.WriteLine(FormattableString.Invariant($"<{num3:X4}><{num3:X4}><{(uint)num4:X4}>"));
		}
		streamWriter.WriteLine("endbfrange");
		streamWriter.Write(value2);
		streamWriter.Close();
		byte[] array2 = memoryStream.ToArray();
		memoryStream.Close();
		if (Owner.Options.CompressContentStreams)
		{
			Elements.SetName("/Filter", "/FlateDecode");
			array2 = Filtering.FlateDecode.Encode(array2, _document.Options.FlateEncodeMode);
		}
		else
		{
			Elements.Remove("/Filter");
		}
		if (Stream == null)
		{
			CreateStream(array2);
			return;
		}
		Stream.Value = array2;
		Elements.SetInteger("/Length", Stream.Length);
	}
}
