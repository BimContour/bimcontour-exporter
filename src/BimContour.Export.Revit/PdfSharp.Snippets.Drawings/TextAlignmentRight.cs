using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawings;

internal class TextAlignmentRight : Snippet
{
	private const string TestChars = " Îygp";

	private static readonly XFont Font = new XFont("Segoe UI", 16.0);

	private static readonly XBrush Brush = XBrushes.Purple;

	private static readonly XRect RectCenterVLine = new XRect(0.0, 72.0, 224.0, 0.0);

	public TextAlignmentRight()
	{
		Title = "Text Alignment Right";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx, highlightHorizontal: true);
		gfx.DrawString("BaseRight Îygp", Font, Brush, RectCenterVLine, XStringFormats.BaseLineRight);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BaseRight Îygp", Font, Brush, BoxCenter, XStringFormats.BaseLineRight);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("TopRight Îygp", Font, Brush, Snippet.RectBox, XStringFormats.TopRight);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("TopRight Îygp", Font, Brush, BoxCenter, XStringFormats.TopRight);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("CentRight Îygp", Font, Brush, Snippet.RectBox, XStringFormats.CenterRight);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("CentRight Îygp", Font, Brush, BoxCenter, XStringFormats.CenterRight);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("BottRight Îygp", Font, Brush, Snippet.RectBox, XStringFormats.BottomRight);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BottRight Îygp", Font, Brush, BoxCenter, XStringFormats.BottomRight);
		EndBox(gfx);
	}
}
