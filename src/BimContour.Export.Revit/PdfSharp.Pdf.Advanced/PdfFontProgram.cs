using PdfSharp.Fonts;
using PdfSharp.Pdf.Filters;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFontProgram : PdfDictionary
{
	internal PdfFontProgram(PdfDocument document)
		: base(document)
	{
	}

	internal void CreateFontFileAndAddToDescriptor(PdfFontDescriptor pdfFontDescriptor, CMapInfo cmapInfo, bool cidFont)
	{
		_ = pdfFontDescriptor.Elements["/FontFile2"];
		byte[] array = pdfFontDescriptor.Descriptor.FontFace.CreateFontSubset(cmapInfo.GlyphIndices, cidFont).FontSource.Bytes;
		Owner.Internals.AddObject(this);
		pdfFontDescriptor.Elements["/FontFile2"] = Reference;
		Elements["/Length1"] = new PdfInteger(array.Length);
		if (!Owner.Options.NoCompression)
		{
			array = Filtering.FlateDecode.Encode(array, _document.Options.FlateEncodeMode);
			Elements["/Filter"] = new PdfName("/FlateDecode");
		}
		Elements["/Length"] = new PdfInteger(array.Length);
		CreateStream(array);
	}
}
