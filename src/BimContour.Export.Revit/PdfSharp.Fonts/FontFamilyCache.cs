using System;
using System.Collections.Generic;
using System.Text;
using PdfSharp.Internal;

namespace PdfSharp.Fonts;

internal static class FontFamilyCache
{
	public static FontFamilyInternal? GetFamilyByName(string familyName)
	{
		try
		{
			Lock.EnterFontFactory();
			Globals.Global.Fonts.FontFamiliesByName.TryGetValue(familyName, out FontFamilyInternal value);
			return value;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static FontFamilyInternal CacheOrGetFontFamily(FontFamilyInternal fontFamily)
	{
		try
		{
			Lock.EnterFontFactory();
			if (Globals.Global.Fonts.FontFamiliesByName.TryGetValue(fontFamily.Name, out FontFamilyInternal value))
			{
				return value;
			}
			Globals.Global.Fonts.FontFamiliesByName.Add(fontFamily.Name, fontFamily);
			return fontFamily;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.FontFamiliesByName.Clear();
	}

	internal static string GetCacheState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("====================\n");
		stringBuilder.Append("Font families by name\n");
		Dictionary<string, FontFamilyInternal>.KeyCollection keys = Globals.Global.Fonts.FontFamiliesByName.Keys;
		string[] array = new string[keys.Count];
		keys.CopyTo(array, 0);
		Array.Sort(array, StringComparer.OrdinalIgnoreCase);
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", text, Globals.Global.Fonts.FontFamiliesByName[text].DebuggerDisplay);
		}
		stringBuilder.Append("\n");
		return stringBuilder.ToString();
	}
}
