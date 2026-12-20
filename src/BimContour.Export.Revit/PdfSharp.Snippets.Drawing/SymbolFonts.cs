using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class SymbolFonts : Snippet
{
	public SymbolFonts()
	{
		Title = "Symbol fonts";
		PathName = "snippets/drawing/text/SymbolFonts";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		if (!Capabilities.OperatingSystem.IsWindows)
		{
			return;
		}
		XFont font = new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/symbol.ttf")), 10.0);
		XFont font2 = new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/wingding.ttf")), 8.0);
		XFont font3 = new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/WINGDNG2.TTF")), 8.0);
		XFont font4 = new XFont(new XGlyphTypeface(XFontSource.CreateFromFile("c:/Windows/Fonts/WINGDNG3.TTF")), 8.0);
		BeginBox(gfx, 1, BoxOptions.Tile, "Symbol");
		gfx.DrawString("\uf079\uf0a7\uf0a8\uf0a9\uf0aa", font, XBrushes.DarkSlateGray, 10.0, 30.0);
		gfx.DrawString("y§\u00a8©ª", font, XBrushes.DarkSlateGray, 10.0, 50.0);
		XSize xSize = gfx.MeasureString("y§\u00a8©ª", font);
		gfx.DrawRectangle(XPens.Blue, 10.0, 50.0, xSize.Width, 0.0 - xSize.Height);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Fill, "All Symbols glyphs");
		double num = 10.0;
		double num2 = 10.0;
		double num3 = 2.0;
		double num4 = 18.0;
		for (int i = 32; i < 255; i++)
		{
			if (i == 127)
			{
				i += 34;
			}
			if (num + 15.0 > 224.0)
			{
				num = 10.0;
				num2 += num4;
			}
			string text = ((char)i).ToString();
			gfx.DrawString(text, font, XBrushes.DarkBlue, num, num2);
			num += gfx.MeasureString(text, font).Width + num3;
		}
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile, "Windings");
		string text2 = "\u008b\u008c\u008d\u008e\u008f\u0090\u0091\u0092\u0093\u0094";
		gfx.DrawString(text2, font2, XBrushes.DarkSlateGray, 10.0, 30.0);
		gfx.DrawMeasureBox(text2, font2, new XPoint(10.0, 30.0));
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Fill, "All Windings glyphs");
		double num5 = 10.0;
		double num6 = 15.0;
		double num7 = 1.0;
		double num8 = 15.0;
		for (int j = 32; j < 255; j++)
		{
			if (num5 + 15.0 > 224.0)
			{
				num5 = 10.0;
				num6 += num8;
			}
			string text3 = ((char)j).ToString();
			gfx.DrawString(text3, font2, XBrushes.DarkBlue, num5, num6);
			num5 += gfx.MeasureString(text3, font2).Width + num7;
		}
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Fill, "All Windings2 glyphs");
		double num9 = 10.0;
		double num10 = 15.0;
		double num11 = 1.0;
		double num12 = 15.0;
		for (int k = 32; k < 250; k++)
		{
			if (num9 + 15.0 > 224.0)
			{
				num9 = 10.0;
				num10 += num12;
			}
			string text4 = ((char)k).ToString();
			gfx.DrawString(text4, font3, XBrushes.DarkBlue, num9, num10);
			num9 += gfx.MeasureString(text4, font3).Width + num11;
		}
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Fill, "All Windings3 glyphs");
		double num13 = 10.0;
		double num14 = 15.0;
		double num15 = 1.0;
		double num16 = 15.0;
		for (int l = 32; l <= 240; l++)
		{
			if (num13 + 15.0 > 224.0)
			{
				num13 = 10.0;
				num14 += num16;
			}
			string text5 = ((char)l).ToString();
			gfx.DrawString(text5, font4, XBrushes.DarkBlue, num13, num14);
			num13 += gfx.MeasureString(text5, font4).Width + num15;
		}
		EndBox(gfx);
	}
}
