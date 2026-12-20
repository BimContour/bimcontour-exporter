using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class PathWpf : Snippet
{
	public PathWpf()
	{
		Title = "Path WPF";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile, "CORE");
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddRectangle(20.0, 20.0, 184.0, 104.0);
		gfx.DrawPath(XPens.DarkBlue, XBrushes.DarkOrange, xGraphicsPath);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile, "WPF PathGeometry");
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "CORE");
		XGraphicsPath xGraphicsPath2 = new XGraphicsPath();
		xGraphicsPath2.AddPolygon(Snippet.GetPentagram(52.0, BoxCenter));
		xGraphicsPath2.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath2);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile, "WPF PathGeometry");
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
