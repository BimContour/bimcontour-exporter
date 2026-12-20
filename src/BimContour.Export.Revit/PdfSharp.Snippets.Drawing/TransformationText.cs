using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TransformationText : Snippet
{
	public TransformationText()
	{
		Title = "Transformation of Text";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XPdfFontOptions pdfOptions = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font = new XFont("Segoe UI", 24.0, XFontStyleEx.Regular, pdfOptions);
		XSolidBrush darkBlue = XBrushes.DarkBlue;
		XPen pen = new XPen(XColors.Black, 3.0);
		XPoint[] array = new XPoint[3]
		{
			new XPoint(24.0, 24.0),
			new XPoint(24.0, 120.0),
			new XPoint(180.0, 120.0)
		};
		XPoint point = array[1];
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawLines(pen, array);
		gfx.DrawLines(XPens.Firebrick, array);
		gfx.DrawString("ABCxyz", font, darkBlue, array[1]);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawLines(pen, array);
		gfx.TranslateTransform(30.0, -20.0);
		gfx.DrawLines(XPens.Firebrick, array);
		gfx.DrawString("ABCxyz", font, darkBlue, array[1]);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawLines(pen, array);
		gfx.ScaleAtTransform(1.3, 1.2, point.X, point.Y);
		gfx.DrawLines(XPens.Firebrick, array);
		gfx.DrawString("ABCxyz", font, darkBlue, array[1]);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawLines(pen, array);
		gfx.RotateAtTransform(-45.0, point);
		gfx.DrawLines(XPens.Firebrick, array);
		gfx.DrawString("ABCxyz", font, darkBlue, array[1]);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawLines(pen, array);
		gfx.SkewAtTransform(-30.0, -20.0, point.X, point.Y);
		gfx.DrawLines(XPens.Firebrick, array);
		gfx.DrawString("ABCxyz", font, darkBlue, array[1]);
		EndBox(gfx);
	}

	private static void DrawAxes(XGraphics gfx, XPen pen, XPoint origin, double length)
	{
		gfx.DrawLines(pen, origin.X, origin.Y - length, origin.X, origin.Y, origin.X + length, origin.Y);
	}
}
