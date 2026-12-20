using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawings;

internal class BrushTypes : Snippet
{
	private static readonly XRect RectBig = new XRect(20.0, 20.0, 184.0, 104.0);

	private static readonly XRect RectSmall = new XRect(50.0, 50.0, 124.0, 44.0);

	public BrushTypes()
	{
		Title = "Brush Types";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XPen black = XPens.Black;
		XSolidBrush blue = XBrushes.Blue;
		gfx.DrawRectangle(black, blue, RectBig);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XPen black2 = XPens.Black;
		int num = 100;
		XPoint xPoint = new XPoint(40 + num, 40.0);
		XPoint xPoint2 = new XPoint(70 + num, 90.0);
		XLinearGradientBrush brush = new XLinearGradientBrush(xPoint, xPoint2, XColors.Red, XColors.Blue);
		gfx.DrawRectangle(black2, brush, RectBig);
		gfx.DrawLine(XPens.Lime, xPoint, xPoint2);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XPen black3 = XPens.Black;
		XLinearGradientBrush brush2 = new XLinearGradientBrush(RectSmall, XColors.Red, XColors.Blue, XLinearGradientMode.ForwardDiagonal);
		gfx.DrawRectangle(black3, brush2, RectBig);
		gfx.DrawRectangle(XPens.Lime, RectSmall);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XPen black4 = XPens.Black;
		XLinearGradientBrush brush3 = new XLinearGradientBrush(RectSmall, XColors.Red, XColors.Blue, XLinearGradientMode.BackwardDiagonal);
		gfx.DrawRectangle(black4, brush3, RectBig);
		gfx.DrawRectangle(XPens.Lime, RectSmall);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XPen black5 = XPens.Black;
		XLinearGradientBrush brush4 = new XLinearGradientBrush(RectSmall, XColors.Red, XColors.Blue, XLinearGradientMode.Horizontal);
		gfx.DrawRectangle(black5, brush4, RectBig);
		gfx.DrawRectangle(XPens.Lime, RectSmall);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XPen black6 = XPens.Black;
		XLinearGradientBrush brush5 = new XLinearGradientBrush(RectSmall, XColors.Red, XColors.Blue, XLinearGradientMode.Vertical);
		gfx.DrawRectangle(black6, brush5, RectBig);
		gfx.DrawRectangle(XPens.Lime, RectSmall);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		gfx.RotateAtTransform(15.0, BoxCenter);
		XPen black7 = XPens.Black;
		int num2 = 100;
		XPoint xPoint3 = new XPoint(40 + num2, 40.0);
		XPoint xPoint4 = new XPoint(70 + num2, 90.0);
		XLinearGradientBrush brush6 = new XLinearGradientBrush(xPoint3, xPoint4, XColors.Red, XColors.Blue);
		gfx.DrawRectangle(black7, brush6, RectBig);
		gfx.DrawLine(XPens.Lime, xPoint3, xPoint4);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		gfx.RotateAtTransform(15.0, BoxCenter);
		XPen black8 = XPens.Black;
		XLinearGradientBrush brush7 = new XLinearGradientBrush(RectSmall, XColors.Red, XColors.Blue, XLinearGradientMode.BackwardDiagonal);
		gfx.DrawRectangle(black8, brush7, RectBig);
		gfx.DrawRectangle(XPens.Lime, RectSmall);
		EndBox(gfx);
	}
}
