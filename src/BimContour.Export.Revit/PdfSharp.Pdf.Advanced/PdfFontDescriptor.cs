using System;
using System.Collections.Generic;
using System.Text;
using PdfSharp.Diagnostics;
using PdfSharp.Fonts;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFontDescriptor : PdfDictionary
{
	public sealed class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "FontDescriptor")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string FontName = "/FontName";

		[KeyInfo(KeyType.String | KeyType.Optional)]
		public const string FontFamily = "/FontFamily";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string FontStretch = "/FontStretch";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string FontWeight = "/FontWeight";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string Flags = "/Flags";

		[KeyInfo(KeyType.Rectangle | KeyType.Required)]
		public const string FontBBox = "/FontBBox";

		[KeyInfo(KeyType.Real | KeyType.Required)]
		public const string ItalicAngle = "/ItalicAngle";

		[KeyInfo(KeyType.Real | KeyType.Required)]
		public const string Ascent = "/Ascent";

		[KeyInfo(KeyType.Real | KeyType.Required)]
		public const string Descent = "/Descent";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string Leading = "/Leading";

		[KeyInfo(KeyType.Real | KeyType.Required)]
		public const string CapHeight = "/CapHeight";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string XHeight = "/XHeight";

		[KeyInfo(KeyType.Real | KeyType.Required)]
		public const string StemV = "/StemV";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string StemH = "/StemH";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string AvgWidth = "/AvgWidth";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string MaxWidth = "/MaxWidth";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string MissingWidth = "/MissingWidth";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string FontFile = "/FontFile";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string FontFile2 = "/FontFile2";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string FontFile3 = "/FontFile3";

		[KeyInfo(KeyType.String | KeyType.Optional)]
		public const string CharSet = "/CharSet";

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

	private CMapInfo _cmapInfo;

	private bool _prepared;

	private readonly Dictionary<string, object?> _fontSubsetNames = new Dictionary<string, object>();

	internal OpenTypeDescriptor Descriptor { get; }

	public string FontName
	{
		get
		{
			return Elements.GetName("/FontName");
		}
		set
		{
			Elements.SetName("/FontName", value);
		}
	}

	public bool IsSymbolFont { get; private set; }

	internal bool AddCmapTable { get; set; }

	internal CMapInfo CMapInfo => _cmapInfo ?? NRT.ThrowOnNull<CMapInfo>();

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfFontDescriptor(PdfDocument document, OpenTypeDescriptor otDescriptor)
		: base(document)
	{
		Descriptor = otDescriptor;
		_cmapInfo = new CMapInfo(otDescriptor);
		Elements.SetName("/Type", "/FontDescriptor");
		Elements.SetInteger("/Ascent", Descriptor.DesignUnitsToPdf(Descriptor.Ascender));
		Elements.SetInteger("/CapHeight", Descriptor.DesignUnitsToPdf(Descriptor.CapHeight));
		Elements.SetInteger("/Descent", Descriptor.DesignUnitsToPdf(Descriptor.Descender));
		Elements.SetInteger("/Flags", (int)FlagsFromDescriptor(Descriptor));
		Elements.SetRectangle("/FontBBox", new PdfRectangle(Descriptor.DesignUnitsToPdf(Descriptor.XMin), Descriptor.DesignUnitsToPdf(Descriptor.YMin), Descriptor.DesignUnitsToPdf(Descriptor.XMax), Descriptor.DesignUnitsToPdf(Descriptor.YMax)));
		Elements.SetReal("/ItalicAngle", Descriptor.ItalicAngle);
		Elements.SetInteger("/StemV", Descriptor.StemV);
		Elements.SetInteger("/XHeight", Descriptor.DesignUnitsToPdf(Descriptor.XHeight));
	}

	private PdfFontDescriptorFlags FlagsFromDescriptor(OpenTypeDescriptor descriptor)
	{
		IsSymbolFont = descriptor.IsSymbolFont;
		return (PdfFontDescriptorFlags)(0 | (descriptor.IsSymbolFont ? 4 : 32));
	}

	internal override void PrepareForSave()
	{
		if (!_prepared)
		{
			_prepared = true;
			new PdfFontProgram(Owner).CreateFontFileAndAddToDescriptor(this, _cmapInfo, !AddCmapTable);
		}
	}

	internal string CreateEmbeddedFontSubsetName(string name)
	{
		string text;
		do
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			byte[] array = Guid.NewGuid().ToByteArray();
			for (int i = 0; i < 6; i++)
			{
				stringBuilder.Append((char)(65 + array[i] % 26));
			}
			stringBuilder.Append('+');
			if (name.StartsWith("/", StringComparison.Ordinal))
			{
				stringBuilder.Append(name.Substring(1));
			}
			else
			{
				stringBuilder.Append(name);
			}
			text = stringBuilder.ToString();
		}
		while (_fontSubsetNames.ContainsKey(text));
		_fontSubsetNames.Add(text, null);
		return text;
	}
}
