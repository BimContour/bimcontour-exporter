using System;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Annotations;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Pdf;

internal class LinkAnnotations : Snippet
{
	private enum MyLinkTypes
	{
		DocumentLink,
		FileLink,
		WebLink
	}

	public LinkAnnotations()
	{
		Title = "Draw diverse link annotations";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
	}

	private PdfLinkAnnotation AddHyperlink(PdfPage page, XGraphics gfx, XFont font, string text, MyLinkTypes linkType, object target)
	{
		XRect xRect = new XRect(20.0, 20.0, 160.0, 50.0);
		XPen pen = new XPen(XColors.Blue);
		gfx.DrawRectangle(pen, xRect);
		gfx.DrawString(text, font, XBrushes.Black, xRect, XStringFormats.Center);
		XRect rect = gfx.Transformer.WorldToDefaultPage(xRect);
		return linkType switch
		{
			MyLinkTypes.DocumentLink => page.AddDocumentLink(new PdfRectangle(rect), (int)target), 
			MyLinkTypes.FileLink => page.AddFileLink(new PdfRectangle(rect), (string)target), 
			MyLinkTypes.WebLink => page.AddWebLink(new PdfRectangle(rect), (string)target), 
			_ => throw new ArgumentException($"'{linkType}' is not a valid link type."), 
		};
	}

	public void RenderSnippet(PdfPage page, XGraphics gfx)
	{
		XFont font = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular);
		BeginBox(gfx, 1, BoxOptions.Box);
		AddHyperlink(page, gfx, font, "2nd page", MyLinkTypes.DocumentLink, 2);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Box);
		AddHyperlink(page, gfx, font, "File link", MyLinkTypes.FileLink, "LinkTarget.pdf");
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Box);
		AddHyperlink(page, gfx, font, "www.empira.de", MyLinkTypes.WebLink, "http://www.empira.de/");
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Box);
		PdfRubberStampAnnotation pdfRubberStampAnnotation = new PdfRubberStampAnnotation
		{
			Icon = PdfRubberStampAnnotationIcon.Approved,
			Flags = PdfAnnotationFlags.ReadOnly
		};
		XRect rect = gfx.Transformer.WorldToDefaultPage(new XRect(new XPoint(20.0, 20.0), new XSize(160.0, 50.0)));
		pdfRubberStampAnnotation.Rectangle = new PdfRectangle(rect);
		page.Annotations.Add(pdfRubberStampAnnotation);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		PdfRubberStampAnnotation pdfRubberStampAnnotation2 = new PdfRubberStampAnnotation
		{
			Icon = PdfRubberStampAnnotationIcon.TopSecret,
			Flags = PdfAnnotationFlags.ReadOnly,
			Title = "Annotation (title)",
			Subject = "Annotation (subject)",
			Contents = "This is the contents of the rubber stamp annotation.",
			Color = XColors.Blue,
			Opacity = 0.5
		};
		XRect rect2 = gfx.Transformer.WorldToDefaultPage(new XRect(new XPoint(20.0, 20.0), new XSize(160.0, 50.0)));
		pdfRubberStampAnnotation2.Rectangle = new PdfRectangle(rect2);
		page.Annotations.Add(pdfRubberStampAnnotation2);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Fill);
		PdfTextAnnotation pdfTextAnnotation = new PdfTextAnnotation
		{
			Title = "This is the title",
			Subject = "This is the subject",
			Contents = "This is the contents of the annotation.\rThis is the 2nd line.",
			Icon = PdfTextAnnotationIcon.Note
		};
		gfx.DrawString("A text annotation.", font, XBrushes.Black, 20.0, 60.0, XStringFormats.Default);
		XRect rect3 = gfx.Transformer.WorldToDefaultPage(new XRect(new XPoint(20.0, 20.0), new XSize(160.0, 50.0)));
		pdfTextAnnotation.Rectangle = new PdfRectangle(rect3);
		page.Annotations.Add(pdfTextAnnotation);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Fill);
		PdfTextAnnotation pdfTextAnnotation2 = new PdfTextAnnotation
		{
			Title = "Annotation 2 (title)",
			Subject = "Annotation 2 (subject)",
			Contents = "This is the contents of the 2nd annotation.",
			Icon = PdfTextAnnotationIcon.Help,
			Color = XColors.LimeGreen,
			Opacity = 0.5,
			Open = true
		};
		gfx.DrawString("Text annotation 2.", font, XBrushes.Black, 20.0, 120.0, XStringFormats.Default);
		XRect rect4 = gfx.Transformer.WorldToDefaultPage(new XRect(new XPoint(20.0, 20.0), new XSize(160.0, 50.0)));
		pdfTextAnnotation2.Rectangle = new PdfRectangle(rect4);
		page.Annotations.Add(pdfTextAnnotation2);
		EndBox(gfx);
	}

	public void RenderTestPage2(PdfPage page, XGraphics gfx)
	{
		XFont font = new XFont("Segoe UI", 20.0, XFontStyleEx.Regular);
		BeginBox(gfx, 1, BoxOptions.Box);
		AddHyperlink(page, gfx, font, "1st page", MyLinkTypes.DocumentLink, 1);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Box);
		EndBox(gfx);
	}
}
