using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class Surrogates : Snippet
{
	public Surrogates()
	{
		Title = "Surrogates";
		PathName = "snippets/drawing/text/Surrogates";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		if (Capabilities.OperatingSystem.IsWindows)
		{
			Cleanroom = true;
			IOUtility.EnsureAssets("fonts/Noto/Noto_Sans_TC/static/NotoSansTC-Regular.ttf");
			new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/seguiemj.ttf")), 10.0);
			XFont font = new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/simsunb.ttf")), 10.0);
			BeginBox(gfx, 2, BoxOptions.Fill, "'Hello World' Chinese");
			gfx.DrawString("世", font, XBrushes.DarkSlateGray, 10.0, 30.0);
			EndBox(gfx);
		}
	}
}
