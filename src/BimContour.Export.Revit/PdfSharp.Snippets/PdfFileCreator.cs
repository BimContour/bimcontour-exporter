using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using PdfSharp.Quality;

namespace PdfSharp.Snippets;

internal class PdfFileCreator : Snippet
{
	public PdfFileCreator()
	{
		Title = "PDF files with lots of pages";
	}

	public void AddPages(PdfDocument document, int count)
	{
		for (int i = 0; i < count; i++)
		{
			AddPage(document);
		}
	}

	public void AddPage(PdfDocument document)
	{
		PdfPage pdfPage = document.AddPage();
		XGraphics xGraphics = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage);
		XTextFormatter xTextFormatter = new XTextFormatter(xGraphics);
		double width = pdfPage.Width.Value - 50.0 - 40.0;
		double height = pdfPage.Height.Value - 50.0 - 50.0;
		XRect xRect = new XRect(40.0, 50.0, width, height);
		xGraphics.DrawRectangle(XBrushes.SeaShell, xRect);
		XFont font = new XFont("Segoe Wp", 10.0);
		xTextFormatter.DrawString(TestData.LoremIpsumText, font, XBrushes.Black, xRect, XStringFormats.TopLeft);
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Fill);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Fill);
		EndBox(gfx);
	}
}
