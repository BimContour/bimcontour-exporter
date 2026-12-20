using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Internal;
using PdfSharp.Logging;

namespace PdfSharp.Fonts;

internal static class FontFactory
{
	private static bool _fallbackFontResolverInvoked;

	public static bool HasFontSources => Globals.Global.Fonts.FontSourcesByName.Count > 0;

	public static FontResolverInfo? ResolveTypeface(string familyName, FontResolvingOptions fontResolvingOptions, string typefaceKey, bool useFallbackFontResolver)
	{
		if (string.IsNullOrEmpty(typefaceKey))
		{
			typefaceKey = XGlyphTypeface.ComputeGtfKey(familyName, fontResolvingOptions);
		}
		try
		{
			Dictionary<string, FontResolverInfo> fontResolverInfosByName = Globals.Global.Fonts.FontResolverInfosByName;
			_ = Globals.Global.Fonts.FontSourcesByName;
			Lock.EnterFontFactory();
			if (fontResolverInfosByName.TryGetValue(typefaceKey, out FontResolverInfo value))
			{
				return value;
			}
			IFontResolver fontResolver;
			if (useFallbackFontResolver)
			{
				fontResolver = GlobalFontSettings.FallbackFontResolver;
				if (fontResolver != null)
				{
					_fallbackFontResolverInvoked = true;
				}
			}
			else
			{
				fontResolver = GlobalFontSettings.FontResolver;
			}
			if (fontResolver != null)
			{
				value = fontResolver.ResolveTypeface(familyName, fontResolvingOptions.IsBold, fontResolvingOptions.IsItalic);
				if (value != null && !(value is PlatformFontResolverInfo))
				{
					RegisterResolverResult(fontResolver, familyName, fontResolvingOptions, value, typefaceKey);
				}
			}
			else if (!useFallbackFontResolver)
			{
				value = PlatformFontResolver.ResolveTypeface(familyName, fontResolvingOptions, typefaceKey);
			}
			return value;
		}
		finally
		{
			_fallbackFontResolverInvoked = false;
			Lock.ExitFontFactory();
		}
	}

	internal static void RegisterResolverResult(IFontResolver fontResolver, string familyName, FontResolvingOptions fontResolvingOptions, FontResolverInfo fontResolverInfo, string typefaceKey)
	{
		try
		{
			Dictionary<string, FontResolverInfo> fontResolverInfosByName = Globals.Global.Fonts.FontResolverInfosByName;
			Dictionary<string, XFontSource> fontSourcesByName = Globals.Global.Fonts.FontSourcesByName;
			Lock.EnterFontFactory();
			if (fontResolvingOptions.OverrideStyleSimulations)
			{
				fontResolverInfo.MustSimulateBold = fontResolvingOptions.MustSimulateBold;
				fontResolverInfo.MustSimulateItalic = fontResolvingOptions.MustSimulateItalic;
			}
			string key = fontResolverInfo.Key;
			if (fontResolverInfosByName.TryGetValue(key, out var value))
			{
				fontResolverInfo = value;
				fontResolverInfosByName.Add(typefaceKey, fontResolverInfo);
				return;
			}
			fontResolverInfosByName.Add(typefaceKey, fontResolverInfo);
			fontResolverInfosByName.Add(key, fontResolverInfo);
			if (!fontSourcesByName.TryGetValue(fontResolverInfo.FaceName, out var _))
			{
				byte[] font = fontResolver.GetFont(fontResolverInfo.FaceName);
				if (font == null || font.Length == 0)
				{
					string message = "The custom font resolver '" + fontResolver.GetType().FullName + "' resolved for typeface '" + familyName + (fontResolvingOptions.IsItalic ? " italic" : "") + (fontResolvingOptions.IsBold ? " bold" : "") + "' the face name '" + fontResolverInfo.FaceName + "', but returned no bytes for this name. This is most likely a bug in your font resolver.";
					PdfSharpLogHost.Logger.LogCritical(message);
					throw new InvalidOperationException(message);
				}
				XFontSource orCreateFrom = XFontSource.GetOrCreateFrom(font);
				if (string.Compare(fontResolverInfo.FaceName, orCreateFrom.FontName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					fontSourcesByName.Add(fontResolverInfo.FaceName, orCreateFrom);
				}
			}
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static XFontSource GetFontSourceByFontName(string fontName)
	{
		if (Globals.Global.Fonts.FontSourcesByName.TryGetValue(fontName, out XFontSource value))
		{
			return value;
		}
		return null;
	}

	public static XFontSource GetFontSourceByTypefaceKey(string typefaceKey)
	{
		if (Globals.Global.Fonts.FontSourcesByName.TryGetValue(typefaceKey, out XFontSource value))
		{
			return value;
		}
		return null;
	}

	public static bool TryGetFontSourceByKey(ulong key, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out XFontSource fontSource)
	{
		return Globals.Global.Fonts.FontSourcesByKey.TryGetValue(key, out fontSource);
	}

	public static bool TryGetFontResolverInfoByTypefaceKey(string typeFaceKey, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out FontResolverInfo info)
	{
		return Globals.Global.Fonts.FontResolverInfosByName.TryGetValue(typeFaceKey, out info);
	}

	public static bool TryGetFontSourceByTypefaceKey(string typefaceKey, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out XFontSource source)
	{
		return Globals.Global.Fonts.FontSourcesByName.TryGetValue(typefaceKey, out source);
	}

	internal static void CacheFontResolverInfo(string typefaceKey, FontResolverInfo fontResolverInfo)
	{
		Dictionary<string, FontResolverInfo> fontResolverInfosByName = Globals.Global.Fonts.FontResolverInfosByName;
		if (fontResolverInfosByName.TryGetValue(typefaceKey, out FontResolverInfo value))
		{
			throw new InvalidOperationException("A font file with different content already exists with the specified face name '" + typefaceKey + "'.");
		}
		if (fontResolverInfosByName.TryGetValue(fontResolverInfo.Key, out value))
		{
			throw new InvalidOperationException("A font resolver already exists with the specified key '" + fontResolverInfo.Key + "'.");
		}
		fontResolverInfosByName.Add(typefaceKey, fontResolverInfo);
		fontResolverInfosByName.Add(fontResolverInfo.Key, fontResolverInfo);
	}

	public static XFontSource CacheFontSource(XFontSource fontSource)
	{
		try
		{
			Lock.EnterFontFactory();
			if (Globals.Global.Fonts.FontSourcesByKey.TryGetValue(fontSource.Key, out XFontSource value))
			{
				return value;
			}
			if (fontSource.FontFace == null)
			{
				fontSource.FontFace = new OpenTypeFontFace(fontSource);
			}
			Globals.Global.Fonts.FontSourcesByKey.Add(fontSource.Key, fontSource);
			Globals.Global.Fonts.FontSourcesByName.Add(fontSource.FontName, fontSource);
			return fontSource;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static XFontSource CacheNewFontSource(string typefaceKey, XFontSource fontSource)
	{
		if (Globals.Global.Fonts.FontSourcesByKey.TryGetValue(fontSource.Key, out XFontSource value))
		{
			return value;
		}
		OpenTypeFontFace fontFace = fontSource.FontFace;
		if (object.Equals(fontFace, null))
		{
			fontFace = new OpenTypeFontFace(fontSource);
			fontSource.FontFace = fontFace;
		}
		Globals.Global.Fonts.FontSourcesByName.Add(typefaceKey, fontSource);
		Globals.Global.Fonts.FontSourcesByName.Add(fontSource.FontName, fontSource);
		Globals.Global.Fonts.FontSourcesByKey.Add(fontSource.Key, fontSource);
		return fontSource;
	}

	public static void CacheExistingFontSourceWithNewTypefaceKey(string typefaceKey, XFontSource fontSource)
	{
		try
		{
			Lock.EnterFontFactory();
			Globals.Global.Fonts.FontSourcesByName.Add(typefaceKey, fontSource);
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	public static void CheckInvocationOfPlatformFontResolver()
	{
		if (!Lock.IsFontFactoryLookTaken())
		{
			throw new InvalidOperationException("You must not call PlatformFontResolver.ResolveTypeface if you are not calling from within a font resolver.");
		}
		if (_fallbackFontResolverInvoked)
		{
			throw new InvalidOperationException("You must not call PlatformFontResolver.ResolveTypeface from within a fallback font resolver");
		}
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.FontResolverInfosByName.Clear();
		Globals.Global.Fonts.FontSourcesByName.Clear();
		Globals.Global.Fonts.FontSourcesByKey.Clear();
	}

	internal static string GetFontCachesState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("====================\n");
		stringBuilder.Append("Font resolver info by name\n");
		Dictionary<string, FontResolverInfo>.KeyCollection keys = Globals.Global.Fonts.FontResolverInfosByName.Keys;
		string[] array = new string[keys.Count];
		keys.CopyTo(array, 0);
		Array.Sort(array, StringComparer.OrdinalIgnoreCase);
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", text, Globals.Global.Fonts.FontResolverInfosByName[text].DebuggerDisplay);
		}
		stringBuilder.Append('\n');
		stringBuilder.Append("Font source by key and name\n");
		Dictionary<ulong, XFontSource>.KeyCollection keys2 = Globals.Global.Fonts.FontSourcesByKey.Keys;
		ulong[] array3 = new ulong[keys2.Count];
		keys2.CopyTo(array3, 0);
		Array.Sort(array3, (ulong x, ulong y) => (x != y) ? ((x > y) ? 1 : (-1)) : 0);
		ulong[] array4 = array3;
		foreach (ulong num in array4)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", num, Globals.Global.Fonts.FontSourcesByKey[num].DebuggerDisplay);
		}
		Dictionary<string, XFontSource>.KeyCollection keys3 = Globals.Global.Fonts.FontSourcesByName.Keys;
		array = new string[keys3.Count];
		keys3.CopyTo(array, 0);
		Array.Sort(array, StringComparer.OrdinalIgnoreCase);
		array2 = array;
		foreach (string text2 in array2)
		{
			stringBuilder.AppendFormat("  {0}: {1}\n", text2, Globals.Global.Fonts.FontSourcesByName[text2].DebuggerDisplay);
		}
		stringBuilder.Append("--------------------\n\n");
		stringBuilder.Append(FontFamilyCache.GetCacheState());
		stringBuilder.Append(GlyphTypefaceCache.GetCacheState());
		stringBuilder.Append(OpenTypeFontFaceCache.GetCacheState());
		return stringBuilder.ToString();
	}
}
