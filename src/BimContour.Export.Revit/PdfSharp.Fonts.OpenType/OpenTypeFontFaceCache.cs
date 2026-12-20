using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using PdfSharp.Internal;

namespace PdfSharp.Fonts.OpenType;

[DebuggerDisplay("{DebuggerDisplay}")]
internal static class OpenTypeFontFaceCache
{
	private static string DebuggerDisplay => string.Format(CultureInfo.InvariantCulture, "Font faces: {0}", Globals.Global.Fonts.FontFaceCache.Count);

	public static bool TryGetFontFace(string key, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out OpenTypeFontFace fontFace)
	{
		try
		{
			Lock.EnterFontFactory();
			return Globals.Global.Fonts.FontFaceCache.TryGetValue(key, out fontFace);
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static bool TryGetFontFace(ulong checkSum, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out OpenTypeFontFace fontFace)
	{
		try
		{
			Lock.EnterFontFactory();
			return Globals.Global.Fonts.FontFacesByCheckSum.TryGetValue(checkSum, out fontFace);
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static OpenTypeFontFace AddFontFace(OpenTypeFontFace fontFace)
	{
		try
		{
			Lock.EnterFontFactory();
			if (TryGetFontFace(fontFace.FullFaceName, out OpenTypeFontFace fontFace2))
			{
				if (fontFace2.CheckSum != fontFace.CheckSum)
				{
					throw new InvalidOperationException("OpenTypeFontFace with same signature but different bytes.");
				}
				return fontFace2;
			}
			Globals.Global.Fonts.FontFaceCache.Add(fontFace.FullFaceName, fontFace);
			Globals.Global.Fonts.FontFacesByCheckSum.Add(fontFace.CheckSum, fontFace);
			return fontFace;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.FontFaceCache.Clear();
		Globals.Global.Fonts.FontFacesByCheckSum.Clear();
	}

	internal static string GetCacheState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("====================\n");
		stringBuilder.Append("OpenType font faces by name\n");
		Dictionary<string, OpenTypeFontFace>.KeyCollection keys = Globals.Global.Fonts.FontFaceCache.Keys;
		string[] array = new string[keys.Count];
		keys.CopyTo(array, 0);
		Array.Sort(array, StringComparer.OrdinalIgnoreCase);
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", text, Globals.Global.Fonts.FontFaceCache[text].DebuggerDisplay);
		}
		stringBuilder.Append("\n");
		return stringBuilder.ToString();
	}
}
