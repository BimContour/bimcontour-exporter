using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ShapeTypes : Snippet
{
	private static readonly XRect RectBig = new XRect(20.0, 20.0, 184.0, 104.0);

	public ShapeTypes()
	{
		Title = "Shape Types";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.DarkBlue, XBrushes.Yellow, RectBig);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawRoundedRectangle(XPens.DarkBlue, XBrushes.Yellow, RectBig, new XSize(40.0, 20.0));
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawEllipse(XPens.DarkBlue, XBrushes.Yellow, RectBig);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawPolygon(XPens.DarkBlue, XBrushes.Yellow, Snippet.GetPentagram(70.0, BoxCenter), XFillMode.Winding);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawClosedCurve(XPens.DarkBlue, XBrushes.Yellow, new XPoint[6]
		{
			new XPoint(20.0, 20.0),
			new XPoint(40.0, 60.0),
			new XPoint(80.0, 20.0),
			new XPoint(200.0, 100.0),
			new XPoint(100.0, 80.0),
			new XPoint(40.0, 100.0)
		});
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		gfx.DrawPie(XPens.DarkBlue, XBrushes.Yellow, RectBig, 0.0, -120.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		EndBox(gfx);
	}
}
