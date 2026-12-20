using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawings;

internal class TextAlignmentLeft : Snippet
{
	private const string TestChars = " Îygp";

	private static readonly XFont Font = new XFont("Segoe UI", 16.0);

	private static readonly XBrush Brush = XBrushes.Purple;

	private static readonly XRect RectCenterVLine = new XRect(0.0, 72.0, 224.0, 0.0);

	public TextAlignmentLeft()
	{
		Title = "Text Alignment Left";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx, highlightHorizontal: true);
		gfx.DrawString("BaseLeft Îygp", Font, Brush, RectCenterVLine, XStringFormats.BaseLineLeft);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BaseLeft Îygp", Font, Brush, BoxCenter, XStringFormats.BaseLineLeft);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("TopLeft Îygp", Font, Brush, Snippet.RectBox, XStringFormats.TopLeft);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("TopLeft Îygp", Font, Brush, BoxCenter, XStringFormats.TopLeft);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("CentLeft Îygp", Font, Brush, Snippet.RectBox, XStringFormats.CenterLeft);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("CentLeft Îygp", Font, Brush, BoxCenter, XStringFormats.CenterLeft);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		gfx.DrawString("BottLeft Îygp", Font, Brush, Snippet.RectBox, XStringFormats.BottomLeft);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		Snippet.DrawAlignmentGrid(gfx);
		Snippet.DrawCenterPoint(gfx);
		gfx.DrawString("BottLeft Îygp", Font, Brush, BoxCenter, XStringFormats.BottomLeft);
		EndBox(gfx);
	}
}
