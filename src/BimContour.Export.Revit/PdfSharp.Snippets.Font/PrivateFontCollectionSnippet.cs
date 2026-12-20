using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class PrivateFontCollectionSnippet : Snippet
{
	private const string Text = "Sphinx";

	private const double EmSize = 24.0;

	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	static PrivateFontCollectionSnippet()
	{
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(32, 32, 32));
		new XSolidBrush(XColors.DarkOrange);
		XFont font = new XFont("x-files", 24.0, XFontStyleEx.Regular, _fontOptions);
		XFont font2 = new XFont("Oblivious font", 24.0, XFontStyleEx.Regular, _fontOptions);
		XFont font3 = new XFont("x-files", 24.0, XFontStyleEx.Bold, _fontOptions);
		XFont font4 = new XFont("Oblivious font", 24.0, XFontStyleEx.Bold, _fontOptions);
		XFont font5 = new XFont("x-files", 24.0, XFontStyleEx.Italic, _fontOptions);
		XFont font6 = new XFont("Oblivious font", 24.0, XFontStyleEx.Italic, _fontOptions);
		XFont font7 = new XFont("x-files", 24.0, XFontStyleEx.BoldItalic, _fontOptions);
		XFont font8 = new XFont("Oblivious font", 24.0, XFontStyleEx.BoldItalic, _fontOptions);
		BeginBox(gfx, 1, BoxOptions.Tile, "X-files");
		gfx.DrawString("Sphinx", font, brush, new XPoint(16.0, 32.0));
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "Simulated styles");
		gfx.DrawString("Sphinx", font, brush, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font3, brush, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font5, brush, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font7, brush, new XPoint(16.0, 128.0));
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "Oblivious");
		gfx.DrawString("Sphinx", font2, brush, new XPoint(16.0, 32.0));
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "Simulated styles");
		gfx.DrawString("Sphinx", font2, brush, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font4, brush, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font6, brush, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font8, brush, new XPoint(16.0, 128.0));
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile, "X-Files");
		gfx.DrawString("Sphinx", font, brush, new XPoint(16.0, 32.0));
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile, "Simulated styles");
		gfx.DrawString("Sphinx", font, brush, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font3, brush, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font5, brush, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font7, brush, new XPoint(16.0, 128.0));
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile, "Early Tickertape");
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile, "Simulated styles");
		EndBox(gfx);
	}
}
