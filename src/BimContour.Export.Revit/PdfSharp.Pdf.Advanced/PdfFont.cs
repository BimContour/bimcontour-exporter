using PdfSharp.Diagnostics;
using PdfSharp.Fonts;

namespace PdfSharp.Pdf.Advanced;

internal class PdfFont : PdfDictionary
{
	public class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "Font")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string BaseFont = "/BaseFont";

		[KeyInfo(KeyType.Dictionary | KeyType.MustBeIndirect, typeof(PdfFontDescriptor))]
		public const string FontDescriptor = "/FontDescriptor";
	}

	private PdfFontDescriptor _fontDescriptor;

	internal CMapInfo _cmapInfo;

	internal PdfToUnicodeMap? _toUnicodeMap;

	internal PdfFontDescriptor FontDescriptor
	{
		get
		{
			return _fontDescriptor ?? NRT.ThrowOnNull<PdfFontDescriptor>();
		}
		set
		{
			_fontDescriptor = value;
		}
	}

	internal PdfFontEncoding FontEncoding { get; set; }

	public bool IsSymbolFont => FontDescriptor.IsSymbolFont;

	internal CMapInfo CMapInfo
	{
		get
		{
			return _cmapInfo ?? NRT.ThrowOnNull<CMapInfo>();
		}
		set
		{
			_cmapInfo = value;
		}
	}

	internal PdfToUnicodeMap ToUnicodeMap
	{
		get
		{
			return _toUnicodeMap ?? NRT.ThrowOnNull<PdfToUnicodeMap>();
		}
		set
		{
			_toUnicodeMap = value;
		}
	}

	protected PdfFont(PdfDocument document)
		: base(document)
	{
	}

	internal void AddChars(CodePointGlyphIndexPair[] codePoints)
	{
		_cmapInfo.AddChars(codePoints);
		_fontDescriptor.CMapInfo.AddChars(codePoints);
	}
}
