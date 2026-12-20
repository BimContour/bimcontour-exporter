using PdfSharp.Drawing;

namespace PdfSharp.Quality;

internal static class XGraphicsDevExtensions
{
	public static void DrawMeasureBox(this XGraphics gfx, string text, XFont font, XPoint pos)
	{
		XPen pen = new XPen(XColor.FromArgb(128, 255, 0, 0), 1.0);
		XSize size = gfx.MeasureString(text, font);
		int cellSpace = font.CellSpace;
		double height = font.GetHeight();
		_ = font.Height;
		font.FontFamily.GetEmHeight(font.Style);
		_ = font.CellAscent;
		int cellDescent = font.CellDescent;
		XPoint location = new XPoint(pos.X, pos.Y - size.Height + (double)cellDescent * height / (double)cellSpace);
		gfx.DrawRectangle(pen, new XRect(location, size));
		gfx.DrawLine(pen, pos.X + 0.5, pos.Y, pos.X + size.Width - 0.5, pos.Y);
	}
}
