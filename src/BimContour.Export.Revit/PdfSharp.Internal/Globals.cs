using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Logging;
using PdfSharp.Pdf;

namespace PdfSharp.Internal;

internal class Globals
{
	public class FontStorage
	{
		public readonly Dictionary<string, XGlyphTypeface> GlyphTypefacesByKey = new Dictionary<string, XGlyphTypeface>(StringComparer.Ordinal);

		public readonly Dictionary<string, OpenTypeFontFace> FontFaceCache = new Dictionary<string, OpenTypeFontFace>();

		public readonly Dictionary<ulong, OpenTypeFontFace> FontFacesByCheckSum = new Dictionary<ulong, OpenTypeFontFace>();

		public readonly Dictionary<string, FontDescriptor> FontDescriptorCache = new Dictionary<string, FontDescriptor>();

		public readonly Dictionary<string, FontResolverInfo> FontResolverInfosByName = new Dictionary<string, FontResolverInfo>(StringComparer.Ordinal);

		public readonly Dictionary<string, XFontSource> FontSourcesByName = new Dictionary<string, XFontSource>(StringComparer.OrdinalIgnoreCase);

		public readonly Dictionary<ulong, XFontSource> FontSourcesByKey = new Dictionary<ulong, XFontSource>();

		public readonly Dictionary<string, FontFamilyInternal> FontFamiliesByName = new Dictionary<string, FontFamilyInternal>();

		public IFontResolver? FontResolver;

		public IFontResolver? FallbackFontResolver;

		public PdfFontEncoding FontEncoding;

		public bool FontEncodingInitialized;

		private static int _globalFontStorageVersionCount;

		public int Version => _globalFontStorageVersionCount;

		internal FontStorage()
		{
			_globalFontStorageVersionCount++;
		}

		public void CheckVersion(int version)
		{
			if (_globalFontStorageVersionCount != version)
			{
				PdfSharpLogHost.Logger.LogCritical("Your XFont object is outdated because you have reset the font management.");
				throw new InvalidOperationException("Old instance of an object is used in a newer instance of Globals.");
			}
		}
	}

	private int _version;

	public readonly FontStorage Fonts = new FontStorage();

	private static int _globalVersionCount;

	private static Globals _global = new Globals();

	public static Globals Global => _global;

	public int Version => _version;

	private Globals()
	{
		_version = _globalVersionCount++;
	}

	internal void RecreateGlobals()
	{
		_global = new Globals();
	}

	internal void IncrementVersion()
	{
		_version = _globalVersionCount++;
	}
}
