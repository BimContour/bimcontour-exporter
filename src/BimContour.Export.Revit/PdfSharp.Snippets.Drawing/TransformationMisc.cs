using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TransformationMisc : Snippet
{
	public TransformationMisc()
	{
		Title = "Transformation Miscellaneous";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XRect rect = new XRect(60.0, 44.0, 104.0, 56.0);
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(128, 255, 255, 0));
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(45.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(60.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(60.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.ScaleAtTransform(0.75, 0.25, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(10.0, 0.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.SkewAtTransform(0.0, -10.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
	}

	public void RenderPage2(XGraphics gfx)
	{
		new XRect(60.0, 44.0, 104.0, 56.0);
		XRect rect = new XRect(84.0, 44.0, 56.0, 56.0);
		XSolidBrush brush = new XSolidBrush(XColor.FromArgb(128, 255, 255, 0));
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(45.0, 0.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(0.0, 45.0, BoxCenter);
		gfx.DrawRectangle(XPens.DarkBlue, brush, rect);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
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
