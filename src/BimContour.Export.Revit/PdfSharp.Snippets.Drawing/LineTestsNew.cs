using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class LineTestsNew : Snippet
{
	public LineTestsNew()
	{
		Title = "Line Types";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawLine(XPens.Black, new XPoint(60.0, 20.0), new XPoint(160.0, 120.0));
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawLines(XPens.Black, new XPoint[3]
		{
			new XPoint(60.0, 20.0),
			new XPoint(160.0, 120.0),
			new XPoint(160.0, 20.0)
		});
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawBezier(XPens.Black, new XPoint(60.0, 20.0), new XPoint(60.0, 120.0), new XPoint(160.0, 20.0), new XPoint(160.0, 120.0));
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawBeziers(XPens.Black, new XPoint[7]
		{
			new XPoint(160.0, 20.0),
			new XPoint(310.0, -30.0),
			new XPoint(-90.0, 170.0),
			new XPoint(60.0, 120.0),
			new XPoint(20.0, 120.0),
			new XPoint(60.0, 20.0),
			new XPoint(20.0, 20.0)
		});
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawCurve(XPens.Black, new XPoint[4]
		{
			new XPoint(60.0, 20.0),
			new XPoint(60.0, 120.0),
			new XPoint(160.0, 20.0),
			new XPoint(160.0, 120.0)
		});
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		gfx.DrawArc(XPens.Black, new XRect(new XPoint(20.0, 20.0), new XPoint(200.0, 120.0)), 0.0, 135.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		EndBox(gfx);
	}
}
