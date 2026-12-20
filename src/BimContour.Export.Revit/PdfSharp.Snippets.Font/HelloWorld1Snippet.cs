using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class HelloWorld1Snippet : Snippet
{
	private const string Text = "Sphinx";

	private const string Text2 = "Sphinx abc test";

	private const double EmSize = 24.0;

	private readonly XPdfFontOptions _fontOptions = new XPdfFontOptions(PdfFontEncoding.WinAnsi);

	private static IFontResolver fs = new SegoeWpFontResolver();

	private const string FamilyName = "Segoe WP";

	public HelloWorld1Snippet()
	{
		NoText = true;
		Title = "Installed Font Selection";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		GlobalFontSettings.FontResolver = fs;
		XFont font = new XFont("Segoe WP", 24.0, XFontStyleEx.Regular, _fontOptions);
		BeginBox(gfx, 1, BoxOptions.Tile, "Native typefaces of Segoe WP");
		gfx.DrawString("Sphinx", font, XBrushes.DarkBlue, new XPoint(16.0, 32.0));
		EndBox(gfx);
	}
}
