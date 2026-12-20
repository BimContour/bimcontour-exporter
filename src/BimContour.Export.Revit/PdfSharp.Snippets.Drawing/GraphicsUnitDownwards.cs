using PdfSharp.Drawing;

namespace PdfSharp.Snippets.Drawing;

internal class GraphicsUnitDownwards : GraphicsUnitBase
{
	public GraphicsUnitDownwards()
	{
		Title = "Graphics Unit";
		PathName = "snippets/drawing/graphics/GraphicsUnit-Downwards";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		gfx.DrawLine(XPens.Red, 0.0, 0.0, 100.0, 100.0);
		gfx.DrawRectangle(XPens.DarkBlue, 200.0, 200.0, 50.0, 50.0);
		gfx.DrawString("Hello, 10pt", font10ptinPP, XBrushes.Black, 50.0, 100.0);
		EndPdfPage();
		gfx = BeginPdfPage(XUnit.FromPoint(360.0), XUnit.FromPoint(480.0), XGraphicsUnit.Point);
		gfx.DrawLine(XPens.Red, 0.0, 0.0, 100.0, 100.0);
		gfx.DrawString("Hello, 10pt", font10pt, XBrushes.Black, 10.0, 80.0);
		EndPdfPage();
		gfx = BeginPdfPage(XUnit.FromPoint(360.0), XUnit.FromPoint(480.0), XGraphicsUnit.Millimeter);
		gfx.DrawLine(XPens.Red, 0.0, 0.0, 100.0, 100.0);
		gfx.DrawRectangle(XPens.DarkBlue, 70.0, 120.0, 30.0, 30.0);
		gfx.DrawString("Hello, 10pt", font10ptInMM, XBrushes.Black, 10.0, 80.0);
		EndPdfPage();
		gfx = BeginPdfPage(XUnit.FromPoint(360.0), XUnit.FromPoint(480.0), XGraphicsUnit.Centimeter);
		XPen pen = new XPen(XColors.Red, 0.1);
		gfx.DrawLine(XPens.Red, 0.0, 0.0, 10.0, 10.0);
		gfx.DrawRectangle(pen, 7.0, 12.0, 3.0, 3.0);
		gfx.DrawString("Hello, 10pt", font10ptInCM, XBrushes.Black, 1.0, 8.0);
		EndPdfPage();
	}
}
