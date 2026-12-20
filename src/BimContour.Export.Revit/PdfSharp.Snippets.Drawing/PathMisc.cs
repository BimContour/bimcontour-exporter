using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class PathMisc : Snippet
{
	public PathMisc()
	{
		Title = "Path Miscellaneous";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddLine(new XPoint(20.0, 120.0), new XPoint(80.0, 120.0));
		xGraphicsPath.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath.AddArc(new XRect(100.0, 20.0, 80.0, 100.0), 0.0, -60.0);
		xGraphicsPath.AddBezier(new XPoint(130.0, 20.0), new XPoint(100.0, 20.0), new XPoint(130.0, 50.0), new XPoint(100.0, 50.0));
		xGraphicsPath.AddCurve(new XPoint[4]
		{
			new XPoint(90.0, 40.0),
			new XPoint(60.0, 40.0),
			new XPoint(90.0, 10.0),
			new XPoint(60.0, 10.0)
		});
		xGraphicsPath.AddRectangle(50.0, 50.0, 15.0, 10.0);
		gfx.DrawPath(XPens.Black, xGraphicsPath);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath2 = new XGraphicsPath();
		xGraphicsPath2.AddLine(new XPoint(20.0, 120.0), new XPoint(80.0, 120.0));
		xGraphicsPath2.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath2.AddArc(new XRect(100.0, 20.0, 80.0, 100.0), 0.0, -60.0);
		xGraphicsPath2.AddBezier(new XPoint(130.0, 20.0), new XPoint(100.0, 20.0), new XPoint(130.0, 50.0), new XPoint(100.0, 50.0));
		xGraphicsPath2.AddCurve(new XPoint[4]
		{
			new XPoint(90.0, 40.0),
			new XPoint(60.0, 40.0),
			new XPoint(90.0, 10.0),
			new XPoint(60.0, 10.0)
		});
		xGraphicsPath2.CloseFigure();
		xGraphicsPath2.AddRectangle(50.0, 50.0, 15.0, 10.0);
		xGraphicsPath2.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath2);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath3 = new XGraphicsPath();
		xGraphicsPath3.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddLine(new XPoint(60.0, 100.0), new XPoint(80.0, 120.0));
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddLine(new XPoint(140.0, 100.0), new XPoint(160.0, 120.0));
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath3.CloseFigure();
		xGraphicsPath3.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
		xGraphicsPath3.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath3);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath4 = new XGraphicsPath();
		xGraphicsPath4.AddLine(new XPoint(20.0, 100.0), new XPoint(40.0, 120.0));
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddRectangle(60.0, 100.0, 20.0, 20.0);
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddLine(new XPoint(100.0, 100.0), new XPoint(120.0, 120.0));
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddPolygon(new XPoint[3]
		{
			new XPoint(140.0, 100.0),
			new XPoint(180.0, 100.0),
			new XPoint(160.0, 120.0)
		});
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddBezier(new XPoint(160.0, 60.0), new XPoint(140.0, 70.0), new XPoint(180.0, 70.0), new XPoint(160.0, 80.0));
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddEllipse(170.0, 60.0, 40.0, 20.0);
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddRoundedRectangle(110.0, 10.0, 40.0, 20.0, 8.0, 16.0);
		xGraphicsPath4.CloseFigure();
		xGraphicsPath4.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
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
		xGraphicsPath5.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath5.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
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
		xGraphicsPath6.AddEllipse(170.0, 60.0, 40.0, 20.0);
		xGraphicsPath6.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath6.AddRoundedRectangle(110.0, 10.0, 40.0, 20.0, 8.0, 16.0);
		xGraphicsPath6.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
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
		xGraphicsPath7.AddLine(new XPoint(160.0, 80.0), new XPoint(190.0, 50.0));
		xGraphicsPath7.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath7.AddLine(new XPoint(190.0, 10.0), new XPoint(90.0, 20.0));
		xGraphicsPath7.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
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
		xGraphicsPath8.AddLine(new XPoint(160.0, 80.0), new XPoint(190.0, 80.0));
		xGraphicsPath8.AddEllipse(170.0, 60.0, 40.0, 20.0);
		xGraphicsPath8.AddLine(new XPoint(190.0, 60.0), new XPoint(190.0, 50.0));
		xGraphicsPath8.AddCurve(new XPoint[4]
		{
			new XPoint(190.0, 50.0),
			new XPoint(170.0, 30.0),
			new XPoint(210.0, 30.0),
			new XPoint(190.0, 10.0)
		});
		xGraphicsPath8.AddLine(new XPoint(190.0, 10.0), new XPoint(150.0, 20.0));
		xGraphicsPath8.AddRoundedRectangle(110.0, 10.0, 40.0, 20.0, 8.0, 16.0);
		xGraphicsPath8.AddLine(new XPoint(110.0, 20.0), new XPoint(90.0, 20.0));
		xGraphicsPath8.AddLine(new XPoint(90.0, 20.0), new XPoint(70.0, 40.0));
		xGraphicsPath8.FillMode = XFillMode.Alternate;
		gfx.DrawPath(XPens.Black, XBrushes.Gray, xGraphicsPath8);
		EndBox(gfx);
	}
}
