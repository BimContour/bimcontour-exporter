using System;
using System.Collections.Generic;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Fonts;

internal class CMapInfo
{
	private readonly OpenTypeDescriptor _descriptor;

	public int MinCodePoint = int.MaxValue;

	public int MaxCodePoint = int.MinValue;

	public Dictionary<int, ushort> CodePointsToGlyphIndices = new Dictionary<int, ushort>();

	public Dictionary<ushort, object?> GlyphIndices = new Dictionary<ushort, object>();

	public int[] Chars
	{
		get
		{
			int[] array = new int[CodePointsToGlyphIndices.Count];
			CodePointsToGlyphIndices.Keys.CopyTo(array, 0);
			Array.Sort(array);
			return array;
		}
	}

	public CMapInfo(OpenTypeDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public void AddChars(CodePointGlyphIndexPair[] codePoints)
	{
		int num = codePoints.Length;
		for (int i = 0; i < num; i++)
		{
			CodePointGlyphIndexPair codePointGlyphIndexPair = codePoints[i];
			if (codePointGlyphIndexPair.GlyphIndex != 0 && !CodePointsToGlyphIndices.ContainsKey(codePointGlyphIndexPair.CodePoint))
			{
				CodePointsToGlyphIndices.Add(codePointGlyphIndexPair.CodePoint, codePointGlyphIndexPair.GlyphIndex);
				GlyphIndices[codePointGlyphIndexPair.GlyphIndex] = null;
				MinCodePoint = Math.Min(MinCodePoint, codePointGlyphIndexPair.CodePoint);
				MaxCodePoint = Math.Max(MaxCodePoint, codePointGlyphIndexPair.CodePoint);
			}
		}
	}

	internal bool Contains(char ch)
	{
		return CodePointsToGlyphIndices.ContainsKey(ch);
	}

	public ushort[] GetGlyphIndices()
	{
		ushort[] array = new ushort[GlyphIndices.Count];
		GlyphIndices.Keys.CopyTo(array, 0);
		Array.Sort(array);
		return array;
	}
}
