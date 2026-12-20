using PdfSharp.Pdf;

namespace PdfSharp.Drawing;

internal class XPdfFontOptions
{
	public PdfFontEmbedding FontEmbedding { get; }

	public PdfFontEncoding FontEncoding { get; }

	public static XPdfFontOptions AutomaticEncoding => new XPdfFontOptions(PdfFontEncoding.Automatic);

	public static XPdfFontOptions WinAnsiDefault => new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	public static XPdfFontOptions UnicodeDefault => new XPdfFontOptions(PdfFontEncoding.Unicode);

	internal XPdfFontOptions()
	{
	}

	public XPdfFontOptions(PdfFontEncoding encoding, PdfFontEmbedding embedding)
	{
		FontEncoding = encoding;
		FontEmbedding = embedding;
	}

	public XPdfFontOptions(PdfFontEncoding encoding)
	{
		FontEncoding = encoding;
	}

	public XPdfFontOptions(PdfFontEmbedding embedding)
	{
		FontEmbedding = PdfFontEmbedding.TryComputeSubset;
		FontEncoding = PdfFontEncoding.Automatic;
	}
}
