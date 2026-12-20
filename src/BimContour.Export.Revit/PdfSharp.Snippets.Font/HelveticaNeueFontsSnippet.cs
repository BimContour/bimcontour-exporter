using PdfSharp.Drawing;
using PdfSharp.Internal;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class HelveticaNeueFontsSnippet : Snippet
{
	private const string Text = "Sphinx";

	private const double EmSize = 24.0;

	private const string FamilyName = "Helvetica Neue";

	private const string FamilyNameLight = "Helvetica Neue Light";

	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	static HelveticaNeueFontsSnippet()
	{
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(32, 32, 32));
		XFont font = new XFont("Helvetica Neue", 24.0);
		XFont font2 = new XFont("Helvetica Neue", 24.0, XFontStyleEx.Bold);
		XFont font3 = new XFont("Helvetica Neue", 24.0, XFontStyleEx.Italic);
		new XFont("Helvetica Neue", 24.0, XFontStyleEx.Italic);
		XFont font4 = new XFont("Helvetica Neue", 24.0, XFontStyleEx.BoldItalic);
		XFont font5 = new XFont("Helvetica Neue Light", 24.0);
		XFont font6 = new XFont("Helvetica Neue Light", 24.0, XFontStyleEx.Bold);
		XFont font7 = new XFont("Helvetica Neue Light", 24.0, XFontStyleEx.Italic);
		new XFont("Helvetica Neue Light", 24.0, XFontStyleEx.BoldItalic);
		XFont font8 = FontsDevHelper.CreateSpecialFont("Helvetica Neue Light", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.None);
		XFont font9 = FontsDevHelper.CreateSpecialFont("Helvetica Neue Light", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.BoldSimulation);
		XFont font10 = FontsDevHelper.CreateSpecialFont("Helvetica Neue Light", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.ItalicSimulation);
		XFont font11 = FontsDevHelper.CreateSpecialFont("Helvetica Neue Light", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.BoldItalicSimulation);
		BeginBox(gfx, 1, BoxOptions.Tile, "Native regular typefaces");
		XPoint xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font2, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font2, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx", font3, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font3, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx", font4, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "Simulated styles");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font3, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font3, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font4, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "Native light typefaces");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font5, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font5, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font6, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font6, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx", font7, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font7, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx", font7, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font7, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "Simulated styles");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font8, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font8, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font9, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font9, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx", font10, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font10, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx", font11, brush, xPoint);
		gfx.DrawMeasureBox("Sphinx", font11, xPoint);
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
