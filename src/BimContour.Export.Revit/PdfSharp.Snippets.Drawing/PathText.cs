using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class PathText : Snippet
{
	private const string TestChars = " Îygp";

	private static readonly XRect RectCenterVLine = new XRect(0.0, 72.0, 224.0, 0.0);

	public PathText()
	{
		Title = "Text as Path";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		DrawNotSupportedFeature(gfx);
		EndBox(gfx);
	}
}
