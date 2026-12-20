using System;
using System.Collections.Generic;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFontTable(PdfDocument document) : PdfResourceTable(document)
{
	private readonly Dictionary<string, PdfFont> _fonts = new Dictionary<string, PdfFont>();

	public PdfFont GetOrCreateFont(XGlyphTypeface glyphTypeface, FontType fontType)
	{
		string key = ComputePdfFontKey(glyphTypeface, fontType);
		if (!_fonts.TryGetValue(key, out PdfFont value))
		{
			value = fontType switch
			{
				FontType.Type0Unicode => (PdfFont)new PdfType0Font(Owner, glyphTypeface, vertical: false), 
				FontType.TrueTypeWinAnsi => new PdfTrueTypeFont(Owner, glyphTypeface), 
				_ => throw new InvalidOperationException("Invalid font type '" + fontType.ToString() + "'."), 
			};
			_fonts[key] = value;
		}
		return value;
	}

	public PdfFont GetFont(string idName, byte[] fontData)
	{
		return null;
	}

	public PdfFont? TryGetFont(string idName)
	{
		return null;
	}

	internal static string ComputePdfFontKey(XGlyphTypeface glyphTypeface, FontType fontType)
	{
		string text = glyphTypeface.FontFace.FullFaceName.ToLowerInvariant();
		bool isBold = glyphTypeface.IsBold;
		bool isItalic = glyphTypeface.IsItalic;
		string text2 = ((fontType == FontType.TrueTypeWinAnsi) ? "+A" : "+U");
		if (!isBold)
		{
			if (!isItalic)
			{
				return text + text2;
			}
			if (isItalic)
			{
				return text + "/i" + text2;
			}
		}
		else if (!isItalic)
		{
			return text + "/b" + text2;
		}
		return text + "/bi" + text2;
	}

	public void PrepareForSave()
	{
		foreach (PdfFont value in _fonts.Values)
		{
			value.PrepareForSave();
		}
	}
}
