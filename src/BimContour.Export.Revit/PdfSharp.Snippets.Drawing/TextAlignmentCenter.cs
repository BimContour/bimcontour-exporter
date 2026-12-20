using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TextAlignmentCenter : Snippet
{
	private const string TestChars = " Îygp";

	private static readonly XFont Font = new XFont(Snippet.FontNameStd, 16.0);

	private static readonly XBrush Brush = XBrushes.Purple;

	private static readonly XRect RectCenterVLine = new XRect(0.0, 72.0, 224.0, 0.0);

	public TextAlignmentCenter()
	{
		Title = "Text Alignment Center";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx, highlightHorizontal: true);
		gfx.DrawString("BaseCent Îygp", Font, Brush, RectCenterVLine, XStringFormats.BaseLineCenter);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BaseCent Îygp", Font, Brush, BoxCenter, XStringFormats.BaseLineCenter);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("TopCent Îygp", Font, Brush, Snippet.RectBox, XStringFormats.TopCenter);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("TopCent Îygp", Font, Brush, BoxCenter, XStringFormats.TopCenter);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("CentCent Îygp", Font, Brush, Snippet.RectBox, XStringFormats.Center);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("CentCent Îygp", Font, Brush, BoxCenter, XStringFormats.Center);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("BottCent Îygp", Font, Brush, Snippet.RectBox, XStringFormats.BottomCenter);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BottCenter Îygp", Font, Brush, BoxCenter, XStringFormats.BottomCenter);
		EndBox(gfx);
	}
}
