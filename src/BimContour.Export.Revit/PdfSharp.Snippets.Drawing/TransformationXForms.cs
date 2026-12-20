using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class TransformationXForms : Snippet
{
	public TransformationXForms()
	{
		Title = "Transformation of XForms";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		double num = 96.0;
		double num2 = num / 1.4142135623730951;
		XRect rect = new XRect((224.0 - num2) / 2.0, (144.0 - num) / 2.0, num2, num);
		XPdfForm pdfForm = ImageHelper.GetPdfForm(ImageHelper.PdfFiles.SomeLayout);
		BeginBox(gfx, 1, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(45.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(60.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(60.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.ScaleAtTransform(0.75, 0.25, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(5.0, -25.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.RotateAtTransform(30.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		gfx.DrawRectangle(XPens.LightBlue, null, rect);
		gfx.SkewAtTransform(10.0, 0.0, BoxCenter);
		gfx.DrawRectangle(XPens.OrangeRed, null, rect);
		gfx.SkewAtTransform(0.0, -10.0, BoxCenter);
		gfx.DrawImage(pdfForm, rect);
		EndBox(gfx);
	}
}
