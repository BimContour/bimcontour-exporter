using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class PlatformFontConstructionSnippet : Snippet
{
	private const string Text = "Sphinx";

	private const string Text2 = "Sphinx abc test";

	private const float EmSize = 24f;

	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	private const string FamilyName = "Segoe UI";

	public PlatformFontConstructionSnippet()
	{
		Title = "Installed Font Selection";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(160, 0, 0, 128));
		XFont font = new XFont("Segoe UI", 24.0, XFontStyleEx.Regular);
		XFont font2 = new XFont("Segoe UI", 24.0, XFontStyleEx.Bold);
		XFont font3 = new XFont("Segoe UI", 24.0, XFontStyleEx.Italic);
		XFont font4 = new XFont("Segoe UI", 24.0, XFontStyleEx.BoldItalic);
		XFont font5 = new XFont("Segoe UI Light", 24.0, XFontStyleEx.Regular);
		XFont font6 = new XFont("Segoe UI Light", 24.0, XFontStyleEx.Italic);
		XFont font7 = new XFont("Segoe UI Semilight", 24.0, XFontStyleEx.Regular);
		XFont font8 = new XFont("Segoe UI Semilight", 24.0, XFontStyleEx.Italic);
		XFont font9 = new XFont("Segoe UI Semibold", 24.0, XFontStyleEx.Regular);
		XFont font10 = new XFont("Segoe UI Semibold", 24.0, XFontStyleEx.Italic);
		XFont font11 = new XFont("Segoe UI Black", 24.0, XFontStyleEx.Regular);
		XFont font12 = new XFont("Segoe UI Black", 24.0, XFontStyleEx.Italic);
		XFont font13 = new XFont("Segoe Condensed", 24.0, XFontStyleEx.Regular);
		XFont font14 = new XFont("Segoe Condensed", 24.0, XFontStyleEx.Bold);
		XFont font15 = new XFont("Segoe Condensed", 24.0, XFontStyleEx.Italic);
		XFont font16 = new XFont("Segoe Condensed", 24.0, XFontStyleEx.BoldItalic);
		BeginBox(gfx, 1, BoxOptions.Tile, "light - semilight - regular");
		XPoint point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font5, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font7, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font, brush, point);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "italic");
		point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font6, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font8, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font3, brush, point);
		point.Y += 32.0;
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "semibold - bold - black");
		point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font9, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font2, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font11, brush, point);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "italic");
		point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font10, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font4, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font12, brush, point);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile, "regular,condensed - bold,condensed");
		point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font13, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font14, brush, point);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile, "italic (simulated)");
		point = new XPoint(16.0, 32.0);
		gfx.DrawString("Sphinx", font15, brush, point);
		point.Y += 32.0;
		gfx.DrawString("Sphinx", font16, brush, point);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		EndBox(gfx);
	}
}
