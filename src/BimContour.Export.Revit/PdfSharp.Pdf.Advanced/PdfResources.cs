using System.Collections.Generic;
using System.Globalization;
using PdfSharp.Diagnostics;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfResources : PdfDictionary
{
	public sealed class Keys : KeysBase
	{
		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string ExtGState = "/ExtGState";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string ColorSpace = "/ColorSpace";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string Pattern = "/Pattern";

		[KeyInfo("1.3", KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string Shading = "/Shading";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string XObject = "/XObject";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string Font = "/Font";

		[KeyInfo(KeyType.Array | KeyType.Optional)]
		public const string ProcSet = "/ProcSet";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResourceMap))]
		public const string Properties = "/Properties";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	private PdfResourceMap? _fonts;

	private PdfResourceMap? _xObjects;

	private PdfResourceMap? _extGStates;

	private PdfResourceMap? _colorSpaces;

	private PdfResourceMap? _patterns;

	private PdfResourceMap? _shadings;

	private PdfResourceMap? _properties;

	private int _fontNumber;

	private int _imageNumber;

	private int _formNumber;

	private int _extGStateNumber;

	private int _patternNumber;

	private int _shadingNumber;

	private Dictionary<string, object?>? _importedResourceNames;

	private readonly Dictionary<PdfObject, string> _resources = new Dictionary<PdfObject, string>();

	internal PdfResourceMap Fonts
	{
		get
		{
			PdfResourceMap pdfResourceMap = _fonts;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/Font", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_fonts = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap XObjects
	{
		get
		{
			PdfResourceMap pdfResourceMap = _xObjects;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/XObject", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_xObjects = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap ExtGStates
	{
		get
		{
			PdfResourceMap pdfResourceMap = _extGStates;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/ExtGState", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_extGStates = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap ColorSpaces
	{
		get
		{
			PdfResourceMap pdfResourceMap = _colorSpaces;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/ColorSpace", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_colorSpaces = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap Patterns
	{
		get
		{
			PdfResourceMap pdfResourceMap = _patterns;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/Pattern", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_patterns = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap Shadings
	{
		get
		{
			PdfResourceMap pdfResourceMap = _shadings;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/Shading", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_shadings = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	internal PdfResourceMap Properties
	{
		get
		{
			PdfResourceMap pdfResourceMap = _properties;
			if (pdfResourceMap == null)
			{
				PdfResourceMap pdfResourceMap2 = ((PdfResourceMap)Elements.GetValue("/Properties", VCF.Create)) ?? NRT.ThrowOnNull<PdfResourceMap>();
				PdfResourceMap pdfResourceMap3 = pdfResourceMap2;
				_properties = pdfResourceMap2;
				pdfResourceMap = pdfResourceMap3;
			}
			return pdfResourceMap;
		}
	}

	private string NextFontName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/F{0}", _fontNumber++)))
			{
			}
			return result;
		}
	}

	private string NextImageName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/I{0}", _imageNumber++)))
			{
			}
			return result;
		}
	}

	private string NextFormName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/Fm{0}", _formNumber++)))
			{
			}
			return result;
		}
	}

	private string NextExtGStateName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/GS{0}", _extGStateNumber++)))
			{
			}
			return result;
		}
	}

	private string NextPatternName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/Pa{0}", _patternNumber++)))
			{
			}
			return result;
		}
	}

	private string NextShadingName
	{
		get
		{
			string result;
			while (ExistsResourceName(result = string.Format(CultureInfo.InvariantCulture, "/Sh{0}", _shadingNumber++)))
			{
			}
			return result;
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfResources(PdfDocument document)
		: base(document)
	{
		Elements["/ProcSet"] = new PdfLiteral("[/PDF/Text/ImageB/ImageC/ImageI]");
	}

	internal PdfResources(PdfDictionary dict)
		: base(dict)
	{
	}

	public string AddFont(PdfFont font)
	{
		if (!_resources.TryGetValue(font, out string value))
		{
			value = NextFontName;
			_resources[font] = value;
			if (font.Reference == null)
			{
				Owner.IrefTable.Add(font);
			}
			Fonts.Elements[value] = font.Reference;
		}
		return value;
	}

	public string AddImage(PdfImage image)
	{
		if (!_resources.TryGetValue(image, out string value))
		{
			value = NextImageName;
			_resources[image] = value;
			if (image.Reference == null)
			{
				Owner.IrefTable.Add(image);
			}
			XObjects.Elements[value] = image.Reference;
		}
		return value;
	}

	public string AddForm(PdfFormXObject form)
	{
		if (!_resources.TryGetValue(form, out string value))
		{
			value = NextFormName;
			_resources[form] = value;
			if (form.Reference == null)
			{
				Owner.IrefTable.Add(form);
			}
			XObjects.Elements[value] = form.Reference;
		}
		return value;
	}

	public string AddExtGState(PdfExtGState extGState)
	{
		if (!_resources.TryGetValue(extGState, out string value))
		{
			value = NextExtGStateName;
			_resources[extGState] = value;
			if (extGState.Reference == null)
			{
				Owner.IrefTable.Add(extGState);
			}
			ExtGStates.Elements[value] = extGState.Reference;
		}
		return value;
	}

	public string AddPattern(PdfShadingPattern pattern)
	{
		if (!_resources.TryGetValue(pattern, out string value))
		{
			value = NextPatternName;
			_resources[pattern] = value;
			if (pattern.Reference == null)
			{
				Owner.IrefTable.Add(pattern);
			}
			Patterns.Elements[value] = pattern.Reference;
		}
		return value;
	}

	public string AddPattern(PdfTilingPattern pattern)
	{
		if (!_resources.TryGetValue(pattern, out string value))
		{
			value = NextPatternName;
			_resources[pattern] = value;
			if (pattern.Reference == null)
			{
				Owner.IrefTable.Add(pattern);
			}
			Patterns.Elements[value] = pattern.Reference;
		}
		return value;
	}

	public string AddShading(PdfShading shading)
	{
		if (!_resources.TryGetValue(shading, out string value))
		{
			value = NextShadingName;
			_resources[shading] = value;
			if (shading.Reference == null)
			{
				Owner.IrefTable.Add(shading);
			}
			Shadings.Elements[value] = shading.Reference;
		}
		return value;
	}

	internal bool ExistsResourceName(string name)
	{
		if (_importedResourceNames == null)
		{
			_importedResourceNames = new Dictionary<string, object>();
			if (Elements["/Font"] != null)
			{
				Fonts.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/XObject"] != null)
			{
				XObjects.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/ExtGState"] != null)
			{
				ExtGStates.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/ColorSpace"] != null)
			{
				ColorSpaces.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/Pattern"] != null)
			{
				Patterns.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/Shading"] != null)
			{
				Shadings.CollectResourceNames(_importedResourceNames);
			}
			if (Elements["/Properties"] != null)
			{
				Properties.CollectResourceNames(_importedResourceNames);
			}
		}
		return _importedResourceNames.ContainsKey(name);
	}
}
