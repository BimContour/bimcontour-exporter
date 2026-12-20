using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class FontFamilyConstructionSnippet : Snippet
{
	private const string Text = "Sphinx";

	public FontFamilyConstructionSnippet()
	{
		NoText = true;
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		new XFont("Segoe UI", 32.0, XFontStyleEx.Regular);
		new XFont("Segoe UI", 32.0, XFontStyleEx.Bold);
		new XFont("Segoe UI", 32.0, XFontStyleEx.Italic);
		new XFont("Segoe UI", 32.0, XFontStyleEx.BoldItalic);
		BeginBox(gfx, 1, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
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
