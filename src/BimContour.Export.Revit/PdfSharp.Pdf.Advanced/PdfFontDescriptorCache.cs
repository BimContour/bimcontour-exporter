using System.Collections.Generic;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFontDescriptorCache(PdfDocument doc)
{
	private readonly Dictionary<string, PdfFontDescriptor> _cache = new Dictionary<string, PdfFontDescriptor>();

	private PdfDocument Owner { get; } = doc;

	public PdfFontDescriptor GetOrCreatePdfDescriptorFor(OpenTypeDescriptor otDescriptor, string baseName)
	{
		if (!_cache.TryGetValue(otDescriptor.Key, out PdfFontDescriptor value))
		{
			value = new PdfFontDescriptor(Owner, otDescriptor);
			value.FontName = value.CreateEmbeddedFontSubsetName(baseName);
			_cache.Add(otDescriptor.Key, value);
		}
		return value;
	}
}
