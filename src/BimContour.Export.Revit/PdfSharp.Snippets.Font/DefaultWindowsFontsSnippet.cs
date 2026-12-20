using PdfSharp.Drawing;
using PdfSharp.Internal;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class DefaultWindowsFontsSnippet : Snippet
{
	private const string Text = "Sphinx";

	private const string Text2 = "Sphinx abc test";

	private const double EmSize = 24.0;

	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	private const string FamilyName = "Segoe UI";

	public DefaultWindowsFontsSnippet()
	{
		Title = "Installed Font Selection";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XFont font = new XFont("Segoe UI", 24.0, XFontStyleEx.Regular, _fontOptions);
		XFont font2 = new XFont("Segoe UI", 24.0, XFontStyleEx.Bold, _fontOptions);
		XFont font3 = new XFont("Segoe UI", 24.0, XFontStyleEx.Italic, _fontOptions);
		XFont font4 = new XFont("Segoe UI", 24.0, XFontStyleEx.BoldItalic, _fontOptions);
		XFont font5 = new XFont("Segoe UI", 24.0, XFontStyleEx.Underline, _fontOptions);
		XFont font6 = new XFont("Segoe UI", 24.0, XFontStyleEx.Bold | XFontStyleEx.Strikeout, _fontOptions);
		XFont font7 = new XFont("Segoe UI", 24.0, XFontStyleEx.Italic | XFontStyleEx.Underline | XFontStyleEx.Strikeout, _fontOptions);
		XFont font8 = new XFont("Segoe UI", 24.0, XFontStyleEx.BoldItalic, _fontOptions);
		XFont font9 = FontsDevHelper.CreateSpecialFont("Segoe UI", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.BoldSimulation);
		XFont font10 = FontsDevHelper.CreateSpecialFont("Segoe UI", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.ItalicSimulation);
		XFont font11 = FontsDevHelper.CreateSpecialFont("Segoe UI", 24.0, XFontStyleEx.Regular, _fontOptions, XStyleSimulations.BoldItalicSimulation);
		BeginBox(gfx, 1, BoxOptions.Tile, "Native typefaces of Segoe UI");
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font2, XBrushes.DarkBlue, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font3, XBrushes.DarkBlue, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font4, XBrushes.DarkBlue, new XPoint(16.0, 128.0));
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "Segoe UI with simulated styles");
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font9, XBrushes.DarkBlue, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font10, XBrushes.DarkBlue, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font11, XBrushes.DarkBlue, new XPoint(16.0, 128.0));
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "Typefaces of Segoe UI");
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font2, XBrushes.DarkBlue, new XPoint(16.0, 64.0));
		gfx.DrawString("Sphinx", font3, XBrushes.DarkBlue, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font8, XBrushes.DarkBlue, new XPoint(16.0, 132.0));
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "Decoration of Segoe UI");
		gfx.DrawString("Sphinx", font5, XBrushes.DarkBlue, new XPoint(16.0, 32.0));
		gfx.DrawString("Sphinx", font6, XBrushes.DarkBlue, new XPoint(16.0, 64.0));
		gfx.WriteComment("fntItalicStrikeoutUnderline");
		gfx.DrawString("Sphinx", font7, XBrushes.DarkBlue, new XPoint(16.0, 96.0));
		gfx.DrawString("Sphinx", font8, XBrushes.DarkBlue, new XPoint(16.0, 132.0));
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile, "Segoe UI with measures");
		XPoint xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font2, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font2, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx", font3, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font3, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx", font4, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile, "Segoe UI with simulated styles & measures");
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx", font9, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font9, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx", font10, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font10, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx", font11, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx", font11, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx abc test", font, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx abc test", font2, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font2, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx abc test", font3, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font10, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx abc test", font4, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font4, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		xPoint = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx abc test", font, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font, xPoint);
		xPoint = new XPoint(16.0, 64.0);
		gfx.DrawString("Sphinx abc test", font9, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font9, xPoint);
		xPoint = new XPoint(16.0, 96.0);
		gfx.DrawString("Sphinx abc test", font10, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font10, xPoint);
		xPoint = new XPoint(16.0, 128.0);
		gfx.DrawString("Sphinx abc test", font11, XBrushes.DarkBlue, xPoint);
		gfx.DrawMeasureBox("Sphinx abc test", font11, xPoint);
		EndBox(gfx);
	}
}
