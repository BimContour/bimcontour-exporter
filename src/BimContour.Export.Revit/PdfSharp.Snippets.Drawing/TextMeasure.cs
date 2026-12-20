using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TextMeasure : Snippet
{
	public TextMeasure()
	{
		Title = "Text Measure";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XFont xFont = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular);
		_ = xFont.Metrics.Ascent;
		new XFont("Segoe UI", 20.0, XFontStyleEx.Bold);
		XSize xSize = gfx.MeasureString("WogÜ", xFont);
		XPoint xPoint = new XPoint(60.0, 80.0);
		gfx.DrawLine(XPens.DarkGreen, xPoint, new XPoint(xPoint.X + xSize.Width, xPoint.Y));
		gfx.DrawString("WogÜ", xFont, XBrushes.DarkGray, xPoint);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XFont xFont2 = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular);
		_ = xFont2.Metrics.Ascent;
		new XFont("Segoe UI", 20.0, XFontStyleEx.Bold);
		XSize xSize2 = gfx.MeasureString(" WogÜ ", xFont2);
		XPoint xPoint2 = new XPoint(60.0, 80.0);
		gfx.DrawLine(XPens.DarkGreen, xPoint2, new XPoint(xPoint2.X + xSize2.Width, xPoint2.Y));
		gfx.DrawString(" WogÜ ", xFont2, XBrushes.DarkGray, xPoint2);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XPdfFontOptions pdfOptions = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular, pdfOptions);
		XFont font2 = new XFont("Segoe UI", 20.0, XFontStyleEx.Italic, pdfOptions);
		XFont font3 = new XFont("Segoe UI", 20.0, XFontStyleEx.Underline, pdfOptions);
		XFont font4 = new XFont("Segoe UI", 20.0, XFontStyleEx.Strikeout, pdfOptions);
		XFont font5 = new XFont("Segoe UI", 20.0, XFontStyleEx.Italic | XFontStyleEx.Underline | XFontStyleEx.Strikeout, pdfOptions);
		gfx.DrawString(string.Format("{0} (regular)", "Segoe UI"), font, XBrushes.DarkSlateGray, 0.0, 25.0);
		gfx.DrawString(string.Format("{0} (italic)", "Segoe UI"), font2, XBrushes.DarkSlateGray, 0.0, 50.0);
		gfx.DrawString(string.Format("{0} (underline)", "Segoe UI"), font3, XBrushes.DarkSlateGray, 0.0, 75.0);
		gfx.DrawString(string.Format("{0} (strokeout)", "Segoe UI"), font4, XBrushes.DarkSlateGray, 0.0, 100.0);
		gfx.DrawString(string.Format("{0} (ita, und, str)", "Segoe UI"), font5, XBrushes.DarkSlateGray, 0.0, 125.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XPdfFontOptions pdfOptions2 = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont xFont3 = new XFont("Segoe UI", 80.0, XFontStyleEx.Regular, pdfOptions2);
		XSize xSize3 = gfx.MeasureString("Îygpq", xFont3);
		double height = xFont3.GetHeight();
		int lineSpacing = xFont3.FontFamily.GetLineSpacing(XFontStyleEx.Regular);
		int cellAscent = xFont3.FontFamily.GetCellAscent(XFontStyleEx.Regular);
		int cellDescent = xFont3.FontFamily.GetCellDescent(XFontStyleEx.Regular);
		int num = lineSpacing - cellAscent - cellDescent;
		double num2 = height * (double)cellAscent / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.Bisque, 20.0, 100.0 - num2, xSize3.Width, num2);
		double num3 = height * (double)cellDescent / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.LightGreen, 20.0, 100.0, xSize3.Width, num3);
		double height2 = height * (double)num / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.Yellow, 20.0, 100.0 + num3, xSize3.Width, height2);
		XColor darkSlateBlue = XColors.DarkSlateBlue;
		darkSlateBlue.A = 0.6;
		gfx.DrawString("Îygpq", xFont3, new XSolidBrush(darkSlateBlue), 20.0, 100.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		EndBox(gfx);
	}
}
