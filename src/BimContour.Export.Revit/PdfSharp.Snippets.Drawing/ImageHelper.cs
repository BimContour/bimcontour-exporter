using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal static class ImageHelper
{
	public enum BmpImages
	{
		TruecolorA,
		GrayscaleA,
		Color8A,
		IndexedmonoA,
		Color4A,
		BlackwhiteA,
		Test_OS2
	}

	public enum GifImages
	{
		TruecolorTransparency,
		GrayscaleTransparency,
		TruecolorA,
		GrayscaleA,
		Color8A,
		IndexedmonoA,
		Color4A,
		BlackwhiteA,
		Image009
	}

	public enum JpegImages
	{
		TruecolorNoAlpha,
		GrayscaleNoAlpha,
		TruecolorA,
		GrayscaleA,
		Color8A,
		IndexedmonoA,
		Color4A,
		BlackwhiteA,
		Windows7Problem,
		Balloons_CMYK,
		PowerBooks_CMYK
	}

	public enum PngImages
	{
		TruecolorAlpha,
		GrayscaleAlpha,
		TruecolorA,
		GrayscaleA,
		Color8A,
		IndexedmonoA,
		Color4A,
		BlackwhiteA,
		Windows7Problem
	}

	public enum TiffImages
	{
		Rose_RGB8,
		Rose_CMYK,
		Balloons_CMYK
	}

	public enum PdfFiles
	{
		SomeLayout
	}

	public static XImage GetBmpImage(BmpImages image)
	{
		return GetXImage("assets\\Images\\bmp\\" + image.ToString() + ".bmp");
	}

	public static XImage GetGifImage(GifImages image)
	{
		return GetXImage("assets\\Images\\gif\\" + image.ToString() + ".gif");
	}

	public static XImage GetJpegImage(JpegImages image)
	{
		return GetXImage("assets\\Images\\jpeg\\" + image.ToString() + ".jpg");
	}

	public static XImage GetPngImage(PngImages image)
	{
		return GetXImage("assets\\Images\\png\\" + image.ToString() + ".png");
	}

	public static XImage GetTiffImage(TiffImages image)
	{
		return GetXImage("assets\\Images\\tiff\\" + image.ToString() + ".tif");
	}

	private static XImage GetXImage(string subPath)
	{
		return XImage.FromFile(PathHelper.FindPath("internal\\PDFsharp", subPath));
	}

	public static PdfDocument GetPdfFile(PdfFiles file)
	{
		return GetPdfDocument("assets\\PDFs\\misc\\" + file.ToString() + ".pdf");
	}

	private static PdfDocument GetPdfDocument(string subPath, PdfDocumentOpenMode openMode = PdfDocumentOpenMode.Import)
	{
		return PdfReader.Open(PathHelper.FindPath("internal\\PDFsharp", subPath), openMode);
	}

	public static XPdfForm GetPdfForm(PdfFiles file)
	{
		return GetPdfForm("assets\\PDFs\\misc\\" + file.ToString() + ".pdf");
	}

	private static XPdfForm GetPdfForm(string subPath, PdfDocumentOpenMode openMode = PdfDocumentOpenMode.Import)
	{
		return XPdfForm.FromFile(PathHelper.FindPath("internal\\PDFsharp", subPath));
	}
}
