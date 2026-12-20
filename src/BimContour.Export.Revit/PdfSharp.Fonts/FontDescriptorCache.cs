using System;
using System.Collections.Generic;
using PdfSharp.Drawing;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Internal;

namespace PdfSharp.Fonts;

internal static class FontDescriptorCache
{
	public static FontDescriptor GetOrCreateDescriptorFor(XFont font)
	{
		if (font == null)
		{
			throw new ArgumentNullException("font");
		}
		font.GlyphTypeface.CheckVersion();
		string key = font.GlyphTypeface.Key;
		try
		{
			Dictionary<string, FontDescriptor> fontDescriptorCache = Globals.Global.Fonts.FontDescriptorCache;
			Lock.EnterFontFactory();
			if (fontDescriptorCache.TryGetValue(key, out var value))
			{
				return value;
			}
			value = new OpenTypeDescriptor(key, font);
			fontDescriptorCache.Add(key, value);
			return value;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static FontDescriptor GetOrCreateDescriptorFor(XGlyphTypeface glyphTypeface)
	{
		glyphTypeface.CheckVersion();
		string key = glyphTypeface.Key;
		try
		{
			Dictionary<string, FontDescriptor> fontDescriptorCache = Globals.Global.Fonts.FontDescriptorCache;
			Lock.EnterFontFactory();
			if (fontDescriptorCache.TryGetValue(key, out var value))
			{
				return value;
			}
			value = new OpenTypeDescriptor(key, glyphTypeface);
			fontDescriptorCache.Add(key, value);
			return value;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static FontDescriptor GetOrCreateDescriptor(string fontFamilyName, XFontStyleEx style)
	{
		if (string.IsNullOrEmpty(fontFamilyName))
		{
			throw new ArgumentNullException("fontFamilyName");
		}
		string key = FontDescriptor.ComputeFdKey(fontFamilyName, style);
		try
		{
			Dictionary<string, FontDescriptor> fontDescriptorCache = Globals.Global.Fonts.FontDescriptorCache;
			Lock.EnterFontFactory();
			if (!fontDescriptorCache.TryGetValue(key, out var value))
			{
				value = GetOrCreateDescriptorFor(new XFont(fontFamilyName, 10.0, style));
				if (!fontDescriptorCache.ContainsKey(key))
				{
					fontDescriptorCache.Add(key, value);
				}
			}
			return value;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.FontDescriptorCache.Clear();
	}
}
