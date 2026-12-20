using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class ExoticFontResolverSnippet : Snippet
{
	public ExoticFontResolverSnippet()
	{
		PdfSharpCore.ResetFontManagement();
		GlobalFontSettings.FontResolver = new ExoticFontsFontResolver();
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XPdfFontOptions winAnsiDefault = XPdfFontOptions.WinAnsiDefault;
		new XFont("Times New Roman", 16.0, XFontStyleEx.Regular, winAnsiDefault);
		XFont font = new XFont("Oblivious", 16.0, XFontStyleEx.Regular, winAnsiDefault);
		XFont font2 = new XFont("XFiles", 16.0, XFontStyleEx.Regular, winAnsiDefault);
		XFont font3 = new XFont("Oblivious", 16.0, XFontStyleEx.Italic, winAnsiDefault);
		XFont font4 = new XFont("XFiles", 16.0, XFontStyleEx.Italic, winAnsiDefault);
		string text = "Sphinx ";
		double x = 40.0;
		double num = 50.0;
		double num2 = 35.0;
		gfx.DrawString(text + "(Oblivious - regular)", font, XBrushes.Black, x, num);
		num += num2;
		gfx.DrawString(text + "(Oblivious - italic simulated)", font3, XBrushes.Black, x, num);
		num += num2;
		gfx.DrawString(text + "(X-Files - regular)", font2, XBrushes.Black, x, num);
		num += num2;
		gfx.DrawString(text + "(X-Files - italic simulated)", font4, XBrushes.Black, x, num);
	}
}
