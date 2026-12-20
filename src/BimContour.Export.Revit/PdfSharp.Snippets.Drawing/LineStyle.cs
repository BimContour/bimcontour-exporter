using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class LineStyle : Snippet
{
	public LineStyle()
	{
		Title = "Line Style";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.DarkBlue, 1.0), 18.0, 18.0, 204.0, 18.0, 100.0, 100.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XPen xPen = new XPen(XColors.DarkBlue, 3.0);
		xPen.DashStyle = XDashStyle.Dash;
		gfx.DrawLine(xPen, 18.0, 18.0, 204.0, 18.0);
		xPen.DashStyle = XDashStyle.Dot;
		gfx.DrawLine(xPen, 18.0, 50.0, 204.0, 50.0);
		xPen.DashStyle = XDashStyle.DashDot;
		gfx.DrawLine(xPen, 18.0, 82.0, 204.0, 82.0);
		xPen.DashStyle = XDashStyle.DashDotDot;
		gfx.DrawLine(xPen, 18.0, 114.0, 204.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XPen xPen2 = new XPen(XColors.DarkBlue, 3.0);
		xPen2.DashPattern = new double[4] { 3.0, 1.0, 2.5, 1.5 };
		xPen2.Width = 7.0;
		xPen2.DashOffset = 1.0;
		gfx.DrawLine(xPen2, 18.0, 18.0, 204.0, 18.0);
		xPen2.DashOffset = 2.0;
		gfx.DrawLine(xPen2, 18.0, 50.0, 204.0, 50.0);
		xPen2.DashOffset = 4.0;
		gfx.DrawLine(xPen2, 18.0, 82.0, 204.0, 82.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Fill);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Fill);
		EndBox(gfx);
	}
}
