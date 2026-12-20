using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class FrutigerFontsSnippet : Snippet
{
	private const string Text = "XÄß-Sphinx";

	private const double EmSize = 24.0;

	static FrutigerFontsSnippet()
	{
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(32, 32, 32));
		XSolidBrush brush2 = new XSolidBrush(XColors.DarkOrange);
		XFont font = new XFont("Frutiger", 24.0);
		XFont font2 = new XFont("Frutiger", 24.0, XFontStyleEx.Bold);
		XFont font3 = new XFont("Frutiger", 24.0, XFontStyleEx.Italic);
		XFont font4 = new XFont("Frutiger", 24.0, XFontStyleEx.BoldItalic);
		XFont font5 = new XFont("FrutigerLight", 24.0);
		XFont font6 = new XFont("FrutigerLight", 24.0, XFontStyleEx.Bold);
		XFont font7 = new XFont("FrutigerLight", 24.0, XFontStyleEx.Italic);
		XFont font8 = new XFont("FrutigerLight", 24.0, XFontStyleEx.BoldItalic);
		BeginBox(gfx, 1, BoxOptions.Tile, "Native regular typefaces");
		XPoint xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("XÄß-Sphinx", font, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("XÄß-Sphinx", font2, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font2, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("XÄß-Sphinx", font3, brush2, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font3, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("XÄß-Sphinx", font4, brush2, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "Simulated styles");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("XÄß-Sphinx", font3, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font3, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("XÄß-Sphinx", font4, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "Native light typefaces");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("XÄß-Sphinx", font5, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font5, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("XÄß-Sphinx", font6, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font6, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("XÄß-Sphinx", font7, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font7, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("XÄß-Sphinx", font8, brush2, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font8, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "Simulated styles");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("XÄß-Sphinx", font8, brush, xPoint);
		gfx.DrawMeasureBox("XÄß-Sphinx", font8, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		EndBox(gfx);
	}
}
