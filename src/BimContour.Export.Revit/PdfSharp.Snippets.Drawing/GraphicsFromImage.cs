using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class GraphicsFromImage : Snippet
{
	public GraphicsFromImage()
	{
		Title = "CMYK Colors";
	}

	public XRect GetDeciRect(int i)
	{
		double num = (double)i * 224.0 / 10.0;
		double num2 = (double)(i + 1) * 224.0 / 10.0;
		return new XRect(num, 0.0, num2 - num, 144.0);
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int i = 0; i < 10; i++)
		{
			XRect deciRect = GetDeciRect(i);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)i / 9f, 0.0, 0.0, 0.0, 0.0)), deciRect);
		}
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int j = 0; j < 10; j++)
		{
			XRect deciRect2 = GetDeciRect(j);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)j / 9f, 0.0, 0.0, 1.0, 0.0)), deciRect2);
		}
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int k = 0; k < 10; k++)
		{
			XRect deciRect3 = GetDeciRect(k);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)k / 9f, 1.0, 0.0, 0.0, 0.0)), deciRect3);
		}
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int l = 0; l < 10; l++)
		{
			XRect deciRect4 = GetDeciRect(l);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)l / 9f, 1.0, 0.0, 1.0, 0.0)), deciRect4);
		}
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int m = 0; m < 10; m++)
		{
			XRect deciRect5 = GetDeciRect(m);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)m / 9f, 0.0, 1.0, 0.0, 0.0)), deciRect5);
		}
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int n = 0; n < 10; n++)
		{
			XRect deciRect6 = GetDeciRect(n);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)n / 9f, 0.0, 1.0, 1.0, 0.0)), deciRect6);
		}
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int num = 0; num < 10; num++)
		{
			XRect deciRect7 = GetDeciRect(num);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)num / 9f, 1.0, 1.0, 0.0, 0.0)), deciRect7);
		}
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		gfx.DrawLines(new XPen(XColors.Black, 1.0), 0.0, 0.0, 224.0, 144.0);
		for (int num2 = 0; num2 < 10; num2++)
		{
			XRect deciRect8 = GetDeciRect(num2);
			gfx.DrawRectangle(new XSolidBrush(XColor.FromCmyk((float)num2 / 9f, 0.0, 0.0, 0.0, 1.0)), deciRect8);
		}
		EndBox(gfx);
	}
}
