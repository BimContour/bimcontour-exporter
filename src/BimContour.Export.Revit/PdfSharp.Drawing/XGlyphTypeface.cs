using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Internal;
using PdfSharp.Logging;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal sealed class XGlyphTypeface
{
	private const string KeySuffix = ":TFK";

	private readonly int _globalFontStorageVersion = Globals.Global.Fonts.Version;

	public XFontFamily FontFamily { get; }

	internal OpenTypeFontFace FontFace { get; }

	public XFontSource FontSource { get; }

	internal string FaceName { get; private set; }

	public string FamilyName { get; private set; }

	public string StyleName { get; private set; }

	public string DisplayName { get; private set; }

	public bool IsBold { get; private set; }

	public bool IsItalic { get; private set; }

	public XStyleSimulations StyleSimulations { get; }

	internal string Key { get; }

	internal string DebuggerDisplay => FormattableString.Invariant($"{FamilyName} - {StyleName} ({FaceName})");

	private XGlyphTypeface(string key, XFontFamily fontFamily, XFontSource fontSource, XStyleSimulations styleSimulations)
	{
		Key = key;
		FontFamily = fontFamily;
		FontSource = fontSource;
		FontFace = OpenTypeFontFace.CetOrCreateFrom(fontSource);
		StyleSimulations = styleSimulations;
		Initialize();
	}

	public XGlyphTypeface(XFontSource fontSource)
	{
		string name = fontSource.FontFace.name.Name;
		FontFamily = new XFontFamily(name, createPlatformObjects: false);
		FontFace = fontSource.FontFace;
		IsBold = FontFace.os2.IsBold;
		IsItalic = FontFace.os2.IsItalic;
		Key = ComputeGtfKey(name, IsBold, IsItalic);
		FontSource = fontSource;
		Initialize();
	}

	internal static XGlyphTypeface GetOrCreateFrom(string familyName, FontResolvingOptions fontResolvingOptions)
	{
		string text = ComputeGtfKey(familyName, fontResolvingOptions);
		try
		{
			Lock.EnterFontFactory();
			if (GlyphTypefaceCache.TryGetGlyphTypeface(text, out XGlyphTypeface glyphTypeface))
			{
				return glyphTypeface;
			}
			FontResolverInfo fontResolverInfo = null;
			try
			{
				fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, text, useFallbackFontResolver: false);
			}
			catch
			{
				PdfSharpLogHost.Logger.LogError("A font resolver throws an exception, but it must return null if the font cannot be resolved.");
			}
			if (fontResolverInfo == null)
			{
				try
				{
					fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, text, useFallbackFontResolver: true);
				}
				catch
				{
					PdfSharpLogHost.Logger.LogError("A font resolver throws an exception, but it must return null if the font cannot be resolved.");
				}
			}
			if (fontResolverInfo == null)
			{
				if (GlobalFontSettings.FontResolver == null)
				{
					throw new InvalidOperationException("No appropriate font found for family name '" + familyName + "'. Implement IFontResolver and assign to 'GlobalFontSettings.FontResolver' to use fonts. See https://docs.pdfsharp.net/link/font-resolving.html");
				}
				throw new InvalidOperationException("No appropriate font found for family name '" + familyName + "'.");
			}
			XFontFamily fontFamily = ((!(fontResolverInfo is PlatformFontResolverInfo)) ? XFontFamily.GetOrCreateFontFamily(familyName) : XFontFamily.GetOrCreateFontFamily(familyName));
			XFontSource fontSourceByFontName = FontFactory.GetFontSourceByFontName(fontResolverInfo.FaceName);
			glyphTypeface = new XGlyphTypeface(text, fontFamily, fontSourceByFontName, fontResolverInfo.StyleSimulations);
			GlyphTypefaceCache.AddGlyphTypeface(glyphTypeface);
			return glyphTypeface;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}

	private void Initialize()
	{
		FamilyName = FontFace.name.Name;
		FaceName = FontFace.name.FullFontName;
		StyleName = FontFace.name.Style;
		DisplayName = FontFace.name.FullFontName;
		if (string.IsNullOrEmpty(DisplayName))
		{
			DisplayName = FamilyName;
			if (!string.IsNullOrEmpty(StyleName))
			{
				DisplayName = DisplayName + " (" + StyleName + ")";
			}
		}
		IsBold = FontFace.os2.IsBold;
		IsItalic = FontFace.os2.IsItalic;
	}

	private string GetFaceNameSuffix()
	{
		if (IsBold)
		{
			if (!IsItalic)
			{
				return ",Bold";
			}
			return ",BoldItalic";
		}
		if (!IsItalic)
		{
			return "";
		}
		return ",Italic";
	}

	internal string GetBaseName()
	{
		string text = DisplayName;
		int num = text.IndexOf("bold", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			text = text.Substring(0, num) + text.Substring(num + 4, text.Length - num - 4);
		}
		num = text.IndexOf("italic", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			text = text.Substring(0, num) + text.Substring(num + 6, text.Length - num - 6);
		}
		text = text.Trim();
		return text + GetFaceNameSuffix();
	}

	internal static string ComputeGtfKey(string familyName, FontResolvingOptions fontResolvingOptions)
	{
		string text = "";
		if (fontResolvingOptions.OverrideStyleSimulations)
		{
			text = fontResolvingOptions.StyleSimulations switch
			{
				XStyleSimulations.BoldSimulation => "|B/i", 
				XStyleSimulations.ItalicSimulation => "|b/I", 
				XStyleSimulations.BoldItalicSimulation => "|B/I", 
				XStyleSimulations.None => "|b/i", 
				_ => throw new ArgumentOutOfRangeException("fontResolvingOptions"), 
			};
		}
		familyName = familyName.ToLowerInvariant();
		string text2 = familyName.ToLowerInvariant();
		bool isBold = fontResolvingOptions.IsBold;
		bool isItalic = fontResolvingOptions.IsItalic;
		if (!isBold)
		{
			if (!isItalic)
			{
				return text2 + "/N/400/500" + text + ":TFK";
			}
			if (isItalic)
			{
				return text2 + "/I/400/500" + text + ":TFK";
			}
		}
		else if (!isItalic)
		{
			return text2 + "/N/700/500" + text + ":TFK";
		}
		return text2 + "/I/700/500" + text + ":TFK";
	}

	internal static string ComputeGtfKey(string familyName, bool isBold, bool isItalic)
	{
		return ComputeGtfKey(familyName, new FontResolvingOptions(FontHelper.CreateStyle(isBold, isItalic)));
	}

	internal void CheckVersion()
	{
		Globals.Global.Fonts.CheckVersion(_globalFontStorageVersion);
	}
}
