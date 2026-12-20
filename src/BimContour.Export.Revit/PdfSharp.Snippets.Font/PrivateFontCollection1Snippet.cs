using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class PrivateFontCollection1Snippet : Snippet
{
	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	private const string FamilyNameA = "Arial";

	private const string FamilyNameT = "Tahoma";

	private const double EmSize = 12.0;

	public PrivateFontCollection1Snippet()
	{
		Title = "Private Font Selection (GDI only)";
		NoText = true;
	}

	public override void RenderSnippet(XGraphics gfx)
	{
	}

	internal static double GetDescent(XFont font)
	{
		return (double)font.Metrics.Descent * font.Size / (double)font.FontFamily.GetEmHeight(font.Style);
	}
}
