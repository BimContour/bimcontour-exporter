using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TextMisc : Snippet
{
	public TextMisc()
	{
		Title = "Text Miscellaneous";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XPdfFontOptions pdfOptions = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular, pdfOptions);
		XFont font2 = new XFont("Segoe UI", 20.0, XFontStyleEx.Bold, pdfOptions);
		gfx.DrawString(string.Format("{0} (regular)", "Segoe UI"), font, XBrushes.DarkSlateGray, 0.0, 75.0);
		gfx.DrawString(string.Format("{0} (bold)", "Segoe UI"), font2, XBrushes.DarkSlateGray, 0.0, 112.5);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XPdfFontOptions pdfOptions2 = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font3 = new XFont(string.Format("{0} light", "Segoe UI"), 20.0, XFontStyleEx.Regular, pdfOptions2);
		XFont font4 = new XFont(string.Format("{0} semilight", "Segoe UI"), 20.0, XFontStyleEx.Regular, pdfOptions2);
		XFont font5 = new XFont(string.Format("{0}", "Segoe UI"), 20.0, XFontStyleEx.Regular, pdfOptions2);
		XFont font6 = new XFont(string.Format("{0} semibold", "Segoe UI"), 20.0, XFontStyleEx.Bold, pdfOptions2);
		XFont font7 = new XFont(string.Format("{0} black", "Segoe UI"), 20.0, XFontStyleEx.Bold, pdfOptions2);
		gfx.DrawString(string.Format("{0} light", "Segoe UI"), font3, XBrushes.DarkSlateGray, 0.0, 25.0);
		gfx.DrawString(string.Format("{0} semilight", "Segoe UI"), font4, XBrushes.DarkSlateGray, 0.0, 50.0);
		gfx.DrawString(string.Format("{0}", "Segoe UI"), font5, XBrushes.DarkSlateGray, 0.0, 75.0);
		gfx.DrawString(string.Format("{0} semibold", "Segoe UI"), font6, XBrushes.DarkSlateGray, 0.0, 100.0);
		gfx.DrawString(string.Format("{0} black", "Segoe UI"), font7, XBrushes.DarkSlateGray, 0.0, 125.0);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XPdfFontOptions pdfOptions3 = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font8 = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular, pdfOptions3);
		XFont font9 = new XFont("Segoe UI", 20.0, XFontStyleEx.Italic, pdfOptions3);
		XFont font10 = new XFont("Segoe UI", 20.0, XFontStyleEx.Underline, pdfOptions3);
		XFont font11 = new XFont("Segoe UI", 20.0, XFontStyleEx.Strikeout, pdfOptions3);
		XFont font12 = new XFont("Segoe UI", 20.0, XFontStyleEx.Italic | XFontStyleEx.Underline | XFontStyleEx.Strikeout, pdfOptions3);
		gfx.DrawString(string.Format("{0} (regular)", "Segoe UI"), font8, XBrushes.DarkSlateGray, 0.0, 25.0);
		gfx.DrawString(string.Format("{0} (italic)", "Segoe UI"), font9, XBrushes.DarkSlateGray, 0.0, 50.0);
		gfx.DrawString(string.Format("{0} (underline)", "Segoe UI"), font10, XBrushes.DarkSlateGray, 0.0, 75.0);
		gfx.DrawString(string.Format("{0} (strokeout)", "Segoe UI"), font11, XBrushes.DarkSlateGray, 0.0, 100.0);
		gfx.DrawString(string.Format("{0} (ita, und, str)", "Segoe UI"), font12, XBrushes.DarkSlateGray, 0.0, 125.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XPdfFontOptions pdfOptions4 = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont xFont = new XFont("Segoe UI", 80.0, XFontStyleEx.Regular, pdfOptions4);
		XSize xSize = gfx.MeasureString("Îygpq", xFont);
		double height = xFont.GetHeight();
		int lineSpacing = xFont.FontFamily.GetLineSpacing(XFontStyleEx.Regular);
		int cellAscent = xFont.FontFamily.GetCellAscent(XFontStyleEx.Regular);
		int cellDescent = xFont.FontFamily.GetCellDescent(XFontStyleEx.Regular);
		int num = lineSpacing - cellAscent - cellDescent;
		double num2 = height * (double)cellAscent / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.Bisque, 20.0, 100.0 - num2, xSize.Width, num2);
		double num3 = height * (double)cellDescent / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.LightGreen, 20.0, 100.0, xSize.Width, num3);
		double height2 = height * (double)num / (double)lineSpacing;
		gfx.DrawRectangle(XBrushes.Yellow, 20.0, 100.0 + num3, xSize.Width, height2);
		XColor darkSlateBlue = XColors.DarkSlateBlue;
		darkSlateBlue.A = 0.6;
		gfx.DrawString("Îygpq", xFont, new XSolidBrush(darkSlateBlue), 20.0, 100.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XPdfFontOptions pdfOptions5 = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font13 = new XFont("Segoe UI", 16.0, XFontStyleEx.Regular, pdfOptions5);
		gfx.DrawString("äöüßÄÖÜéèêÉÈÊ€", font13, XBrushes.Black, 0.0, 25.0);
		gfx.DrawString("ÆĈƉəΘЖԄᴓᶌḙἒ‼₫℗⅜←∙√○Ⱨ", font13, XBrushes.Black, 0.0, 50.0);
		gfx.DrawString("aːa\u02d3aˉaʿa\u02d8a\u0303a\u0304a\u035caa\u0355a\ufe22a", font13, XBrushes.Black, 0.0, 75.0);
		EndBox(gfx);
	}
}
