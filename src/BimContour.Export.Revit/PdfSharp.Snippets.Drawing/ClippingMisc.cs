using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ClippingMisc : Snippet
{
	public ClippingMisc()
	{
		Title = "Clipping Miscellaneous";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddPolygon(Snippet.GetPentagram(70.0, BoxCenter));
		gfx.IntersectClip(xGraphicsPath);
		for (int i = -50; (double)i < 194.0; i += 5)
		{
			gfx.DrawLine(XPens.DarkBlue, new XPoint(0.0, i - 50), new XPoint(224.0, i + 50));
		}
		for (int j = -50; (double)j < 274.0; j += 5)
		{
			gfx.DrawLine(XPens.DarkRed, new XPoint(j - 50, 0.0), new XPoint(j + 50, 144.0));
		}
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XGraphicsPath xGraphicsPath2 = new XGraphicsPath();
		xGraphicsPath2.AddPolygon(Snippet.GetPentagram(70.0, BoxCenter));
		XGraphicsContainer container = gfx.BeginContainer();
		gfx.IntersectClip(xGraphicsPath2);
		for (int k = -50; (double)k < 194.0; k += 5)
		{
			gfx.DrawLine(XPens.DarkBlue, new XPoint(0.0, k - 50), new XPoint(224.0, k + 50));
		}
		gfx.EndContainer(container);
		for (int l = 50; (double)l < 174.0; l += 10)
		{
			gfx.DrawLine(XPens.DarkRed, new XPoint(l, 108.0), new XPoint((double)l + 12.5, 144.0));
		}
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
