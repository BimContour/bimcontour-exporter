using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class SegoeWpFontResolverSnippet : Snippet
{
	public SegoeWpFontResolverSnippet()
	{
		PdfSharpCore.ResetFontManagement();
		GlobalFontSettings.FontResolver = new SegoeWpFontResolver();
		NoText = true;
		Title = "SegoeWpFontResolverSnippet";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		XPdfFontOptions winAnsiDefault = XPdfFontOptions.WinAnsiDefault;
		XFont font = new XFont("Times New Roman", 16.0, XFontStyleEx.Regular, winAnsiDefault);
		XFont font2 = new XFont("Segoe WP Semilight", 16.0, XFontStyleEx.Regular, winAnsiDefault);
		string text = "Sphinx ";
		double x = 40.0;
		double num = 50.0;
		double num2 = 35.0;
		gfx.DrawString(text + "(Segoe WP Light - regular) - ϰ", font, XBrushes.Black, x, num);
		num += num2;
		gfx.DrawString(text + "(Segoe WP Semilight - regular)", font2, XBrushes.Black, x, num);
		num += num2;
	}
}
