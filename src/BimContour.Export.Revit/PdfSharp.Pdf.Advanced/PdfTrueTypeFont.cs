using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Pdf.Advanced;

internal class PdfTrueTypeFont : PdfFont
{
	public new sealed class Keys : PdfFont.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "Font")]
		public new const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Name = "/Name";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string BaseFont = "/BaseFont";

		[KeyInfo(KeyType.Integer)]
		public const string FirstChar = "/FirstChar";

		[KeyInfo(KeyType.Integer)]
		public const string LastChar = "/LastChar";

		[KeyInfo(KeyType.Array, typeof(PdfArray))]
		public const string Widths = "/Widths";

		[KeyInfo(KeyType.Dictionary | KeyType.MustBeIndirect, typeof(PdfFontDescriptor))]
		public new const string FontDescriptor = "/FontDescriptor";

		[KeyInfo(KeyType.Dictionary)]
		public const string Encoding = "/Encoding";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string ToUnicode = "/ToUnicode";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	public string BaseFont
	{
		get
		{
			return Elements.GetName("/BaseFont");
		}
		set
		{
			Elements.SetName("/BaseFont", value);
		}
	}

	public int FirstChar
	{
		get
		{
			return Elements.GetInteger("/FirstChar");
		}
		set
		{
			Elements.SetInteger("/FirstChar", value);
		}
	}

	public int LastChar
	{
		get
		{
			return Elements.GetInteger("/LastChar");
		}
		set
		{
			Elements.SetInteger("/LastChar", value);
		}
	}

	public PdfArray Widths => (PdfArray)Elements.GetValue("/Widths", VCF.CreateIndirect);

	public string Encoding
	{
		get
		{
			return Elements.GetName("/Encoding");
		}
		set
		{
			Elements.SetName("/Encoding", value);
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfTrueTypeFont(PdfDocument document)
		: base(document)
	{
	}

	public PdfTrueTypeFont(PdfDocument document, XFont font)
		: base(document)
	{
		Elements.SetName("/Type", "/Font");
		Elements.SetName("/Subtype", "/TrueType");
		OpenTypeDescriptor openTypeDescriptor = (OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptorFor(font);
		FontDescriptor = document.PdfFontDescriptorCache.GetOrCreatePdfDescriptorFor(openTypeDescriptor, font.GlyphTypeface.GetBaseName());
		FontDescriptor.AddCmapTable = true;
		_cmapInfo = new CMapInfo(openTypeDescriptor);
		BaseFont = font.GlyphTypeface.GetBaseName();
		BaseFont = FontDescriptor.FontName;
		if (!IsSymbolFont)
		{
			Encoding = "/WinAnsiEncoding";
		}
		Owner.IrefTable.TryAdd(FontDescriptor);
		Elements["/FontDescriptor"] = FontDescriptor.Reference;
		FontEncoding = PdfFontEncoding.WinAnsi;
	}

	public PdfTrueTypeFont(PdfDocument document, XGlyphTypeface glyphTypeface)
		: base(document)
	{
		Elements.SetName("/Type", "/Font");
		Elements.SetName("/Subtype", "/TrueType");
		OpenTypeDescriptor openTypeDescriptor = (OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptorFor(glyphTypeface);
		FontDescriptor = document.PdfFontDescriptorCache.GetOrCreatePdfDescriptorFor(openTypeDescriptor, glyphTypeface.GetBaseName());
		FontDescriptor.AddCmapTable = true;
		_cmapInfo = new CMapInfo(openTypeDescriptor);
		BaseFont = FontDescriptor.FontName;
		if (!IsSymbolFont)
		{
			Encoding = "/WinAnsiEncoding";
		}
		Owner.IrefTable.TryAdd(FontDescriptor);
		Elements["/FontDescriptor"] = FontDescriptor.Reference;
		FontEncoding = PdfFontEncoding.WinAnsi;
	}

	internal override void PrepareForSave()
	{
		base.PrepareForSave();
		FontDescriptor.PrepareForSave();
		int minCodePoint = CMapInfo.MinCodePoint;
		int maxCodePoint = CMapInfo.MaxCodePoint;
		if (minCodePoint <= 32)
		{
			_ = 255;
		}
		FirstChar = 32;
		LastChar = 255;
		PdfArray widths = Widths;
		for (int i = 32; i < 256; i++)
		{
			widths.Elements.Add(new PdfInteger(FontDescriptor.Descriptor.Widths[i]));
		}
	}
}
