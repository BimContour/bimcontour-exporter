using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class PathCurves : Snippet
{
	public PathCurves()
	{
		Title = "Path Curves";
		PathName = "snippets/drawing/paths/Curves";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		new XPen(XColors.DarkGreen, 1.0).DashStyle = XDashStyle.Dot;
		BeginBox(gfx, 1, BoxOptions.Tile);
		DrawArtBox(gfx);
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddArc(20.0, 20.0, 184.0, 104.0, 20.0, 70.0);
		gfx.DrawPath(XPens.DarkBlue, xGraphicsPath);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		DrawArtBox(gfx);
		XGraphicsPath xGraphicsPath2 = new XGraphicsPath();
		xGraphicsPath2.AddArc(20.0, 20.0, 184.0, 104.0, 20.0, 70.0);
		gfx.DrawPath(XPens.DarkBlue, xGraphicsPath2);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		DrawArtBox(gfx);
		XGraphicsPath xGraphicsPath3 = new XGraphicsPath();
		xGraphicsPath3.AddArc(new XPoint(60.0, 60.0), new XPoint(180.0, 120.0), new XSize(60.0, 50.0), 60.0, isLargeArg: false, XSweepDirection.Clockwise);
		gfx.DrawPath(XPens.DarkBlue, xGraphicsPath3);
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
