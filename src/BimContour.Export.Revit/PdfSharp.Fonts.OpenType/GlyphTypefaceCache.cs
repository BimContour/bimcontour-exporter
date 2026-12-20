using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Internal;

namespace PdfSharp.Fonts.OpenType;

internal static class GlyphTypefaceCache
{
	public static bool TryGetGlyphTypeface(string key, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out XGlyphTypeface glyphTypeface)
	{
		try
		{
			Lock.EnterFontFactory();
			return Globals.Global.Fonts.GlyphTypefacesByKey.TryGetValue(key, out glyphTypeface);
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static void AddGlyphTypeface(XGlyphTypeface glyphTypeface)
	{
		try
		{
			Lock.EnterFontFactory();
			Globals.Global.Fonts.GlyphTypefacesByKey.Add(glyphTypeface.Key, glyphTypeface);
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.GlyphTypefacesByKey.Clear();
	}

	internal static string GetCacheState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("====================\n");
		stringBuilder.Append("Glyph typefaces by name\n");
		Dictionary<string, XGlyphTypeface>.KeyCollection keys = Globals.Global.Fonts.GlyphTypefacesByKey.Keys;
		string[] array = new string[keys.Count];
		keys.CopyTo(array, 0);
		Array.Sort(array, StringComparer.OrdinalIgnoreCase);
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", text, Globals.Global.Fonts.GlyphTypefacesByKey[text].DebuggerDisplay);
		}
		stringBuilder.Append("\n");
		return stringBuilder.ToString();
	}
}
