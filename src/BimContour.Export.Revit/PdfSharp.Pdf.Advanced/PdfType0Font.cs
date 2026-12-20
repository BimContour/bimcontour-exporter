using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfType0Font : PdfFont
{
	public new sealed class Keys : PdfFont.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "Font")]
		public new const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public new const string BaseFont = "/BaseFont";

		[KeyInfo(KeyType.StreamOrName | KeyType.Required)]
		public const string Encoding = "/Encoding";

		[KeyInfo(KeyType.Array | KeyType.Required)]
		public const string DescendantFonts = "/DescendantFonts";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string ToUnicode = "/ToUnicode";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta
		{
			get
			{
				if (_meta == null)
				{
					_meta = KeysBase.CreateMeta(typeof(Keys));
				}
				return _meta;
			}
		}
	}

	private readonly PdfCIDFont _descendantFont;

	private XPdfFontOptions FontOptions { get; }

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

	internal PdfCIDFont DescendantFont => _descendantFont;

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfType0Font(PdfDocument document)
		: base(document)
	{
	}

	public PdfType0Font(PdfDocument document, XGlyphTypeface glyphTypeface, bool vertical)
		: base(document)
	{
		Elements.SetName("/Type", "/Font");
		Elements.SetName("/Subtype", "/Type0");
		Elements.SetName("/Encoding", vertical ? "/Identity-V" : "/Identity-H");
		OpenTypeDescriptor openTypeDescriptor = (OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptorFor(glyphTypeface);
		FontDescriptor = document.PdfFontDescriptorCache.GetOrCreatePdfDescriptorFor(openTypeDescriptor, glyphTypeface.GetBaseName());
		_cmapInfo = new CMapInfo(openTypeDescriptor);
		_descendantFont = new PdfCIDFont(document, FontDescriptor)
		{
			CMapInfo = _cmapInfo
		};
		_toUnicodeMap = new PdfToUnicodeMap(document, _cmapInfo);
		document.Internals.AddObject(_toUnicodeMap);
		Elements.Add("/ToUnicode", _toUnicodeMap);
		BaseFont = glyphTypeface.GetBaseName();
		BaseFont = FontDescriptor.FontName;
		_descendantFont.BaseFont = BaseFont;
		PdfArray pdfArray = new PdfArray(document);
		Owner.IrefTable.Add(_descendantFont);
		pdfArray.Elements.Add(_descendantFont.Reference);
		Elements["/DescendantFonts"] = pdfArray;
	}

	internal override void PrepareForSave()
	{
		base.PrepareForSave();
		OpenTypeDescriptor descriptor = FontDescriptor.Descriptor;
		StringBuilder stringBuilder = new StringBuilder("[");
		if (_cmapInfo != null)
		{
			ushort[] glyphIndices = _cmapInfo.GetGlyphIndices();
			int num = glyphIndices.Length;
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = descriptor.GlyphIndexToPdfWidth(glyphIndices[i]);
			}
			for (int j = 0; j < num; j++)
			{
				stringBuilder.AppendFormat("{0}[{1}]", glyphIndices[j], array[j]);
			}
			stringBuilder.Append("]");
			_descendantFont.Elements.SetValue("/W", new PdfLiteral(stringBuilder.ToString()));
		}
		_descendantFont.PrepareForSave();
		ToUnicodeMap.PrepareForSave();
	}
}
