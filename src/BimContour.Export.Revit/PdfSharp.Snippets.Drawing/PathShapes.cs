using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class PathShapes : Snippet
{
	public PathShapes()
	{
		Title = "Path Shapes";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddRectangle(20.0, 20.0, 184.0, 104.0);
		gfx.DrawPath(XPens.DarkBlue, XBrushes.DarkOrange, xGraphicsPath);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath2 = new XGraphicsPath();
		xGraphicsPath2.AddEllipse(20.0, 20.0, 184.0, 104.0);
		gfx.DrawPath(XPens.DarkBlue, XBrushes.DarkOrange, xGraphicsPath2);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath3 = new XGraphicsPath();
		xGraphicsPath3.AddPolygon(Snippet.GetPentagram(52.0, BoxCenter));
		xGraphicsPath3.FillMode = XFillMode.Winding;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath3);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath4 = new XGraphicsPath();
		xGraphicsPath4.AddPolygon(Snippet.GetPentagram(52.0, BoxCenter));
		xGraphicsPath4.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath4);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath5 = new XGraphicsPath();
		xGraphicsPath5.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath5.AddLine(new XPoint(60.0, 100.0), new XPoint(80.0, 120.0));
		xGraphicsPath5.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath5.AddLine(new XPoint(140.0, 100.0), new XPoint(160.0, 120.0));
		xGraphicsPath5.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath5.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath5);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath6 = new XGraphicsPath();
		xGraphicsPath6.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath6.AddRectangle(60.0, 100.0, 20.0, 20.0);
		xGraphicsPath6.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath6.AddPolygon(new XPoint[3]
		{
			new XPoint(140.0, 100.0),
			new XPoint(180.0, 100.0),
			new XPoint(160.0, 120.0)
		});
		xGraphicsPath6.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath6.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath6);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath7 = new XGraphicsPath();
		xGraphicsPath7.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath7.AddLine(new XPoint(40.0, 120.0), new XPoint(60.0, 100.0));
		xGraphicsPath7.AddLine(new XPoint(60.0, 100.0), new XPoint(80.0, 120.0));
		xGraphicsPath7.AddLine(new XPoint(80.0, 120.0), new XPoint(100.0, 100.0));
		xGraphicsPath7.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath7.AddLine(new XPoint(120.0, 120.0), new XPoint(140.0, 100.0));
		xGraphicsPath7.AddLine(new XPoint(140.0, 100.0), new XPoint(160.0, 120.0));
		xGraphicsPath7.AddLine(new XPoint(160.0, 120.0), new XPoint(160.0, 60.0));
		xGraphicsPath7.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath7.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath7);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath8 = new XGraphicsPath();
		xGraphicsPath8.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath8.AddLine(new XPoint(40.0, 120.0), new XPoint(60.0, 100.0));
		xGraphicsPath8.AddRectangle(60.0, 100.0, 20.0, 20.0);
		xGraphicsPath8.AddLine(new XPoint(80.0, 120.0), new XPoint(100.0, 100.0));
		xGraphicsPath8.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath8.AddLine(new XPoint(120.0, 120.0), new XPoint(140.0, 100.0));
		xGraphicsPath8.AddPolygon(new XPoint[3]
		{
			new XPoint(140.0, 100.0),
			new XPoint(180.0, 100.0),
			new XPoint(160.0, 120.0)
		});
		xGraphicsPath8.AddLine(new XPoint(160.0, 120.0), new XPoint(160.0, 60.0));
		xGraphicsPath8.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath8.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath8);
		EndBox(gfx);
	}
}
