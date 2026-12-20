namespace PdfSharp.Pdf.Advanced;

internal class PdfCIDFont : PdfFont
{
	public new sealed class Keys : PdfFont.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "Font")]
		public new const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string BaseFont = "/BaseFont";

		[KeyInfo(KeyType.Dictionary | KeyType.Required)]
		public const string CIDSystemInfo = "/CIDSystemInfo";

		[KeyInfo(KeyType.Dictionary | KeyType.MustBeIndirect, typeof(PdfFontDescriptor))]
		public new const string FontDescriptor = "/FontDescriptor";

		[KeyInfo(KeyType.Integer)]
		public const string DW = "/DW";

		[KeyInfo(KeyType.Array, typeof(PdfArray))]
		public const string W = "/W";

		[KeyInfo(KeyType.Array)]
		public const string DW2 = "/DW2";

		[KeyInfo(KeyType.Array, typeof(PdfArray))]
		public const string W2 = "/W2";

		[KeyInfo(KeyType.Dictionary | KeyType.StreamOrName)]
		public const string CIDToGIDMap = "/CIDToGIDMap";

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

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfCIDFont(PdfDocument document)
		: base(document)
	{
	}

	public PdfCIDFont(PdfDocument document, PdfFontDescriptor fontDescriptor)
		: base(document)
	{
		Elements.SetName("/Type", "/Font");
		Elements.SetName("/Subtype", "/CIDFontType2");
		PdfDictionary pdfDictionary = new PdfDictionary();
		pdfDictionary.Elements.SetString("/Ordering", "Identity");
		pdfDictionary.Elements.SetString("/Registry", "Adobe");
		pdfDictionary.Elements.SetInteger("/Supplement", 0);
		Elements.SetValue("/CIDSystemInfo", pdfDictionary);
		Elements.SetName("/CIDToGIDMap", "Identity");
		FontDescriptor = fontDescriptor;
		Owner.IrefTable.TryAdd(fontDescriptor);
		Elements["/FontDescriptor"] = fontDescriptor.Reference;
		FontEncoding = PdfFontEncoding.Unicode;
	}

	public PdfCIDFont(PdfDocument document, PdfFontDescriptor fontDescriptor, byte[] fontData)
		: base(document)
	{
		Elements.SetName("/Type", "/Font");
		Elements.SetName("/Subtype", "/CIDFontType2");
		PdfDictionary pdfDictionary = new PdfDictionary();
		pdfDictionary.Elements.SetString("/Ordering", "Identity");
		pdfDictionary.Elements.SetString("/Registry", "Adobe");
		pdfDictionary.Elements.SetInteger("/Supplement", 0);
		Elements.SetValue("/CIDSystemInfo", pdfDictionary);
		Elements.SetName("/CIDToGIDMap", "Identity");
		FontDescriptor = fontDescriptor;
		Owner.IrefTable.TryAdd(fontDescriptor);
		Elements["/FontDescriptor"] = fontDescriptor.Reference;
		FontEncoding = PdfFontEncoding.Unicode;
	}

	internal override void PrepareForSave()
	{
		base.PrepareForSave();
		FontDescriptor.PrepareForSave();
	}
}
