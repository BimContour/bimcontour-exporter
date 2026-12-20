using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal class XFontSource
{
	private const uint ttcf = 1717793908u;

	private OpenTypeFontFace _fontFace;

	private ulong _key;

	private string _fontName;

	internal OpenTypeFontFace FontFace
	{
		get
		{
			return _fontFace;
		}
		set
		{
			_fontFace = value;
			_fontName = value.name.FullFontName;
		}
	}

	internal ulong Key
	{
		get
		{
			if (_key == 0L)
			{
				_key = FontHelper.CalcChecksum(Bytes);
			}
			return _key;
		}
	}

	public string FontName => _fontName;

	public byte[] Bytes { get; }

	internal string DebuggerDisplay => string.Format(CultureInfo.InvariantCulture, "XFontSource: '{0}', keyhash={1}", FontName, Key % 99991);

	private XFontSource(byte[] bytes, ulong key)
	{
		Bytes = bytes;
		_key = key;
	}

	public static XFontSource GetOrCreateFrom(byte[] bytes)
	{
		ulong key = FontHelper.CalcChecksum(bytes);
		if (!FontFactory.TryGetFontSourceByKey(key, out XFontSource fontSource))
		{
			fontSource = new XFontSource(bytes, key);
			return FontFactory.CacheFontSource(fontSource);
		}
		return fontSource;
	}

	public static XFontSource CreateFromFile(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentNullException("path");
		}
		return GetOrCreateFrom(File.ReadAllBytes(path));
	}

	internal static XFontSource GetOrCreateFromGlyphTypeface(string typefaceKey, XGlyphTypeface? glyphTypeface)
	{
		throw new NotImplementedException();
	}

	private static XFontSource GetOrCreateFrom(string typefaceKey, byte[] fontBytes)
	{
		ulong key = FontHelper.CalcChecksum(fontBytes);
		if (FontFactory.TryGetFontSourceByKey(key, out XFontSource fontSource))
		{
			FontFactory.CacheExistingFontSourceWithNewTypefaceKey(typefaceKey, fontSource);
		}
		else
		{
			fontSource = new XFontSource(fontBytes, key);
			FontFactory.CacheNewFontSource(typefaceKey, fontSource);
		}
		return fontSource;
	}

	public static XFontSource CreateCompiledFont(byte[] bytes)
	{
		return new XFontSource(bytes, 0uL);
	}

	public override int GetHashCode()
	{
		return (int)((Key >> 32) ^ Key);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is XFontSource xFontSource))
		{
			return false;
		}
		return Key == xFontSource.Key;
	}
}
